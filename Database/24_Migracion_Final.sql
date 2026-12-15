:ON ERROR EXIT
-- Ejecuta desde la raíz de la solución. En SSMS, sustituye los prefijos Database/ de :r por rutas absolutas a los archivos extraídos.
:setvar Aplicar "NO"

IF DB_NAME()<>N'BurgerBite_Dev' OR CONVERT(int,SERVERPROPERTY('EngineEdition'))<>5
    THROW 52000,N'Conéctate exclusivamente a BurgerBite_Dev en Azure SQL.',1;
IF N'$(Aplicar)'<>N'SI'
    THROW 52001,N'Ejecuta 11 y 14, revisa los contratos y confirma respaldo lógico antes de cambiar Aplicar a SI.',1;
IF OBJECT_ID(N'dbo.Pedido',N'U') IS NULL OR OBJECT_ID(N'dbo.Producto',N'U') IS NULL
    OR TYPE_ID(N'dbo.TipoDetallePedido') IS NULL OR TYPE_ID(N'dbo.TipoImportacionProducto') IS NULL
    OR COL_LENGTH(N'dbo.Usuario',N'UsuarioHash')<>32 OR COL_LENGTH(N'dbo.Usuario',N'ContrasenaHash') NOT IN (32,64)
    OR COL_LENGTH(N'dbo.Usuario',N'Sal')<>32
    OR COL_LENGTH(N'dbo.Usuario',N'UsuarioHash') IS NULL OR COL_LENGTH(N'dbo.Usuario',N'ContrasenaHash') IS NULL
    OR COL_LENGTH(N'dbo.Usuario',N'Sal') IS NULL
    THROW 52002,N'El esquema revisado no satisface los prerrequisitos.',1;
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH(N'dbo.Producto',N'Imagen') IS NULL
    ALTER TABLE dbo.Producto ADD Imagen nvarchar(500) NULL;
IF DATABASE_PRINCIPAL_ID(N'rol_burgerbite_cliente') IS NULL CREATE ROLE rol_burgerbite_cliente;
IF DATABASE_PRINCIPAL_ID(N'rol_burgerbite_admin') IS NULL CREATE ROLE rol_burgerbite_admin;
GO
-- Las definiciones 04 y 05 deben contrastarse con procedimientos y triggers remotos en una copia.
-- 05 instala las columnas y parámetros de los que dependen 10 y 13.
:r "Database/04_Procedimientos_CRUD.sql"
:r "Database/05_Procedimientos_Operaciones.sql"
:r "Database/10_Contrato_Publico.sql"
:r "Database/12_Propuesta_Promociones_Usuario.sql"
:r "Database/13_Propuesta_Administracion.sql"
:r "Database/17_Insumos.sql"
:r "Database/23_Configuracion_Central.sql"

GRANT EXECUTE, REFERENCES ON TYPE::dbo.TipoDetallePedido TO rol_burgerbite_cliente;
GRANT EXECUTE, REFERENCES ON TYPE::dbo.TipoImportacionProducto TO rol_burgerbite_admin;
DECLARE @Nombre sysname, @Sql nvarchar(512);
DECLARE permisos CURSOR LOCAL FAST_FORWARD FOR
    SELECT Nombre FROM (VALUES
      (N'sp_Categoria_Registrar'),(N'sp_Categoria_Modificar'),(N'sp_Categoria_Estado'),
      (N'sp_Producto_Registrar'),(N'sp_Producto_Modificar'),(N'sp_Producto_Estado'),(N'sp_Producto_ImportarCSV'),
      (N'sp_Cliente_Registrar'),(N'sp_Cliente_Modificar'),(N'sp_Cliente_Estado'),
      (N'sp_MetaVenta_Registrar'),(N'sp_MetaVenta_Modificar'),(N'sp_MetaVenta_Estado'),
      (N'sp_Pedido_CambiarEstado'),(N'sp_Pago_Registrar'),(N'sp_Pago_Estado'),(N'sp_Inventario_Movimiento')
    ) AS Lista(Nombre);
OPEN permisos;
FETCH NEXT FROM permisos INTO @Nombre;
WHILE @@FETCH_STATUS=0
BEGIN
    IF OBJECT_ID(N'dbo.'+@Nombre,N'P') IS NULL THROW 52003,N'Falta un procedimiento administrativo previsto.',1;
    SET @Sql=N'GRANT EXECUTE ON dbo.'+QUOTENAME(@Nombre)+N' TO rol_burgerbite_admin;';
    EXEC sys.sp_executesql @Sql;
    FETCH NEXT FROM permisos INTO @Nombre;
END;
CLOSE permisos;
DEALLOCATE permisos;
COMMIT TRANSACTION;
GO
:r "Database/14_Verificacion_Accesos.sql"



-- Consultar usuarios internos de BURDABITES
SELECT IdUsuario, NombreCompleto, Activo
FROM dbo.Usuario;