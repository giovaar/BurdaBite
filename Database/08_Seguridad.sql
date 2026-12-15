-- Verificar la base de datos correcta
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
IF DB_NAME() <> N'BurgerBite_Dev' AND DB_NAME() NOT LIKE N'BurgerBite[_]Demo%'
    THROW 50001, 'Base de datos incorrecta.', 1;

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Crear roles de base de datos
    IF DATABASE_PRINCIPAL_ID(
        'rol_burgerbite_desarrollo'
    ) IS NULL
        CREATE ROLE rol_burgerbite_desarrollo;

    IF DATABASE_PRINCIPAL_ID(
        'rol_burgerbite_admin'
    ) IS NULL
        CREATE ROLE rol_burgerbite_admin;

    IF DATABASE_PRINCIPAL_ID(
        'rol_burgerbite_cliente'
    ) IS NULL
        CREATE ROLE rol_burgerbite_cliente;

    -- Permisos para desarrolladores
    GRANT SELECT, INSERT, UPDATE, DELETE
        ON SCHEMA::dbo
        TO rol_burgerbite_desarrollo;

    GRANT EXECUTE
        ON SCHEMA::dbo
        TO rol_burgerbite_desarrollo;

    GRANT VIEW DEFINITION
        TO rol_burgerbite_desarrollo;

    GRANT CREATE TABLE,
          CREATE VIEW,
          CREATE PROCEDURE,
          CREATE FUNCTION,
          CREATE TYPE
        TO rol_burgerbite_desarrollo;

    GRANT ALTER
        ON SCHEMA::dbo
        TO rol_burgerbite_desarrollo;

    -- Permisos administrativos de categorias
    GRANT EXECUTE ON dbo.sp_Categoria_Registrar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Categoria_Listar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Categoria_Modificar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Categoria_Estado
        TO rol_burgerbite_admin;

    -- Permisos administrativos de productos
    GRANT EXECUTE ON dbo.sp_Producto_Registrar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Producto_Listar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Producto_Modificar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Producto_Estado
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Producto_ImportarCSV
        TO rol_burgerbite_admin;

    -- Permisos administrativos de clientes
    GRANT EXECUTE ON dbo.sp_Cliente_Registrar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Cliente_Listar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Cliente_Modificar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Cliente_Estado
        TO rol_burgerbite_admin;

    -- Permisos administrativos de pedidos
    GRANT EXECUTE ON dbo.sp_Pedido_Registrar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Pedido_Listar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Pedido_Detalle
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Pedido_Historial
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Pedido_CambiarEstado
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Pedido_Cancelar
        TO rol_burgerbite_admin;

    -- Permisos administrativos de pagos
    GRANT EXECUTE ON dbo.sp_Pago_Registrar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Pago_Estado
        TO rol_burgerbite_admin;

    -- Permisos administrativos de inventario
    GRANT EXECUTE ON dbo.sp_Inventario_Movimiento
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Inventario_Listar
        TO rol_burgerbite_admin;

    -- Permisos administrativos de metas
    GRANT EXECUTE ON dbo.sp_MetaVenta_Registrar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_MetaVenta_Listar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_MetaVenta_Modificar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_MetaVenta_Estado
        TO rol_burgerbite_admin;

    -- Permisos administrativos de informes
    GRANT EXECUTE ON dbo.sp_EvolucionVentas
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_InformeVentas
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_EstadisticasProductos
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_EstadisticasCategorias
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_EstadisticasModalidad
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Alertas_Listar
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_ComprobantePedido
        TO rol_burgerbite_admin;

    GRANT EXECUTE ON dbo.sp_Dashboard
        TO rol_burgerbite_admin;

    -- Permitir consultar auditoria
    GRANT SELECT ON dbo.Auditoria
        TO rol_burgerbite_admin;

    -- Permitir utilizar tipos de tabla
    GRANT EXECUTE, REFERENCES
        ON TYPE::dbo.TipoDetallePedido
        TO rol_burgerbite_admin;

    GRANT EXECUTE, REFERENCES
        ON TYPE::dbo.TipoImportacionProducto
        TO rol_burgerbite_admin;

    -- Permisos del cliente
    GRANT SELECT ON dbo.vw_MenuDisponible
        TO rol_burgerbite_cliente;

    -- Restringir acceso directo a credenciales
    DENY SELECT, INSERT, UPDATE, DELETE
        ON dbo.Usuario
        TO rol_burgerbite_cliente;

    DENY SELECT, INSERT, UPDATE, DELETE
        ON dbo.Auditoria
        TO rol_burgerbite_cliente;

    -- Restringir informacion comercial
    DENY SELECT ON dbo.vw_Ventas
        TO rol_burgerbite_cliente;

    DENY SELECT ON dbo.vw_EvolucionVentas
        TO rol_burgerbite_cliente;

    DENY SELECT ON dbo.vw_CumplimientoMetas
        TO rol_burgerbite_cliente;

    DENY SELECT ON dbo.vw_AlertasInventario
        TO rol_burgerbite_cliente;

    DENY SELECT ON dbo.vw_AlertasPedidos
        TO rol_burgerbite_cliente;

    COMMIT TRANSACTION;

    PRINT 'Roles y permisos configurados correctamente.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
GO

-- Consultar roles creados
SELECT
    name AS NombreRol,
    type_desc AS Tipo
FROM sys.database_principals
WHERE name LIKE 'rol_burgerbite%';



GO
-- Registrar pedido desde el area publica
CREATE OR ALTER PROCEDURE dbo.sp_Cliente_CrearPedido
    @Modalidad NVARCHAR(20),
    @Detalles dbo.TipoDetallePedido READONLY,
    @Observaciones NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    EXEC dbo.sp_Pedido_Registrar
        @IdCliente = NULL,
        @IdUsuario = NULL,
        @Modalidad = @Modalidad,
        @Detalles = @Detalles,
        @Observaciones = @Observaciones;
END;
GO

-- Autorizar registro de pedidos publicos
-- El rol público usa únicamente el contrato con seguimiento del script 10.

GRANT EXECUTE, REFERENCES
    ON TYPE::dbo.TipoDetallePedido
    TO rol_burgerbite_cliente;
GO

-- Verificar permisos asignados
SELECT
    r.name AS Rol,
    p.permission_name AS Permiso,
    p.state_desc AS Estado,
    OBJECT_NAME(p.major_id) AS Objeto
FROM sys.database_permissions AS p
INNER JOIN sys.database_principals AS r
    ON p.grantee_principal_id = r.principal_id
WHERE r.name LIKE 'rol_burgerbite%'
ORDER BY r.name, p.permission_name;
