# Ajuste visual — 4 de diciembre de 2026

Abrir `BurdaBite.slnx`, establecer `BurdaBite.Presentacion` como proyecto de inicio y ejecutar con F5.

Desde PowerShell en la raíz de la solución:

```powershell
dotnet restore BurdaBite.slnx
dotnet build BurdaBite.slnx -c Debug
dotnet build BurdaBite.slnx -c Release
dotnet run --project BurdaBite.Tests -c Release
powershell -ExecutionPolicy Bypass -File .\Documentacion\Verificar_Interfaz.ps1 -Configuracion Release
```

Validación manual: usar una copia de demostración local (sin variables de conexión Azure configuradas). Abrir el menú en ventana normal y maximizada; probar 1366×768 y 1920×1080, escalas Windows 100%, 125% y 150%. Confirmar que nombres, descripciones, precios, disponibilidad y botones no se recortan; que el catálogo se desplaza verticalmente; que la búsqueda y categoría siguen funcionando; y que añadir un artículo actualiza el resumen. Revisar carrito, seguimiento e indicadores administrativos. No confirmar ventas reales ni modificar datos remotos.

Los cambios se inspeccionaron estáticamente; las pruebas y compilaciones nuevas requieren Windows y el SDK .NET 10. No se modificaron los contratos ni los datos de Azure.
