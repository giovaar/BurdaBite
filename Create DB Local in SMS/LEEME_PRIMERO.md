# Create DB Local in SMS (SSMS)

Esta carpeta contiene consultas listas para crear, verificar y probar la base local de **BurdaBite** desde SQL Server Management Studio (SSMS).

## Requisitos

- Windows.
- SQL Server Express LocalDB (`(localdb)\MSSQLLocalDB`) o una instancia local de SQL Server Express.
- SQL Server Management Studio (SSMS).
- SDK .NET 10 para ejecutar la aplicación.
- Para usar `Iniciar_LocalDB.ps1`, también se requiere `sqlcmd` y `sqllocaldb` en el PATH.

## Primera instalación desde SSMS

1. Abre SSMS y conéctate con **Autenticación de Windows** al servidor `(localdb)\MSSQLLocalDB`.
2. Selecciona la base `master`.
3. Activa **Query → SQLCMD Mode**. El script usa `:ON ERROR EXIT` para detenerse ante el primer error.
4. Abre `00_Crear_BD_BurdaBite_Completa.sql` y ejecútalo completo con **F5**. Es autocontenido y no necesita archivos `:r` externos.
5. Revisa la pestaña **Messages** y el resumen final en **Results**. La instalación crea `BurgerBite_Demo`, las tablas, relaciones, restricciones, índices, procedimientos, vistas, roles, permisos y datos ficticios.
6. Ejecuta `01_Verificar_Instalacion.sql` y luego `02_Consultas_Prueba.sql` para revisar el contenido.

### Datos que se cargan

- 40 productos del catálogo BURDABITES.
- 10 clientes ficticios con teléfonos y correos de ejemplo.
- 200 pedidos de demostración (199 históricos y uno demorado) con detalles, historial y movimientos de inventario; 199 pagos, porque el pedido demorado queda pendiente.
- Promoción de demostración.

Los pedidos y clientes son datos ficticios; no representan ventas reales.

## Abrir BurdaBite y entrar en Administración

El script incluye **un único administrador académico local**, con hash SHA-256 del usuario, hash PBKDF2 de la contraseña y sal. No contiene el usuario ni la contraseña en texto plano. Utiliza las credenciales académicas entregadas privadamente por el propietario; no están publicadas en este repositorio.

Después de crear la base desde SSMS, abre PowerShell en la carpeta raíz del proyecto y ejecuta:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force
.\Iniciar_LocalDB.ps1
```

El indicador `-CrearCuenta` solo es necesario para una base local que todavía no tenga administrador. Si el script ya insertó la cuenta académica, el lanzador la conserva y no intenta sustituirla.

También puedes abrir `BurdaBite.slnx` en Visual Studio, seleccionar el perfil **BurdaBite (LocalDB)** y ejecutar el proyecto `BurdaBite.Presentacion`.

## Archivos incluidos

| Archivo | Uso |
|---|---|
| `00_Crear_BD_BurdaBite_Completa.sql` | Instalación completa desde una base vacía. No elimina una base existente. |
| `01_Verificar_Instalacion.sql` | Verifica tablas, datos, procedimientos, roles, opciones `QUOTED_IDENTIFIER` y restricciones. |
| `02_Consultas_Prueba.sql` | Consultas de solo lectura para productos, clientes, pedidos, pagos, inventario y estadísticas. |
| `03_Prueba_Pedido_Pago_Con_Rollback.sql` | Prueba el registro de pedido, pago y confirmación; termina con `ROLLBACK` para no conservar cambios. |
| `04_Reparar_Objetos_Sin_Perder_Datos.sql` | Reaplica procedimientos, vistas, permisos y contratos en una base local existente. No vuelve a cargar datos. |
| `05_Preparar_Producto_Agotado_Para_Prueba.sql` | Opcional: deja `BURDA-040` sin stock para comprobar que el menú lo muestre como no disponible. |
| `06_Reponer_Producto_Despues_De_Prueba.sql` | Opcional: restaura `BURDA-040` a 20 unidades (o al valor que indiques). |

## Si la base ya existe

- **No vuelvas a ejecutar** `00_Crear_BD_BurdaBite_Completa.sql` sobre una base que ya tiene tablas.
- Para actualizar los procedimientos, vistas, roles y contratos sin borrar pedidos ni volver a cargar datos, ejecuta `04_Reparar_Objetos_Sin_Perder_Datos.sql` conectado a `BurgerBite_Demo`.
- Si una instalación está incompleta y faltan tablas base, detente y conserva los mensajes de error para diagnosticarla; no uses un script destructivo.

## Prueba opcional de producto agotado

1. Ejecuta `05_Preparar_Producto_Agotado_Para_Prueba.sql`.
2. Abre el menú público de BurdaBite. `BURDA-040` debe aparecer con el estado **Agotado · No disponible** cuando esté habilitada la opción **Ver no disponibles**.
3. Para devolverlo al stock de demostración, ejecuta `06_Reponer_Producto_Despues_De_Prueba.sql`.

Estos dos scripts usan el procedimiento de inventario y dejan el movimiento registrado. Úsalos únicamente en `BurgerBite_Demo`.

## Seguridad y alcance

- Todos los scripts de esta carpeta están destinados a una base local de demostración.
- No los ejecutes en Azure, producción ni una base con datos reales.
- El script crea un único administrador académico local con hashes y sal; las credenciales se comparten solo por el canal privado previsto para el docente.
- El script de instalación se detiene si `BurgerBite_Demo` ya contiene tablas; no ejecuta `DROP DATABASE`, `TRUNCATE` ni borrado de datos.
