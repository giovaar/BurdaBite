param([ValidateSet('Debug', 'Release')][string]$Configuracion = 'Release')

$ErrorActionPreference='Stop'
# Ejecutar desde la raíz de la solución después de compilar.
if (!(Test-Path -LiteralPath 'BurdaBite.slnx')) { throw 'Abre PowerShell en la raíz de BurdaBite.' }
$env:DOTNET_CLI_HOME=Join-Path $PWD '.dotnet-cli'
New-Item -ItemType Directory -Force -Path $env:DOTNET_CLI_HOME | Out-Null
$source=Join-Path $env:DOTNET_CLI_HOME 'VerificarDiseno.cs'
$harness=Join-Path $env:DOTNET_CLI_HOME 'VerificarDiseno.dll'
$sdkRoot=Split-Path (Get-Command dotnet.exe).Source
$sdk=(dotnet --version).Trim()
function Referencias($pack, $nombres) {
 $dir=(Get-ChildItem (Join-Path $sdkRoot "packs\$pack") -Directory | Where-Object { $_.Name -like '10.*' } | Sort-Object { [version]($_.Name.Split('-')[0]) } -Descending | Select-Object -First 1).FullName
 foreach ($nombre in $nombres) { '/reference:'+(Join-Path $dir "ref\net10.0\$nombre") }
}
$refs=@(Referencias 'Microsoft.NETCore.App.Ref' @('System.Runtime.dll','System.Console.dll','System.Reflection.dll','System.ComponentModel.Primitives.dll','System.ComponentModel.TypeConverter.dll','System.Drawing.Primitives.dll','System.IO.FileSystem.dll','System.Threading.Thread.dll','System.Collections.NonGeneric.dll'))
$refs+=@(Referencias 'Microsoft.WindowsDesktop.App.Ref' @('System.Windows.Forms.dll','System.Windows.Forms.Primitives.dll','System.Drawing.Common.dll','System.Private.Windows.Core.dll'))
@'
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

