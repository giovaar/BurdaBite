/*
    BURDABITE - VERIFICACIÓN DE LA BASE LOCAL
    Ejecutar después de 00_Crear_BD_BurdaBite_Completa.sql.
    Solo lectura, excepto DBCC CHECKCONSTRAINTS que valida restricciones.
*/
USE [BurgerBite_Demo];
GO
IF CONVERT(INT, SERVERPROPERTY('EngineEdition')) IN (5, 8)
    THROW 50800, N'Este archivo es exclusivo de SQL Server local.', 1;
IF DB_NAME() <> N'BurgerBite_Demo'
    THROW 50800, N'Conéctate a BurgerBite_Demo.', 1;
GO
SET NOCOUNT ON;

SELECT
    DB_NAME() AS BaseDatos,
    ORIGINAL_LOGIN() AS LoginWindows,
    SERVERPROPERTY('ServerName') AS Servidor;

SELECT
    (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0) AS TablasUsuario,
    (SELECT COUNT(*) FROM sys.views WHERE is_ms_shipped = 0) AS Vistas,
    (SELECT COUNT(*) FROM sys.procedures WHERE is_ms_shipped = 0) AS Procedimientos,
    (SELECT COUNT(*) FROM sys.foreign_keys) AS Relaciones,
    (SELECT COUNT(*) FROM sys.check_constraints) AS Restricciones,
    (SELECT COUNT(*) FROM sys.table_types WHERE is_user_defined = 1) AS TiposTabla,
    (SELECT COUNT(*) FROM sys.database_principals WHERE name LIKE N'rol_burgerbite%') AS RolesBurdaBite;

SELECT N'Categorías' AS Tabla, COUNT(*) AS Registros FROM dbo.Categoria
UNION ALL SELECT N'Productos', COUNT(*) FROM dbo.Producto
UNION ALL SELECT N'Clientes', COUNT(*) FROM dbo.Cliente
UNION ALL SELECT N'Pedidos', COUNT(*) FROM dbo.Pedido
UNION ALL SELECT N'Detalles', COUNT(*) FROM dbo.DetallePedido
UNION ALL SELECT N'Pagos', COUNT(*) FROM dbo.Pago
UNION ALL SELECT N'Promociones', COUNT(*) FROM dbo.Promocion
UNION ALL SELECT N'Historial', COUNT(*) FROM dbo.HistorialPedido
UNION ALL SELECT N'Movimientos de inventario', COUNT(*) FROM dbo.MovimientoInventario
UNION ALL SELECT N'Auditoría', COUNT(*) FROM dbo.Auditoria
ORDER BY Tabla;

SELECT
    COUNT(*) AS ProcedimientosTotales,
    SUM(CASE WHEN uses_quoted_identifier = 1 AND uses_ansi_nulls = 1 THEN 1 ELSE 0 END) AS ProcedimientosConOpcionesCorrectas,
    SUM(CASE WHEN uses_quoted_identifier = 0 OR uses_ansi_nulls = 0 THEN 1 ELSE 0 END) AS ProcedimientosPorRevisar
FROM sys.sql_modules AS m
JOIN sys.objects AS o ON o.object_id = m.object_id
WHERE o.type = N'P' AND o.is_ms_shipped = 0;

SELECT
    p.Codigo,
    p.Nombre,
    p.Stock,
    p.StockMinimo,
    p.Activo,
    CASE
        WHEN p.Activo = 0 THEN N'Deshabilitado'
        WHEN p.Stock = 0 THEN N'Agotado'
        WHEN p.Stock <= p.StockMinimo THEN N'Stock bajo'
        ELSE N'Disponible'
    END AS EstadoInventario
FROM dbo.Producto AS p
ORDER BY p.Nombre;

DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO
