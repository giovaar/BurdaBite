/*
    OPCIONAL - RESTAURAR EL STOCK DEL PRODUCTO DE PRUEBA
    Por defecto devuelve BURDA-040 a 20 unidades, el stock inicial del catálogo.
    Cambia @StockObjetivo si deseas otra cantidad. Solo para BurgerBite_Demo.
*/
USE [BurgerBite_Demo];
GO
IF CONVERT(INT, SERVERPROPERTY('EngineEdition')) IN (5, 8)
    THROW 50800, N'Este archivo es exclusivo de SQL Server local.', 1;
IF DB_NAME() <> N'BurgerBite_Demo'
    THROW 50800, N'Conéctate a BurgerBite_Demo.', 1;
GO
DECLARE @IdProducto INT, @StockActual INT;
DECLARE @StockObjetivo INT = 20; -- Modifica este valor si lo necesitas.

SELECT @IdProducto = IdProducto, @StockActual = Stock
FROM dbo.Producto
WHERE Codigo = N'BURDA-040' AND Activo = 1;

IF @IdProducto IS NULL
    THROW 50811, N'No se encontró el producto BURDA-040.', 1;
IF @StockObjetivo < 0
    THROW 50812, N'El stock objetivo no puede ser negativo.', 1;

IF @StockActual = @StockObjetivo
    PRINT N'El producto ya tiene el stock objetivo.';
ELSE
    EXEC dbo.sp_Inventario_Movimiento
        @IdProducto = @IdProducto,
        @TipoMovimiento = N'Ajuste',
        @Cantidad = @StockObjetivo,
        @Motivo = N'Prueba local: restaurar stock después de validar agotados',
        @IdUsuario = NULL;

SELECT Codigo, Nombre, Stock,
       CASE WHEN Stock = 0 THEN N'Agotado' ELSE N'Disponible' END AS Estado
FROM dbo.Producto
WHERE IdProducto = @IdProducto;
GO