internal static class VerificarDiseno
{
    [STAThread]
    private static int Main(string[] args)
    {
        var app = Assembly.LoadFrom(args[0]);
        ProbarFiltros(app, args[0]);
        int forms = 0, controles = 0, casos = 0;
        foreach (var tipo in app.GetTypes())
        {
            if (tipo.BaseType?.FullName is not ("System.Windows.Forms.Form" or "System.Windows.Forms.UserControl")) continue;
            if (tipo.IsAbstract || tipo.GetMethod("InitializeComponent", BindingFlags.NonPublic | BindingFlags.Instance) is null) continue;
            using var instancia = (Control)Activator.CreateInstance(tipo);
            if (instancia is Form) forms++;
            else controles++;
            foreach (var resolucion in new[] { new Size(1366, 768), new Size(1920, 1080) })
            foreach (double escala in new[] { 1.0, 1.25, 1.5 })
            {
                if (tipo.Name is "FormularioPrincipal" or "FormularioAdministracion" || instancia is UserControl)
                    instancia.Size = new Size((int)(resolucion.Width / escala), (int)(resolucion.Height / escala) - 32);
                instancia.PerformLayout();
                if (instancia.ClientSize.Width <= 0 || instancia.ClientSize.Height <= 0 || instancia.Controls.Count == 0)
                    throw new InvalidOperationException(tipo.Name);
                if (tipo.Name is "VistaMenu" or "VistaCarrito" or "FormularioPrincipal")
                {
                    string campo = tipo.Name switch { "VistaMenu" => "cuerpo", "VistaCarrito" => "panel", _ => "portada" };
                    var panel = (TableLayoutPanel)tipo.GetField(campo, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(instancia);
                    if (tipo.Name == "FormularioPrincipal" && panel.Parent is null)
                        throw new InvalidOperationException("La portada debe estar dentro del formulario principal");
                    panel.PerformLayout();
                    var columnas = panel.GetColumnWidths();
                    if (columnas.Length != 2 || columnas[0] <= 0 || columnas[1] <= 0)
                        throw new InvalidOperationException(tipo.Name + " columnas");
                }
                if (tipo.Name == "VistaCarrito")
                {
                    var lateral = Campo<Panel>(instancia, "resumenCarrito");
                    var cierre = Campo<FlowLayoutPanel>(instancia, "cierreCarrito");
                    var confirmar = Campo<Button>(instancia, "confirmar");
                    lateral.PerformLayout();
                    cierre.PerformLayout();
                    if (!lateral.ClientRectangle.Contains(cierre.Bounds) || !cierre.ClientRectangle.Contains(confirmar.Bounds))
                        throw new InvalidOperationException("El total y Confirmar pedido deben permanecer visibles");
                    if (Campo<FlowLayoutPanel>(instancia, "opcionesCarrito").Bottom > cierre.Top)
                        throw new InvalidOperationException("Los datos del cliente no deben cubrir la confirmacion");
                }
                casos++;
            }
            if (tipo.Name == "FormularioAcceso" && instancia is Form acceso && (acceso.AcceptButton is null || acceso.CancelButton is null))
                throw new InvalidOperationException("Atajos de acceso");
        }
        var tema = app.GetType("BurdaBite.Tema");
        Color Leer(string campo) => (Color)tema.GetField(campo, BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        static double Canal(byte c) => c / 255.0 <= .04045 ? c / 255.0 / 12.92 : Math.Pow((c / 255.0 + .055) / 1.055, 2.4);
        static double Lum(Color c) => .2126 * Canal(c.R) + .7152 * Canal(c.G) + .0722 * Canal(c.B);
        foreach (var (texto, fondo) in new[] { (Leer("Carbon"), Leer("Amarillo")), (Leer("Carbon"), Leer("Crema")),
            (Color.White, Leer("Carbon")), (Leer("Secundario"), Color.White) })
            if ((Math.Max(Lum(texto), Lum(fondo)) + .05) / (Math.Min(Lum(texto), Lum(fondo)) + .05) < 4.5)
                throw new InvalidOperationException("Contraste insuficiente");
        Console.WriteLine($"Forms={forms}; UserControls={controles}; escenarios geométricos={casos}; combinaciones de contraste=4");
        return forms == 6 && controles == 20 ? 0 : 1;
    }

    private static object Invocar(object objeto, string metodo, params object[] argumentos) =>
        objeto.GetType().GetMethod(metodo, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Invoke(objeto, argumentos);

    private static T Campo<T>(object objeto, string nombre) =>
        (T)objeto.GetType().GetField(nombre, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(objeto);

    private static void ProbarFiltros(Assembly app, string rutaApp)
    {
        string carpeta = Path.Combine(Path.GetTempPath(), "BurdaBite.Interfaz-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(carpeta);
        try
        {
            var negocio = Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(rutaApp), "BurdaBite.Negocio.dll"));
            object tienda = Activator.CreateInstance(negocio.GetType("BurdaBite.Negocio.Tienda"), new object[] { Path.Combine(carpeta, "demo.json"), null, null });
            object admin = Invocar(tienda, "AbrirAdministracion");
            Invocar(admin, "Inicializar", "Prueba", "Prueba local exclusiva 2026");
            Invocar(admin, "Iniciar", "Prueba", "Prueba local exclusiva 2026");
            Invocar(admin, "CargarClientesYPedidos");
            Invocar(admin, "Inventario", 1, "Ajuste", 0, "Prueba del filtro de agotados");
            object producto = ((Array)Invocar(admin, "Productos")).GetValue(1);
            producto.GetType().GetProperty("Activo").SetValue(producto, false);
            admin.GetType().GetMethod("Guardar", new[] { producto.GetType() }).Invoke(admin, new[] { producto });
            using var ventana = (Form)Activator.CreateInstance(app.GetType("BurdaBite.Formularios.Administracion.FormularioAdministracion"),
                BindingFlags.NonPublic | BindingFlags.Instance, null, new[] { admin }, null);
            Invocar(ventana, "Productos");
            var contenido = Campo<Panel>(ventana, "contenido");
            object vista = contenido.Controls[0];
            var tabla = Campo<DataGridView>(vista, "tabla");
            var disponibilidad = Campo<ComboBox>(vista, "disponibilidad");
            var categoria = Campo<ComboBox>(vista, "categoria");
            var entrada = Campo<TextBox>(vista, "entrada");
            void ExigirFilas(int cantidad)
            {
                if (((Array)tabla.DataSource).Length != cantidad) throw new InvalidOperationException("Filtro de productos: " + disponibilidad.Text);
            }
            ExigirFilas(5);
            disponibilidad.SelectedItem = "Todos los productos";
            ExigirFilas(7);
            disponibilidad.SelectedItem = "Agotados";
            ExigirFilas(1);
            disponibilidad.SelectedItem = "Deshabilitados";
            ExigirFilas(1);
            categoria.SelectedIndex = 1;
            ExigirFilas(0);
            categoria.SelectedIndex = 0;
            entrada.Text = "NO-EXISTE";
            ExigirFilas(0);
            entrada.Clear();
            ExigirFilas(1);
            disponibilidad.SelectedItem = "Disponibles";
            ExigirFilas(5);
            Invocar(admin, "Inventario", 1, "Entrada", 3, "Reposición de prueba");
            producto.GetType().GetProperty("Activo").SetValue(producto, true);
            admin.GetType().GetMethod("Guardar", new[] { producto.GetType() }).Invoke(admin, new[] { producto });
            Invocar(ventana, "Productos");
            vista = contenido.Controls[0];
            Campo<ComboBox>(vista, "disponibilidad").SelectedItem = "Disponibles";
            if (((Array)Campo<DataGridView>(vista, "tabla").DataSource).Length != 7)
                throw new InvalidOperationException("Reactivación y reposición");
            Invocar(ventana, "Informes", true);
            vista = contenido.Controls[0];
            var totales = Campo<Label>(vista, "totales");
            DateTime limite = DateTime.UtcNow.AddSeconds(10);
            while (!Campo<Button>(vista, "consultar").Enabled && DateTime.UtcNow < limite)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
            }
            var volumen = Campo<TabPage>(vista, "volumen");
            if (volumen.Text != "Unidades vendidas" || volumen.Controls.Count == 0 || !totales.Text.Contains("Unidades:"))
                throw new InvalidOperationException("Gráfico de unidades vendidas: " + totales.Text);
            var guardarAjustes = admin.GetType().GetMethod("GuardarConfiguracion");
            object ajustes = Activator.CreateInstance(guardarAjustes.GetParameters()[0].ParameterType,
                new object[] { "Contacto ficticio de interfaz", 18, 45 });
            guardarAjustes.Invoke(admin, new[] { ajustes });
            Invocar(ventana, "AplicarConfiguracion");
            if (Campo<System.Windows.Forms.Timer>(ventana, "cocina").Interval != 18000)
                throw new InvalidOperationException("No se aplico el intervalo de cocina");
            Invocar(ventana, "Configuracion");
            vista = contenido.Controls[0];
            if (Campo<TextBox>(vista, "entradaContacto").Text != "Contacto ficticio de interfaz"
                || Campo<NumericUpDown>(vista, "actualizacion").Value != 18
                || Campo<NumericUpDown>(vista, "demora").Value != 45)
                throw new InvalidOperationException("Los ajustes no aparecen en Configuracion");
            Console.WriteLine("Configuracion local aplicada al formulario y al temporizador: correcta.");
            Console.WriteLine("Filtros combinados, reactivación, reposición y gráfico de unidades: correctos.");
        }
        finally
        {
            foreach (string archivo in Directory.GetFiles(carpeta)) File.Delete(archivo);
            Directory.Delete(carpeta);
        }
    }
}
'@ | Set-Content -LiteralPath $source -Encoding utf8
$csc=Join-Path $sdkRoot "sdk\$sdk\Roslyn\bincore\csc.dll"
dotnet $csc /nologo /target:exe "/out:$harness" $refs $source
if ($LASTEXITCODE) {exit $LASTEXITCODE}
$app=(Resolve-Path "BurdaBite.Presentacion/bin/$Configuracion/net10.0-windows/BurdaBite.Presentacion.dll").Path
$config=[IO.Path]::ChangeExtension($app,'.runtimeconfig.json')
$deps=[IO.Path]::ChangeExtension($app,'.deps.json')
dotnet exec --runtimeconfig $config --depsfile $deps $harness $app
exit $LASTEXITCODE
