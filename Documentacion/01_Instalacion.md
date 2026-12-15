# Instalación y ejecución

1. Instala Visual Studio con **Desarrollo de escritorio de .NET** y el SDK .NET 10.
2. Abre **BurdaBite.slnx** del paquete Azure. Restaura NuGet y establece **BurdaBite.Presentacion** como proyecto de inicio.
3. Pulsa F5 con el perfil **BurdaBite**. Configura la identidad SQL autorizada en **Conexión SQL…** y abre Menú para comprobar el estado del servicio.
4. Abre Administración. Configura su conexión SQL autorizada e inicia sesión con la identidad interna asignada. La [guía Azure](02_Azure.md) explica destinos, permisos, DPAPI y las variables privadas opcionales.
5. Usa la guía de [herramientas](06_Herramientas.md) para el recorrido de demostración. El PDF usa la impresora virtual Microsoft Print to PDF.

Para restauración y compilación desde terminal:

```powershell
dotnet restore BurdaBite.slnx -p:TargetPlatformDisplayName=Windows
dotnet build BurdaBite.slnx -c Release --no-restore -p:TargetPlatformDisplayName=Windows
dotnet run --project BurdaBite.Presentacion -p:TargetPlatformDisplayName=Windows
```

LocalDB y JSON quedan reservados para pruebas y respaldo. El paquete contiene el script local autocontenido como requisito académico. Las fotos y el logo se copian automáticamente con la compilación.
