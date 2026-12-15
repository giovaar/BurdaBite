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
$refs=@(Referencias 'Microsoft.NETCore.App.Ref' @('mscorlib.dll','System.Runtime.dll','System.Console.dll','System.Reflection.dll','System.ComponentModel.Primitives.dll','System.ComponentModel.TypeConverter.dll','System.Drawing.Primitives.dll','System.IO.FileSystem.dll','System.Threading.dll','System.Threading.Thread.dll','System.Collections.NonGeneric.dll'))
$refs+=@(Referencias 'Microsoft.WindowsDesktop.App.Ref' @('System.Windows.Forms.dll','System.Windows.Forms.Primitives.dll','System.Drawing.Common.dll','System.Private.Windows.Core.dll','System.Private.Windows.GdiPlus.dll'))
@'
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

internal static class VerificarDiseno
{
    [STAThread]
    private static int Main(string[] args)
    {
        System.Threading.SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        try { return Verificar(args); }
        catch (Exception error) { Console.Error.WriteLine(error); return 1; }
    }

    private static int Verificar(string[] args)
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
            foreach (var resolucion in new[] { new Size(1024, 768), new Size(1280, 720), new Size(1366, 768), new Size(1920, 1080) })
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
                    if (tipo.Name == "FormularioPrincipal")
                    {
                        if (panel.Parent is null)
                            throw new InvalidOperationException("La portada debe estar dentro del formulario principal");
                        var contenido = Campo<Panel>(instancia, "contenido");
                        foreach (string nombreVista in new[] { "vistaMenu", "vistaCarrito", "vistaSeguimiento" })
                        {
                            var vista = Campo<Control>(instancia, nombreVista);
                            if (vista is null || vista.Parent != contenido || vista.Dock != DockStyle.Fill || vista.Visible)
                                throw new InvalidOperationException(nombreVista + " debe estar inicializada, alojada y oculta al iniciar");
                        }
                    }
                    panel.PerformLayout();
                    var columnas = panel.GetColumnWidths();
                    if (columnas.Length != 2 || columnas[0] <= 0 || columnas[1] <= 0)
                        throw new InvalidOperationException(tipo.Name + " columnas");
                    if (tipo.Name == "FormularioPrincipal")
                    {
                        var contenedor = (Panel)tipo.GetField("contenido", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(instancia);
                        if (!ReferenceEquals(panel.Parent, contenedor) || !contenedor.Controls.Contains(panel))
                            throw new InvalidOperationException("La portada no pertenece al contenido principal");
                    }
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

    private static void ProbarTarjetas(Assembly app, object tienda)
    {
        using var ventana = (Form)Activator.CreateInstance(app.GetType("BurdaBite.Formularios.Publico.FormularioPrincipal"), new[] { tienda });
        ventana.WindowState = FormWindowState.Normal;
        ventana.Size = new Size(1366, 768);
        ventana.Show();
        Capturar(ventana, "Portada");
        Invocar(ventana, "Carrito");
        var carrito = Campo<Control>(ventana, "vistaCarrito");
        Campo<Button>(carrito, "volverMenu").PerformClick();
        DateTime limite = DateTime.UtcNow.AddSeconds(20);
        var vista = Campo<Control>(ventana, "vistaMenu");
        var panel = Campo<FlowLayoutPanel>(vista, "tarjetas");
        while ((!vista.Visible || panel.Controls.Count == 0) && DateTime.UtcNow < limite)
        {
            Application.DoEvents();
            System.Threading.Thread.Sleep(10);
        }
        if (!vista.Visible || panel.Controls.Count == 0) throw new InvalidOperationException("El carrito vacío no abrió el menú.");
        Console.WriteLine("El botón del carrito vacío abrió el menú con productos.");
        foreach (var tamano in new[] { new Size(1920, 1080), new Size(1366, 768), new Size(1024, 768), new Size(1280, 720), new Size(800, 500) })
        {
            ventana.Size = tamano;
            Application.DoEvents();
            var barra = Campo<FlowLayoutPanel>(ventana, "barra");
            foreach (Control control in barra.Controls)
                if (control.Visible && !barra.ClientRectangle.Contains(control.Bounds))
                    throw new InvalidOperationException("Navegación recortada en " + tamano + ": " + control.Name);
            Invocar(ventana, "AjustarTarjetas");
            panel.PerformLayout();
            if (panel.Controls.Count == 0) throw new InvalidOperationException("Menu sin tarjetas");
            foreach (Control tarjeta in panel.Controls)
            {
                if (tarjeta is not FlowLayoutPanel) continue;
                tarjeta.PerformLayout();
                foreach (Control control in tarjeta.Controls)
                {
                    if (!tarjeta.ClientRectangle.Contains(control.Bounds))
                        throw new InvalidOperationException("Tarjeta recortada: " + control.Text + " a " + tamano);
                    if (control is Label etiqueta)
                    {
                        int alto = TextRenderer.MeasureText(etiqueta.Text, etiqueta.Font,
                            new Size(Math.Max(1, etiqueta.Width - etiqueta.Padding.Horizontal), int.MaxValue),
                            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
                        if (alto + etiqueta.Padding.Vertical > etiqueta.Height)
                            throw new InvalidOperationException("Texto recortado: " + etiqueta.Text);
                    }
                }
            }
        }
        ventana.Size = new Size(1024, 768);
        Capturar(ventana, "Menu");
        Console.WriteLine("Menú y tarjetas: texto y navegación comprobados al cambiar entre cinco tamaños.");
        ventana.Close();
    }

    private static void Capturar(Form ventana, string nombre)
    {
        string dir = Environment.GetEnvironmentVariable("BURDABITE_QA_EVIDENCIAS");
        if (dir is null || !Directory.Exists(dir)) return;
        var contexto = SynchronizationContext.Current;
        Application.DoEvents();
        SynchronizationContext.SetSynchronizationContext(contexto ?? new WindowsFormsSynchronizationContext());
        ventana.PerformLayout();
        using var captura = new Bitmap(ventana.Width, ventana.Height);
        ventana.DrawToBitmap(captura, new Rectangle(Point.Empty, ventana.Size));
        captura.Save(Path.Combine(dir, nombre + ".png"));
    }

    private static void ProbarFiltros(Assembly app, string rutaApp)
    {
        string carpeta = Path.Combine(Path.GetTempPath(), "BurdaBite.Interfaz-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(carpeta);
        try
        {
            var negocio = Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(rutaApp), "BurdaBite.Negocio.dll"));
            object tienda = Activator.CreateInstance(negocio.GetType("BurdaBite.Negocio.Tienda"), new object[] { Path.Combine(carpeta, "demo.json"), null, null });
            ProbarTarjetas(app, tienda);
            object admin = Invocar(tienda, "AbrirAdministracion");
            Invocar(admin, "Inicializar", "Prueba", "Prueba local exclusiva 2026");
            Invocar(admin, "Iniciar", "Prueba", "Prueba local exclusiva 2026");
            Invocar(admin, "CargarClientesYPedidos");
            var entidades = ((Array)Invocar(admin, "Productos")).GetValue(0).GetType().Assembly;
            var tipoPromocion = entidades.GetType("BurdaBite.Entidades.Promocion");
            int idProductoPromocion = (int)((Array)Invocar(admin, "Productos")).GetValue(0).GetType().GetProperty("Id").GetValue(((Array)Invocar(admin, "Productos")).GetValue(0));
            var promocion = Activator.CreateInstance(tipoPromocion, 0, idProductoPromocion, "Promocion de formato", 15m,
                DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(2), true);
            admin.GetType().GetMethod("Guardar", new[] { tipoPromocion }).Invoke(admin, new[] { promocion });
            Invocar(admin, "Inventario", 1, "Ajuste", 0, "Prueba del filtro de agotados");
            object producto = ((Array)Invocar(admin, "Productos")).GetValue(1);
            producto.GetType().GetProperty("Activo").SetValue(producto, false);
            admin.GetType().GetMethod("Guardar", new[] { producto.GetType() }).Invoke(admin, new[] { producto });
            using var ventana = (Form)Activator.CreateInstance(app.GetType("BurdaBite.Formularios.Administracion.FormularioAdministracion"),
                BindingFlags.NonPublic | BindingFlags.Instance, null, new[] { admin }, null);
            if (Environment.GetEnvironmentVariable("BURDABITE_QA_EVIDENCIAS") is string dir && Directory.Exists(dir))
            {
                ventana.Size = new Size(1280, 800);
                ventana.Show();
                Application.DoEvents();
                var tipoMeta = producto.GetType().Assembly.GetType("BurdaBite.Entidades.Meta");
                var meta = Activator.CreateInstance(tipoMeta, 0, "Meta academica de evidencia", "Personalizada", 100m,
                    DateTime.Today.AddDays(-30), DateTime.Today, true);
                admin.GetType().GetMethod("Guardar", new[] { tipoMeta }).Invoke(admin, new[] { meta });
                var pedidos = (Array)Invocar(admin, "Pedidos");
                app.GetType("BurdaBite.ComprobanteDigital").GetMethod("GuardarPdf", BindingFlags.NonPublic | BindingFlags.Static)
                    .Invoke(null, new object[] { pedidos.GetValue(0), true, "Demostración académica", Path.Combine(dir, "Comprobante.pdf") });
                foreach (string pantalla in new[] { "Dashboard", "Productos", "Inventario", "Pedidos", "Metas", "Alertas" })
                {
                    Console.WriteLine("Capturando " + pantalla);
                    Invocar(ventana, pantalla);
                    if (pantalla == "Dashboard")
                    {
                        var dashboard = Campo<Panel>(ventana, "contenido").Controls[0];
                        var indicadores = Campo<FlowLayoutPanel>(dashboard, "indicadores");
                        DateTime esperaPanel = DateTime.UtcNow.AddSeconds(8);
                        while (indicadores.Controls.Count == 0 && DateTime.UtcNow < esperaPanel)
                        {
                            Application.DoEvents();
                            Thread.Sleep(10);
                        }
                        if (indicadores.Controls.Count == 0) throw new InvalidOperationException("El tablero no cargó los indicadores.");
                    }
                    Application.DoEvents();
                    ventana.PerformLayout();
                    ventana.Refresh();
                    using var captura = new Bitmap(ventana.Width, ventana.Height);
                    ventana.DrawToBitmap(captura, new Rectangle(Point.Empty, ventana.Size));
                    captura.Save(Path.Combine(dir, pantalla + ".png"));
                }
                foreach (bool estadisticas in new[] { false, true })
                {
                    Invocar(ventana, "Informes", estadisticas);
                    var informe = Campo<Panel>(ventana, "contenido").Controls[0];
                    DateTime esperaInforme = DateTime.UtcNow.AddSeconds(15);
                    while (!Campo<Button>(informe, "consultar").Enabled && DateTime.UtcNow < esperaInforme)
                    {
                        Application.DoEvents();
                        System.Threading.Thread.Sleep(10);
                    }
                    if (!Campo<Button>(informe, "consultar").Enabled) throw new InvalidOperationException("Tiempo de carga del informe");
                    Application.DoEvents();
                    ventana.PerformLayout();
                    ventana.Refresh();
                    using var captura = new Bitmap(ventana.Width, ventana.Height);
                    ventana.DrawToBitmap(captura, new Rectangle(Point.Empty, ventana.Size));
                    captura.Save(Path.Combine(dir, (estadisticas ? "Estadisticas" : "Informes") + ".png"));
                }
            }
            Invocar(ventana, "Productos");
            var contenido = Campo<Panel>(ventana, "contenido");
            foreach (string modulo in new[] { "Clientes", "Categorias", "Pedidos", "Pagos", "Promociones", "Inventario", "Metas" })
            {
                Invocar(ventana, modulo);
                ComprobarTablas(contenido.Controls[0], modulo);
            }
            Invocar(ventana, "Productos");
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

    private static void ComprobarTablas(Control control, string modulo)
    {
        if (control is DataGridView tabla)
        {
            foreach (DataGridViewRow fila in tabla.Rows)
            foreach (DataGridViewCell celda in fila.Cells)
            {
                object valor = celda.FormattedValue;
                if (valor is not null && !celda.FormattedValueType.IsInstanceOfType(valor))
                    throw new InvalidOperationException("Tipo de celda inválido en " + modulo);
                if (modulo == "Clientes" && celda.OwningColumn.DataPropertyName == "Id" &&
                    (celda.Value is not int id || id <= 0 || string.IsNullOrWhiteSpace(valor as string)))
                    throw new InvalidOperationException("El ID de cliente no aparece.");
            }
            if (modulo == "Promociones")
            {
                if (tabla.Rows.Count == 0) throw new InvalidOperationException("La prueba de promociones no cargo filas.");
                foreach (string nombre in new[] { "Inicio", "Fin" })
                    if (tabla.Columns[nombre].Visible) throw new InvalidOperationException("La columna tecnica " + nombre + " debe permanecer oculta.");
                foreach (string nombre in new[] { "InicioPanama", "FinPanama", "ProductoNombre" })
                {
                    if (!tabla.Columns[nombre].Visible || tabla.Rows[0].Cells[nombre].FormattedValue is not string texto || texto.Length == 0)
                        throw new InvalidOperationException("Formato legible ausente en " + nombre);
                }
            }
            Console.WriteLine("Formato de celdas comprobado en " + modulo + ": " + tabla.Rows.Count + " filas.");
        }
        foreach (Control hijo in control.Controls) ComprobarTablas(hijo, modulo);
    }
}
'@ | Set-Content -LiteralPath $source -Encoding utf8
$csc=Join-Path $sdkRoot "sdk\$sdk\Roslyn\bincore\csc.dll"
dotnet $csc /nologo /codepage:65001 /target:exe "/out:$harness" $refs $source
if ($LASTEXITCODE) {exit $LASTEXITCODE}
$app=(Resolve-Path "BurdaBite.Presentacion/bin/$Configuracion/net10.0-windows/BurdaBite.Presentacion.dll").Path
$config=[IO.Path]::ChangeExtension($app,'.runtimeconfig.json')
$deps=[IO.Path]::ChangeExtension($app,'.deps.json')
dotnet exec --runtimeconfig $config --depsfile $deps $harness $app
exit $LASTEXITCODE
