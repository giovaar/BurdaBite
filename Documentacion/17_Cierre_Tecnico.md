# Cierre técnico de BurdaBite

**Fecha de preparación:** 7 de diciembre de 2026

## Estado funcional documentado

La versión incluida conserva la arquitectura de cinco proyectos y las pantallas públicas y administrativas existentes. El propietario confirmó en la sesión de trabajo que ya funcionan la confirmación de compra desde el carrito y el avance de pedido desde Cocina después de reparar el error SQL 1934.

Se conservan, entre otras, estas funciones:

- Menú con búsqueda y filtro por categoría, tarjetas de productos y opción **Ver no disponibles**. Los agotados aparecen al final y no pueden agregarse al carrito.
- Carrito con selección de modalidad, cliente opcional, datos de Delivery, observaciones, total y acción de confirmar.
- Seguimiento privado de pedidos.
- Administración de pedidos, Cocina, productos, categorías, inventario, clientes, pagos y promociones.
- Clientes y pedidos ficticios de demostración.
- Inicio con gráfica lineal de ventas netas de los últimos siete días y puntos con tooltip.
- Estadísticas con barras por producto, categoría o modalidad.
- Comprobante de pedido con logo, datos de cliente, detalle, descuentos, total y pagos.

## Ajustes de esta preparación

1. **Numeración visible de clientes:** la columna de la lista ahora muestra un número consecutivo de fila (`N.º`) y se recalcula al filtrar. La clave primaria real de `Cliente` se conserva internamente porque puede estar referenciada por pedidos; no se renumeran IDs de SQL ni de JSON.
2. **Diagnóstico más seguro:** los errores inesperados de administración, Cocina y la ventana pública se registran en `%LOCALAPPDATA%\BurdaBite\diagnostico-sql.log`. La interfaz muestra mensajes más claros y la ruta del registro, en vez de exponer el mensaje SQL completo.
3. **Carpeta SSMS:** `Create DB Local in SMS` incluye un instalador SQL autocontenido, consultas de verificación y exploración, una prueba transaccional que termina con `ROLLBACK`, una reparación no destructiva y consultas opcionales para probar productos agotados y reponerlos.
4. **Paquete limpio:** la distribución final excluye carpetas `bin`, `obj`, `.vs`, archivos `.user`, ejecutables y registros locales para evitar transportar cachés, estados personales o resultados antiguos de compilación.

## Base local de demostración

La instalación completa crea `BurgerBite_Demo` y carga 10 categorías, 40 productos, 30 clientes ficticios, 200 pedidos y 199 pagos. Inserta un único administrador académico local con hash de usuario, hash PBKDF2 y sal; no incorpora credenciales en texto plano. Las credenciales de prueba se conservan fuera del repositorio para la entrega docente.

Los scripts de creación y reparación son exclusivos de una base local. No deben ejecutarse en Azure ni sobre datos reales. El script de instalación se detiene si `BurgerBite_Demo` ya contiene tablas. Para actualizar procedimientos, vistas, permisos y contratos de una base local existente, se utiliza el script de reparación sin volver a cargar datos.

## Compilación y pruebas en Windows

Ejecutar desde PowerShell en la carpeta raíz que contiene `BurdaBite.slnx`:

```powershell
dotnet restore .\BurdaBite.slnx -p:TargetPlatformDisplayName=Windows

dotnet build .\BurdaBite.slnx -c Debug -p:TargetPlatformDisplayName=Windows
dotnet build .\BurdaBite.slnx -c Release -p:TargetPlatformDisplayName=Windows

dotnet run --project .\BurdaBite.Tests -c Debug -p:TargetPlatformDisplayName=Windows
dotnet run --project .\BurdaBite.Tests -c Release -p:TargetPlatformDisplayName=Windows

powershell -NoProfile -ExecutionPolicy Bypass -File .\Documentacion\Verificar_Interfaz.ps1 -Configuracion Release
```

La suite incluida contiene **30 casos base** y un caso opcional de integración LocalDB (**31 en total**). Después de compilar, abrir los formularios y controles en Visual Studio Designer y comprobar navegación, foco, tabulación, DPI 100/125/150 %, tamaños de ventana 1366×768 y 1920×1080, impresión y flujos reales de compra, Cocina, pagos, inventario y administración.

## Límites y comprobaciones pendientes

- Esta preparación se realizó en un entorno Linux sin SDK .NET, Windows Forms, SQL Server ni LocalDB. Por eso no es posible afirmar que los cambios de esta última pasada hayan sido compilados o ejecutados aquí. Las validaciones C# y SQL nuevas requieren ejecutarse en Windows con .NET 10 y LocalDB.
- La evidencia anterior registrada en `PROGRESO.md` reporta 30/30 pruebas base y compilaciones Debug/Release correctas antes de esta última preparación; se deben repetir los comandos anteriores sobre este paquete limpio.
- La factura se mantiene correctamente identificada como **comprobante no fiscal**. Para emitir una factura fiscal válida hacen falta los datos fiscales y el sistema de facturación autorizado del negocio; no se inventan RUC, DV, numeración fiscal ni impuestos.
- No se realizaron cambios en Azure, no se ejecutaron migraciones remotas, no se alteró ninguna base real y no se hicieron commits ni push.
