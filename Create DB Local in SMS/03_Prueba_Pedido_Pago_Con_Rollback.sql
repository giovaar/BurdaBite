/*
    BURDABITE - PRUEBA TRANSACCIONAL DE PEDIDO Y PAGO
    Ejecutar en BurgerBite_Demo.
    Crea un pedido, registra/confirmar un pago y avanza el pedido dentro de una
    transacción que SIEMPRE termina en ROLLBACK. No deja ventas ni descuentos de
    inventario permanentes. Los valores IDENTITY pueden avanzar aunque se revierta.
*/
USE [BurgerBite_Demo];
GO
IF CONVERT(INT, SERVERPROPERTY('EngineEdition')) IN (5, 8)
    THROW 50800, N'Este archivo es exclusivo de SQL Server local.', 1;
IF DB_NAME() <> N'BurgerBite_Demo'
    THROW 50800, N'Conéctate a BurgerBite_Demo.', 1;
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;

DECLARE @IdProducto INT, @StockAntes INT, @StockDurante INT;
DECLARE @IdPedido INT, @IdPago INT, @Total DECIMAL(12,2), @Referencia NVARCHAR(100);
DECLARE @Detalles dbo.TipoDetallePedido;
DECLARE @Pagos TABLE
(
    IdPago INT,
    IdPedido INT,
    MetodoPago NVARCHAR(20),
    Monto DECIMAL(12,2),
    Estado NVARCHAR(20)
);

BEGIN TRY
    BEGIN TRANSACTION;

    SELECT TOP (1)
        @IdProducto = p.IdProducto,
        @StockAntes = p.Stock
    FROM dbo.Producto AS p
    JOIN dbo.Categoria AS c ON c.IdCategoria = p.IdCategoria
    WHERE p.Activo = 1 AND c.Activo = 1 AND p.Stock >= 2
    ORDER BY p.IdProducto;

    IF @IdProducto IS NULL
        THROW 50801, N'No hay un producto activo con al menos dos unidades.', 1;

    INSERT INTO @Detalles (IdProducto, Cantidad, Observaciones)
    VALUES (@IdProducto, 2, N'Prueba automatizada SSMS; se revertirá');

    EXEC dbo.sp_Pedido_Registrar
        @Modalidad = N'Local',
        @Detalles = @Detalles,
        @Observaciones = N'Prueba SSMS con ROLLBACK',
        @PedidoCreado = @IdPedido OUTPUT,
        @EmitirResultado = 0;

    SELECT @Total = Total
    FROM dbo.Pedido
    WHERE IdPedido = @IdPedido;

    SET @Referencia = CONCAT(N'PRUEBA-SSMS-', REPLACE(CONVERT(NVARCHAR(36), NEWID()), N'-', N''));

    INSERT INTO @Pagos
    EXEC dbo.sp_Pago_Registrar
        @IdPedido = @IdPedido,
        @MetodoPago = N'Efectivo',
        @Monto = @Total,
        @Referencia = @Referencia;

    SELECT TOP (1) @IdPago = IdPago
    FROM @Pagos
    WHERE IdPedido = @IdPedido;

    EXEC dbo.sp_Pago_Estado
        @IdPago = @IdPago,
        @EstadoNuevo = N'Confirmado';

    EXEC dbo.sp_Pedido_CambiarEstado
        @IdPedido = @IdPedido,
        @EstadoNuevo = N'Confirmado',
        @EstadoEsperado = N'Pendiente';

    SELECT @StockDurante = Stock
    FROM dbo.Producto
    WHERE IdProducto = @IdProducto;

    SELECT
        N'ANTES DEL ROLLBACK' AS Momento,
        @IdPedido AS PedidoDePrueba,
        @IdPago AS PagoDePrueba,
        @Total AS Total,
        @StockAntes AS StockAntes,
        @StockDurante AS StockDurante,
        p.Estado AS EstadoPedido,
        pa.Estado AS EstadoPago
    FROM dbo.Pedido AS p
    JOIN dbo.Pago AS pa ON pa.IdPedido = p.IdPedido
    WHERE p.IdPedido = @IdPedido AND pa.IdPago = @IdPago;

    ROLLBACK TRANSACTION;

    SELECT
        N'DESPUÉS DEL ROLLBACK' AS Momento,
        CASE WHEN EXISTS (SELECT 1 FROM dbo.Pedido WHERE IdPedido = @IdPedido)
             THEN N'ERROR: el pedido quedó guardado' ELSE N'Correcto: pedido revertido' END AS Pedido,
        CASE WHEN EXISTS (SELECT 1 FROM dbo.Pago WHERE IdPago = @IdPago)
             THEN N'ERROR: el pago quedó guardado' ELSE N'Correcto: pago revertido' END AS Pago,
        p.Stock AS StockRestaurado,
        @StockAntes AS StockOriginal
    FROM dbo.Producto AS p
    WHERE p.IdProducto = @IdProducto;

    PRINT N'Prueba completada: el pedido y el pago se ejecutaron y luego se revirtieron.';
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
