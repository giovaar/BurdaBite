# Conexión e instalación Azure SQL

Destino operativo **sql-hpa3-grupo1.database.windows.net**, TCP 1433, base **BurgerBite_Dev**. La estación requiere conectividad autorizada y un certificado TLS válido.

## Estaciones

Pulsa **Conexión SQL…** y usa la cuenta SQL limitada asignada para pedidos. La aplicación prueba el menú. DPAPI CurrentUser protege la configuración en %LOCALAPPDATA%\BurdaBite. Configura la conexión en cada equipo y perfil. En Administración, introduce primero la cuenta SQL administrativa y después el usuario interno. El diálogo administrativo permite actualizar la cuenta SQL. Ante el bloqueo interno por tres intentos espera 30 segundos.

Las variables de proceso **BURGERBITE_CONNECTION_STRING** y **BURGERBITE_ADMIN_CONNECTION_STRING** están disponibles cuando falta una configuración DPAPI legible. La cadena debe incluir Server=tcp:sql-hpa3-grupo1.database.windows.net,1433, Database=BurgerBite_Dev, Encrypt=True y TrustServerCertificate=False como propiedades separadas por punto y coma. Entrega los secretos por un canal privado.

**Permisos**. Rol cliente ejecuta menú, registro público, seguimiento y comprobante. Rol admin ejecuta procedimientos comerciales y obtiene el verificador de la cuenta interna. Rol desarrollo tiene las concesiones de DDL y DML del script 08 y se reserva a responsables. Revisa las pertenencias y permisos efectivos de las cuentas autorizadas con el script 14. Las cuentas de aplicación prescinden de db_owner.

**Profesor**. Para revisar el catálogo, el responsable puede entregar una identidad SQL individual temporal con EXECUTE de dbo.sp_BurgerBite_Menu y dbo.sp_BurdaBite_Contacto cuando exista. El rol cliente admite pedidos con autorización. Para administrar de forma independiente conviene una copia Azure de evaluación con datos simulados, un principal con rol_burgerbite_admin y una cuenta interna temporal creada interactivamente. En la base compartida el equipo puede conducir el recorrido administrativo.

## Actualización de la base existente

El script 25 permite consultar el estado general con `@Aplicar = 0`. Para identificar la cuenta académica en ese diagnóstico o aplicar la carga con autorización, asigna a `@UsuarioHashAcademico` el hash de usuario autorizado de 32 bytes en el editor local de SSMS. Mantén ese valor fuera de Git. El script 27 también abre en modo consulta.

1. En SSMS abre BurgerBite_Dev. Ejecuta 11 con una identidad autorizada para metadatos y 14 con las cuentas de aplicación. Contrasta procedimientos, parámetros, tipos y permisos. La estructura y el catálogo ya se aplicaron según el equipo.
2. Conserva la estructura, el usuario existente y la carga 25 ya confirmada. En SSMS abre **Database/27_Datos_Finales_Entrega.sql**. Selecciona **BurgerBite_Dev** en **sql-hpa3-grupo1.database.windows.net**. Mantén desactivado el modo SQLCMD y ejecuta el archivo completo con **@Aplicar = 0**.
3. Revisa el servidor, la base, la existencia de un usuario activo y el conteo de pedidos y productos. Comprueba los alias propuestos. Si SSMS devuelve un error de contrato o permiso, pasa solo el número de error al responsable.
4. Con autorización específica y una identidad de mantenimiento con acceso a los metadatos, a las tablas y a los procedimientos del script, cambia **@Aplicar = 0** a **@Aplicar = 1** en el editor de SSMS. Ejecuta el archivo completo. Conserva los resultados de conteos sin credenciales ni datos personales.
5. La primera aplicación incorpora hasta 80 pedidos simulados e incluye los seis estados comerciales. Con los 120 pedidos informados se esperan 200 antes de sumar compras adicionales. Una repetición completa el mismo lote con los mismos identificadores académicos y puede agregar metas y promociones de un nuevo período. Los insumos conservan el saldo y las alertas existentes.
6. Devuelve el editor a **@Aplicar = 0**. Abre Inicio, Estadísticas y Metas y completa el pedido de prueba autorizado. Los pedidos y cobros BB27 son simulados. Los movimientos de inventario que reserva BB27 conservan la fecha real de registro para mantener la secuencia de existencias.

## Instalación nueva

Para instalar en Azure, el responsable crea una base vacía **BurgerBite_Dev** en el destino autorizado. Ejecuta **26_Instalacion_Azure_Nueva.sql** con el modo SQLCMD activo. Ese instalador crea tablas, restricciones, procedimientos, roles y catálogo. Después aprovisiona interactivamente al administrador, asigna los roles con privilegios mínimos, verifica permisos con 14 y carga datos autorizados. El script 24 corresponde al antecedente de la base existente.

## Preparación por persona

Cada integrante del equipo utiliza la identidad SQL autorizada para su estación y la cuenta interna asignada. La evaluación con acceso independiente requiere cuentas temporales facilitadas por un canal privado.

## Diagnóstico

El estado de catálogo proviene de una lectura de menú. Cuando falla el procedimiento opcional de contacto, la aplicación conserva el contacto del perfil comercial. Si falla una actualización del menú conserva la vista anterior. Un reintento de pedido conserva su identificador de solicitud: Azure devuelve la confirmación original si ya lo registró. Si una operación administrativa deja un resultado incierto, revisa el listado antes de repetir. El diagnóstico local registra tipos y códigos de SQL. 18456 indica autenticación rechazada y 229 indica permiso insuficiente.
