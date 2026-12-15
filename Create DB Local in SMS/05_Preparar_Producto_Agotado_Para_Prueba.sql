/*
    OPCIONAL - PREPARAR UN PRODUCTO AGOTADO PARA PROBAR EL MENÚ
    Modifica únicamente BurgerBite_Demo. No ejecutar en Azure ni en una base real.
    El producto BURDA-040 se ajusta a stock 0 mediante el procedimiento oficial,
    por lo que queda registrado el movimiento de inventario.
*/
USE [BurgerBite_Demo];
GO
IF CONVERT(INT, SERVERPROPERTY('EngineEdition')) IN (5, 8)
    THROW 50800, N'Este archivo es exclusivo de SQL Server local.', 1;
IF DB_NAME() <> N'BurgerBite_Demo'
    THROW 50800, N'Conéctate a BurgerBite_Demo.', 1;
GO
DECLARE @IdProducto INT, @StockActual INT;
SELECT @IdProducto = IdProducto, @StockActual = Stock
FROM dbo.Producto
WHERE Codigo = N'BURDA-040' AND Activo = 1;

IF @IdProducto IS NULL
    THROW 50810, N'No se encontró el producto BURDA-040.', 1;

IF @StockActual = 0
    PRINT N'El producto ya está agotado.';
ELSE
    EXEC dbo.sp_Inventario_Movimiento
        @IdProducto = @IdProducto,
        @TipoMovimiento = N'Ajuste',
        @Cantidad = 0,
        @Motivo = N'Prueba local: mostrar producto agotado en el menú',
        @IdUsuario = NULL;

SELECT Codigo, Nombre, Stock,
       CASE WHEN Stock = 0 THEN N'Agotado' ELSE N'Disponible' END AS Estado
FROM dbo.Producto
WHERE IdProducto = @IdProducto;
GO
