# Azure SQL

La configuración actual apunta al servidor del equipo y a la base `BurgerBite_Dev`. Gestiona las cadenas fuera de los archivos de entrega y configura las variables en el entorno del proceso que inicia la aplicación.

| Variable | Identidad |
|---|---|
| `BURGERBITE_CONNECTION_STRING` | Identidad de catálogo, pedidos y seguimiento. Solo rol `rol_burgerbite_cliente`. |
| `BURGERBITE_ADMIN_CONNECTION_STRING` | Identidad interna, exclusiva de estaciones de confianza. Solo rol `rol_burgerbite_admin`. |
| `BURGERBITE_PROVISION_CONNECTION_STRING` | Identidad temporal con permiso para ejecutar `sp_BurgerBite_Usuario_Inicial`. Exclusiva de la operación de aprovisionamiento. |

En cada cadena incluye `Server=tcp:sql-hpa3-grupo1.database.windows.net,1433;Database=BurgerBite_Dev;Encrypt=True;TrustServerCertificate=False;` y el método de autenticación autorizado por el titular. Los permisos se conceden a las identidades en la base. El indicador de la pantalla pública verifica si puede consultar el catálogo. Si Azure rechaza una operación, la aplicación mantiene el modo Azure y muestra el problema.

## Diagnóstico local sin operaciones comerciales

Ejecuta el diagnóstico con cada identidad y conserva el resultado como evidencia de configuración.

```powershell
dotnet .\BurdaBite.Presentacion\bin\Release\net10.0-windows\BurdaBite.Presentacion.dll --diagnostico-azure publico
dotnet .\BurdaBite.Presentacion\bin\Release\net10.0-windows\BurdaBite.Presentacion.dll --diagnostico-azure admin
```

El resultado confirma apertura y base seleccionada. Comprueba visibilidad, permiso EXECUTE y parámetros esperados de una selección de procedimientos. SQL Server puede ocultar un objeto sin permisos de metadatos. Si aparece «ausente o sin visibilidad», ejecuta el script 11 con el responsable de la base para distinguir ambas causas. Un resultado positivo requiere todavía pruebas de contratos completos, tipos de tabla, conjuntos de resultados y operaciones controladas. El botón **Reconectar** muestra el diagnóstico público cuando la aplicación está configurada para Azure.

## Inspección y aprobación

1. Abre la base de desarrollo en SSMS con acceso de solo lectura a metadatos. Ejecuta `11_Inspeccion_Contratos.sql` y conserva la salida en un canal restringido. Las definiciones de objetos podrían contener información histórica sensible. Este es el primer paso seguro para recuperar y contrastar los contratos; no aplica cambios.
2. Después de 11, ejecuta en SSMS `14_Verificacion_Accesos.sql` por separado con cada una de las identidades pública, administrativa y de aprovisionamiento. El script 14 es estrictamente de solo lectura: resume visibilidad y permiso `EXECUTE` de 21 procedimientos, permisos sobre dos tipos de tabla (TVP) y la presencia de los parámetros `@PedidoCreado` y `@EmitirResultado`. Sus resultados ayudan a distinguir un objeto ausente de uno sin visibilidad o sin permiso efectivo, pero no sustituyen las pruebas funcionales de contratos.
3. Compara tablas, tipos de tabla, parámetros, conjuntos de resultados y permisos reales con los scripts propuestos 04–06, 08, 10, 12 y 13. El contrato 10 depende de los parámetros de retorno propuestos en 05. Los scripts 01–03 describen la base de partida para una instalación vacía. Los ajustes actuales de 10, 12 y 13 están descritos en `05_Base_de_datos.md` y todavía son propuestas, no objetos validados del servidor.
4. Antes de aplicar 10, 12 o 13, verifica sus cambios en una copia aislada con el propietario. Estima bloqueos, revisa permisos efectivos y comprueba los importes y el origen de las reservas históricas. Prepara restauración o reversión y presenta la migración para autorización. **Aplicar 10, 12 o 13 sigue requiriendo contraste con los objetos reales, copia de prueba y autorización expresa.** Usa SQLCMD o SSMS en modo SQLCMD para los scripts con directivas. Los scripts 00, 07 y 09 son exclusivos de bases locales desechables.

Los pasos 11 y 14 son consultas seguras de inspección en SSMS; no se afirma que ya se hayan ejecutado en Azure ni en una base local. Tampoco se ha aplicado aquí ninguna de las propuestas 10, 12 o 13.

## Administrador inicial

Tras la aprobación y la instalación de contratos, concede a la identidad de aprovisionamiento acceso a `dbo.sp_BurgerBite_Usuario_Inicial`. En esa estación ejecuta desde la raíz:

```powershell
dotnet .\BurdaBite.Presentacion\bin\Release\net10.0-windows\BurdaBite.Presentacion.dll --aprovisionar-azure
```

Introduce la cuenta y la clave en el formulario. Negocio calcula SHA-256 del usuario normalizado y PBKDF2-SHA256 de la contraseña con 600 000 iteraciones y una sal aleatoria de 32 bytes. La base recibe bytes mediante parámetros y acepta el alta únicamente si la tabla Usuario está vacía. Retira el permiso temporal y la variable de esta estación tras verificar el primer inicio de sesión. Las instalaciones que ya tienen usuarios requieren verificar previamente su formato de hash y un procedimiento autorizado de recuperación o adopción.

## Puesta en servicio del propietario

El escritorio se conecta directamente a Azure. Una identidad instalada en un cliente puede usarse fuera del formulario. El bloqueo de tres intentos vive en la instancia de acceso y el verificador solo está reservado a la identidad interna. Antes de distribuir públicamente, mueve el acceso SQL, la autenticación y el control de intentos a una API con autorización por operación y límites de solicitudes. El equipo propietario debe aprovisionar sus identidades, separar desarrollo y producción, custodiar los accesos, probar recuperación y revisar el destino permitido en `AzurePedidos.Configurar` antes de compilar para su infraestructura. Si se utilizaron las credenciales compartidas de una copia anterior del script 08, rota esos accesos.
