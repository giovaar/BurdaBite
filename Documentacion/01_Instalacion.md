# Guía de instalación

1. Instala el SDK .NET 10, el runtime Windows Desktop correspondiente y la carga de trabajo de escritorio de Visual Studio 2026.
2. Abre `BurdaBite.slnx` y restaura las dependencias de NuGet. La dependencia explícita es `Microsoft.Data.SqlClient` 7.1.2.
3. Compila la solución y arranca `BurdaBite.Presentacion`. En el primer uso local, abre **Administración** y elige tus credenciales en el asistente. Utiliza al menos 12 caracteres.
4. Para preparar la sustentación, abre **Configuración → Cargar escenario académico**. Esta operación es de una sola vez por almacén de demostración.
5. Para ejecutar las pruebas usa `dotnet run --project BurdaBite.Tests`. Los datos de prueba se crean en un directorio temporal propio y se limpian al terminar.

Para configurar el contacto y el intervalo de cocina desde PowerShell:

```powershell
$env:BURGERBITE_CONTACTO = 'Contacto confirmado por el restaurante'
$env:BURGERBITE_COCINA_SEGUNDOS = '15'
dotnet run --project BurdaBite.Presentacion
```

El intervalo admite entre 5 y 300 segundos. La hora de negocio es Panamá (UTC−05:00). Los cambios de configuración requieren reiniciar la aplicación.

Para asociar una imagen, coloca un JPG o PNG autorizado en `%LOCALAPPDATA%\BurdaBite\Imagenes` y escribe su nombre en el editor. El menú carga archivos de hasta 5 MB y 4096 × 4096 píxeles. Si no encuentra la fotografía, muestra una ilustración de referencia. Copia las imágenes autorizadas a cada estación que use ese catálogo.

Para reconstruir el esquema SQL de prueba, inicia en `master` de una instancia local. Desde la raíz ejecuta `sqlcmd -S localhost -E -C -d master -b -i Database/00_Instalacion_Local.sql`. Después ejecuta `sqlcmd -S localhost -E -C -d BurgerBite_Demo -b -i Database/09_Pruebas_Integrales.sql`. Usa el nombre que corresponda a la instancia local. La aplicación de demostración usa su propio JSON.

Para resguardar una demostración, cierra BurdaBite y guarda una copia protegida de `%LOCALAPPDATA%\BurdaBite\demo.json`. Ese archivo incluye el verificador derivado de contraseña y códigos privados de seguimiento. Mantén el archivo fuera del repositorio y trata la cuenta como local al equipo.
