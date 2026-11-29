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
$refs=@(Referencias 'Microsoft.NETCore.App.Ref' @('System.Runtime.dll','System.Console.dll','System.Reflection.dll','System.ComponentModel.Primitives.dll','System.ComponentModel.TypeConverter.dll','System.Drawing.Primitives.dll'))
$refs+=@(Referencias 'Microsoft.WindowsDesktop.App.Ref' @('System.Windows.Forms.dll','System.Windows.Forms.Primitives.dll','System.Drawing.Common.dll','System.Private.Windows.Core.dll'))
@'
using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

internal static class VerificarDiseno
{
    [STAThread]
    private static int Main(string[] args)
    {
        var app = Assembly.LoadFrom(args[0]);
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
                    panel.PerformLayout();
                    var columnas = panel.GetColumnWidths();
                    if (columnas.Length != 2 || columnas[0] <= 0 || columnas[1] <= 0)
                        throw new InvalidOperationException(tipo.Name + " columnas");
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
}
'@ | Set-Content -LiteralPath $source -Encoding utf8
$csc=Join-Path $sdkRoot "sdk\$sdk\Roslyn\bincore\csc.dll"
dotnet $csc /nologo /target:exe "/out:$harness" $refs $source
if ($LASTEXITCODE) {exit $LASTEXITCODE}
$app=(Resolve-Path "BurdaBite.Presentacion/bin/$Configuracion/net10.0-windows/BurdaBite.Presentacion.dll").Path
$config=[IO.Path]::ChangeExtension($app,'.runtimeconfig.json')
$deps=[IO.Path]::ChangeExtension($app,'.deps.json')
dotnet exec --runtimeconfig $config --depsfile $deps $harness $app