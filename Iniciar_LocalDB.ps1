param([switch]$Instalar, [switch]$CrearCuenta)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $instancia = '(localdb)\MSSQLLocalDB'
    $base = 'BurgerBite_Demo'
    $proyecto = 'BurdaBite.Presentacion/BurdaBite.Presentacion.csproj'
    if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) { throw 'Instala sqlcmd (herramientas de linea de comandos de SQL Server) y abre una terminal nueva.' }
    if (-not (Get-Command sqllocaldb -ErrorAction SilentlyContinue)) { throw 'Instala SQL Server Express LocalDB desde Visual Studio Installer.' }
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'Instala el SDK .NET 10.' }
    & sqllocaldb start MSSQLLocalDB
    if ($LASTEXITCODE -ne 0) { throw 'No se pudo iniciar MSSQLLocalDB.' }
    if ($Instalar) {
        & sqlcmd -S $instancia -E -d master -b -I -f 65001 -i 'Create DB Local in SMS/00_Crear_BD_BurdaBite_Completa.sql'
        if ($LASTEXITCODE -ne 0) { throw 'Instalacion SQL detenida. No se eliminara ninguna base existente. Revisa los mensajes SQL.' }
    }
    & sqlcmd -S $instancia -E -d $base -b -Q "SET NOCOUNT ON; SELECT DB_NAME() AS BaseDatos; SELECT COUNT(*) AS Productos FROM dbo.Producto; SELECT COUNT(*) AS Clientes FROM dbo.Cliente; SELECT COUNT(*) AS Pedidos FROM dbo.Pedido;"
    if ($LASTEXITCODE -ne 0) { throw 'No se pudo verificar la base local. Usa -Instalar en una base nueva.' }
    $cadena = "Server=$instancia;Database=$base;Integrated Security=True;Encrypt=False;TrustServerCertificate=False;Connect Timeout=8;"
    $nombres = @('BURGERBITE_CONNECTION_STRING','BURGERBITE_ADMIN_CONNECTION_STRING','BURGERBITE_PROVISION_CONNECTION_STRING')
    $previo = @{}
    foreach ($n in $nombres) { $previo[$n] = [Environment]::GetEnvironmentVariable($n, 'Process') }
    try {
        $env:BURGERBITE_CONNECTION_STRING = $cadena
        $env:BURGERBITE_ADMIN_CONNECTION_STRING = $cadena
        if ($CrearCuenta -or $Instalar) {
            $env:BURGERBITE_PROVISION_CONNECTION_STRING = $cadena
            & dotnet run --project $proyecto --no-launch-profile -- --aprovisionar-local
            if ($LASTEXITCODE -ne 0) { throw 'No se pudo abrir el asistente de cuenta.' }
        }
        Remove-Item Env:BURGERBITE_PROVISION_CONNECTION_STRING -ErrorAction SilentlyContinue
        & dotnet run --project $proyecto --no-launch-profile
        if ($LASTEXITCODE -ne 0) { throw 'La aplicacion no pudo ejecutarse.' }
    } finally {
        foreach ($n in $nombres) { [Environment]::SetEnvironmentVariable($n, $previo[$n], 'Process') }
    }
} finally { Pop-Location }
