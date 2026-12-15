# BurdaBite

BurdaBite es un sistema de escritorio para gestionar pedidos y la operación de un restaurante de comida rápida. La aplicación presenta la marca BURDABITES. El equipo entregó y defendió el proyecto final de Herramientas de Programación Aplicada III de la Universidad Tecnológica de Panamá.

## Funcionalidades

- **Clientes:** catálogo con búsqueda, categorías, promociones y disponibilidad; carrito con cantidades, descuentos y validación por modalidad; confirmación del pedido con método de pago y código privado.
- **Seguimiento:** consulta de estado y detalle por código, actualización manual o periódica y comprobante no fiscal con opción de impresión o PDF.
- **Administración:** acceso con usuario interno, panel de indicadores, gestión de productos, categorías, clientes, inventario, insumos y recetas de referencia.
- **Operación y análisis:** pedidos y cocina, cambios de estado, registro administrativo de pagos, promociones, metas, alertas, estadísticas e informes, con importación y exportación CSV.

Los datos del escenario académico son simulados. El sistema registra el método elegido y los cobros desde administración.

## Arquitectura y tecnologías

La solución [BurdaBite.slnx](BurdaBite.slnx) usa **C#**, **.NET 10**, **Windows Forms**, **NuGet**, **Microsoft.Data.SqlClient** y **Azure SQL** con procedimientos parametrizados. La dirección de dependencias es **Presentación → Negocio → Datos → SQL**. Las capas comparten los modelos de **Entidades**.

| Proyecto | Responsabilidad |
| --- | --- |
| `BurdaBite.Presentacion` | Interfaz pública y administrativa de Windows Forms. |
| `BurdaBite.Negocio` | Validaciones y reglas de pedidos, inventario, administración e informes. |
| `BurdaBite.Datos` | Acceso a SQL, persistencia local de prueba y configuración de conexiones. |
| `BurdaBite.Entidades` | Modelos y contratos compartidos. |
| `BurdaBite.Tests` | Pruebas automatizadas de negocio y casos de integración local opcionales. |

## Instalación y compilación

1. Instala Windows compatible con .NET 10 y el **SDK de .NET 10**. Para usar Visual Studio, instala **Desarrollo de escritorio de .NET**.
2. Con acceso al repositorio del equipo, clona `giovaar/BurdaBite` y abre `BurdaBite.slnx`.
3. Selecciona **BurdaBite.Presentacion** como proyecto de inicio y pulsa F5.

Desde PowerShell, en la raíz de la solución:

```powershell
git clone https://github.com/giovaar/BurdaBite.git
cd BurdaBite
dotnet restore BurdaBite.slnx -p:TargetPlatformDisplayName=Windows
dotnet build BurdaBite.slnx --no-restore -c Debug -p:TargetPlatformDisplayName=Windows
dotnet build BurdaBite.slnx --no-restore -c Release -p:TargetPlatformDisplayName=Windows
dotnet run --project BurdaBite.Tests --no-build -c Release -p:TargetPlatformDisplayName=Windows
```

Para comprobar la interfaz de la compilación Release en Windows, ejecuta `powershell -NoProfile -ExecutionPolicy Bypass -File .\Documentacion\Verificar_Interfaz.ps1 -Configuracion Release`.

## Configuración de datos

### Azure SQL

La aplicación operativa utiliza la base compartida `BurgerBite_Dev`. La estación necesita acceso al servidor por TCP 1433.

1. Abre **Conexión SQL…**, introduce la identidad SQL pública limitada que te asignó el equipo y pulsa **Probar y guardar**.
2. En **Administración**, configura la identidad SQL administrativa limitada. Luego inicia sesión con el usuario interno de la aplicación.
3. El estado inferior **Azure SQL · Catálogo disponible** indica que el menú respondió. Pulsa el estado para reintentar la consulta.

Las conexiones guardadas usan DPAPI y quedan vinculadas al usuario de Windows. La configuración por proceso usa `BURGERBITE_CONNECTION_STRING` y `BURGERBITE_ADMIN_CONNECTION_STRING`. Consulta los nombres y requisitos en la plantilla [`.env.example`](.env.example) y en la [guía de Azure](Documentacion/02_Azure.md). Guarda las credenciales y cadenas reales fuera de Git. Para una estación autorizada, los scripts 11 y 14 permiten consultar metadatos y permisos. Las cargas académicas y los scripts de instalación se conservan como referencia y requieren autorización para cualquier ejecución remota.

### Validación aislada

Las pruebas base usan datos temporales. Para un ensayo SQL local instala **SQL Server LocalDB** y abre en SSMS el instalador autocontenido de `Create DB Local in SMS` con modo SQLCMD sobre una instancia local nueva. Consulta la [guía de LocalDB](Documentacion/16_LocalDB.md) y los [scripts de SSMS](Create%20DB%20Local%20in%20SMS/LEEME_PRIMERO.md). Usa los scripts destructivos exclusivamente en una base local desechable.

## Documentación

- [Manual de usuario](Documentacion/03_Manuales.md) y [herramientas y CSV](Documentacion/06_Herramientas.md).
- [Diseño de la base de datos](Documentacion/05_Base_de_datos.md) e [informe académico público](Documentacion/11_Borrador_Informe.md).
- [Verificación de la entrega](Documentacion/10_Verificacion_Entrega.md), [plan](PLAN.md) y [registro de progreso](PROGRESO.md).

## Material académico público

- [Presentación](Documentacion/12_Borrador_Presentacion.md) y [guía de sustentación](Documentacion/09_Sustentacion.md).
- [Comprobante de demostración](Documentacion/Evidencias/Comprobante.pdf).

Autoría del equipo BurdaBite, Universidad Tecnológica de Panamá.
