param([ValidatePattern('^(NN|[0-9]{2})$')][string]$Grupo = 'NN')
$ErrorActionPreference = 'Stop'
$raiz = Split-Path $PSScriptRoot -Parent
$basePaquete = Join-Path $raiz 'PaqueteAcademico'
$destino = Join-Path $basePaquete 'Final'
$nombre = 'PF_Grupo' + $Grupo + '_BURDABITES'
$carpeta = Join-Path $basePaquete 'ContenidoFinal'
$archivo = Join-Path $destino "$nombre.rar"
$rar = Join-Path $env:ProgramFiles 'WinRAR\Rar.exe'
if (!(Test-Path -LiteralPath $rar)) { throw 'Instala WinRAR para generar y verificar un RAR.' }
$materiales = @(Get-ChildItem -LiteralPath $PSScriptRoot -Filter "PF_G$Grupo – *" -File |
    Where-Object Extension -in '.docx','.pdf','.pptx')
if ($materiales.Count -ne 3) { throw 'Se requieren las ediciones finales DOCX, PDF y PPTX del grupo.' }
if ((Test-Path -LiteralPath $carpeta) -or (Test-Path -LiteralPath $archivo)) {
    throw 'Ya existe una salida. Conserva esa versión fuera de PaqueteAcademico antes de generar otra.'
}
New-Item -ItemType Directory -Path $carpeta -Force | Out-Null
New-Item -ItemType Directory -Path $destino -Force | Out-Null
function Copiar([string]$relativa) {
    $origen = Join-Path $raiz $relativa
    $salida = Join-Path $carpeta $relativa
    New-Item -ItemType Directory -Path (Split-Path $salida -Parent) -Force | Out-Null
    Copy-Item -LiteralPath $origen -Destination $salida
}
foreach ($ruta in @('BurdaBite.slnx','BurdaBite.slnLaunch','README.md')) {
    Copiar $ruta
}
$proyectos = 'BurdaBite.Presentacion','BurdaBite.Negocio','BurdaBite.Datos','BurdaBite.Entidades','BurdaBite.Tests'
foreach ($proyecto in $proyectos) {
    Get-ChildItem -LiteralPath (Join-Path $raiz $proyecto) -Recurse -File | Where-Object {
        $_.FullName.Substring($raiz.Length) -notmatch '\\(?:bin|obj|\.vs|\.git)\\' -and
        $_.Extension -in '.cs','.csproj','.resx','.png','.jpg','.jpeg','.ico','.json' -and
        $_.Name -notmatch '(?i)(?:\.local\.|\.private\.|secret|^appsettings)' -and
        ($_.Extension -ne '.json' -or $_.Name -in 'launchSettings.json','burda-negocio.json','catalogo-burda.json')
    } | ForEach-Object { Copiar ([IO.Path]::GetRelativePath($raiz,$_.FullName)) }
}
$guia = @('01_Instalacion.md','02_Azure.md','03_Manuales.md','04_Arquitectura.md','05_Base_de_datos.md',
    '06_Herramientas.md','07_Matriz_requisitos.md','09_Sustentacion.md','10_Verificacion_Entrega.md','Verificar_Interfaz.ps1')
foreach ($ruta in $guia) { Copiar (Join-Path 'Documentacion' $ruta) }
Get-ChildItem -LiteralPath (Join-Path $raiz 'Requisitos') -Filter '*.pdf' -File |
    ForEach-Object { Copiar (Join-Path 'Requisitos' $_.Name) }
Get-ChildItem -LiteralPath (Join-Path $raiz 'Database') -Filter '*.sql' -File |
    Where-Object { $_.Name -match '^(00_Instalacion_Burda_Local|0[1-689]_|1[0123478]_|15_Datos_Burda_Local|2[34567]_)' } |
    ForEach-Object { Copiar (Join-Path 'Database' $_.Name) }
foreach ($material in $materiales) { Copiar (Join-Path 'Documentacion' $material.Name) }
foreach ($ruta in @('Diagrama_ER_BURDABITES.pdf','Diagrama_Arquitectura.png')) { Copiar (Join-Path 'Documentacion' $ruta) }
Copiar 'Create DB Local in SMS\00_Crear_BD_BurdaBite_Completa.sql'
Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'Evidencias') -File |
    Where-Object { $_.Name -in 'Final_Usuario_Local.txt','Cierre_Entrega_1208.txt','Comprobante.pdf' -or $_.Extension -eq '.png' } |
    ForEach-Object { Copiar (Join-Path 'Documentacion\Evidencias' $_.Name) }
Push-Location -LiteralPath $carpeta
try {
    & $rar a -idq -m5 -r $archivo '*'
    if ($LASTEXITCODE -ne 0) { throw "Falló la compresión RAR ($LASTEXITCODE)." }
} finally { Pop-Location }
& $rar t -idq $archivo
if ($LASTEXITCODE -ne 0) { throw "Falló la verificación RAR ($LASTEXITCODE)." }
Get-Item -LiteralPath $archivo | Select-Object FullName,Length
