SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Propuesta nueva. Conserva la forma del carrito utilizada por 08–10.
IF TYPE_ID(N'dbo.TipoDetallePedido') IS NULL
    EXEC(N'CREATE TYPE dbo.TipoDetallePedido AS TABLE (
        IdProducto INT NOT NULL PRIMARY KEY, Cantidad INT NOT NULL, Observaciones NVARCHAR(250) NULL)');
GO

-- Columnas nuevas. NULL distingue el histórico que carece de estos datos.
IF COL_LENGTH(N'dbo.DetallePedido', N'Descuento') IS NULL
    ALTER TABLE dbo.DetallePedido ADD Descuento DECIMAL(12,2) NULL;
GO

-- La restricción es de tabla porque valida Descuento contra Cantidad y PrecioUnitario.
-- Se comprueba por separado para permitir reparar una instalación parcial.
IF NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.DetallePedido')
      AND name = N'CK_DetallePedido_Descuento'
)
    ALTER TABLE dbo.DetallePedido
        ADD CONSTRAINT CK_DetallePedido_Descuento
        CHECK (Descuento IS NULL OR (Descuento >= 0 AND Descuento <= CONVERT(DECIMAL(18,2), Cantidad * PrecioUnitario)));
GO

IF COL_LENGTH(N'dbo.Pago', N'FechaConfirmacion') IS NULL
    ALTER TABLE dbo.Pago ADD FechaConfirmacion DATETIME2 NULL;
GO

-- Reservar existencias, calcular el mayor descuento vigente y guardar el pedido.
CREATE OR ALTER PROCEDURE dbo.sp_Pedido_Registrar
    @Modalidad NVARCHAR(20), @Detalles dbo.TipoDetallePedido READONLY,
    @IdCliente INT = NULL, @IdUsuario INT = NULL, @Observaciones NVARCHAR(500) = NULL,
    @PedidoCreado INT = NULL OUTPUT, @EmitirResultado BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM @Detalles) OR EXISTS (SELECT 1 FROM @Detalles WHERE Cantidad <= 0)
        THROW 50510, N'Revisa las cantidades del carrito.', 1;

    DECLARE @Ahora DATETIME2 = SYSUTCDATETIME(), @Subtotal DECIMAL(12,2), @Descuento DECIMAL(12,2);
    DECLARE @Lineas TABLE (IdProducto INT PRIMARY KEY, Cantidad INT, Precio DECIMAL(10,2),
        Stock INT, DescuentoUnitario DECIMAL(10,2), Observaciones NVARCHAR(250));
    DECLARE @Propia BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;

    BEGIN TRY
        IF @Propia = 1 BEGIN TRANSACTION;
        INSERT @Lineas
        SELECT p.IdProducto, d.Cantidad, p.Precio, p.Stock,
            ROUND(p.Precio * ISNULL(pr.Porcentaje, 0) / 100, 2), d.Observaciones
        FROM @Detalles AS d
        JOIN dbo.Producto AS p WITH (UPDLOCK, HOLDLOCK) ON p.IdProducto = d.IdProducto
        JOIN dbo.Categoria AS c WITH (HOLDLOCK) ON c.IdCategoria = p.IdCategoria
        OUTER APPLY (
            SELECT MAX(PorcentajeDescuento) AS Porcentaje
            FROM dbo.Promocion
            WHERE IdProducto = p.IdProducto AND Activo = 1 AND FechaInicio <= @Ahora AND @Ahora < FechaFin
        ) AS pr
        WHERE p.Activo = 1 AND c.Activo = 1 AND p.Stock >= d.Cantidad;
        IF @@ROWCOUNT <> (SELECT COUNT(*) FROM @Detalles)
            THROW 50511, N'Uno de los productos ya no tiene existencias suficientes.', 1;

        SELECT @Subtotal = SUM(Cantidad * Precio), @Descuento = SUM(Cantidad * DescuentoUnitario)
        FROM @Lineas;
        INSERT dbo.Pedido (IdCliente, IdUsuario, FechaPedido, Modalidad, Observaciones, Subtotal, Descuento)
        VALUES (@IdCliente, @IdUsuario, @Ahora, @Modalidad, @Observaciones, @Subtotal, @Descuento);
        SET @PedidoCreado = CONVERT(INT, SCOPE_IDENTITY());

        INSERT dbo.DetallePedido (IdPedido, IdProducto, Cantidad, PrecioUnitario, Observaciones, Descuento)
        SELECT @PedidoCreado, IdProducto, Cantidad, Precio, Observaciones, DescuentoUnitario * Cantidad FROM @Lineas;
        UPDATE p SET Stock = l.Stock - l.Cantidad
        FROM dbo.Producto AS p JOIN @Lineas AS l ON l.IdProducto = p.IdProducto;
        INSERT dbo.MovimientoInventario
            (IdProducto, IdUsuario, IdPedido, TipoMovimiento, Cantidad, StockAnterior, StockNuevo, Motivo)
        SELECT IdProducto, @IdUsuario, @PedidoCreado, N'Salida', Cantidad, Stock, Stock - Cantidad, N'Registro de pedido'
        FROM @Lineas;
        INSERT dbo.HistorialPedido (IdPedido, IdUsuario, EstadoNuevo)
        VALUES (@PedidoCreado, @IdUsuario, N'Pendiente');

        IF @Propia = 1 COMMIT TRANSACTION;
        IF @EmitirResultado = 1
            SELECT IdPedido, Subtotal, Descuento, Total, Estado FROM dbo.Pedido WHERE IdPedido = @PedidoCreado;
    END TRY
    BEGIN CATCH
        IF @Propia = 1 AND XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

-- Consultar pedidos, sus líneas y el historial administrativo.
CREATE OR ALTER PROCEDURE dbo.sp_Pedido_Listar
    @FechaInicio DATE = NULL, @FechaFin DATE = NULL, @Estado NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Pedido
    WHERE (@Estado IS NULL OR Estado = @Estado)
      AND (@FechaInicio IS NULL OR CONVERT(DATE, DATEADD(HOUR, -5, FechaPedido)) >= @FechaInicio)
      AND (@FechaFin IS NULL OR CONVERT(DATE, DATEADD(HOUR, -5, FechaPedido)) <= @FechaFin)
    ORDER BY FechaPedido DESC, IdPedido DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Pedido_Detalle @IdPedido INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.*, p.Nombre AS Producto, c.Nombre AS Categoria
    FROM dbo.DetallePedido AS d
    JOIN dbo.Producto AS p ON p.IdProducto = d.IdProducto
    JOIN dbo.Categoria AS c ON c.IdCategoria = p.IdCategoria
    WHERE d.IdPedido = @IdPedido ORDER BY d.IdDetalle;
    SELECT * FROM dbo.Pago WHERE IdPedido = @IdPedido ORDER BY IdPago;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Pedido_Historial @IdPedido INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.HistorialPedido WHERE IdPedido = @IdPedido ORDER BY IdHistorial;
END;
GO

-- Avanzar o cancelar con bloqueo compartido por las operaciones de pagos.
CREATE OR ALTER PROCEDURE dbo.sp_Pedido_CambiarEstado
    @IdPedido INT, @EstadoNuevo NVARCHAR(20), @IdUsuario INT = NULL,
    @EstadoEsperado NVARCHAR(20) = NULL, @Motivo NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Anterior NVARCHAR(20);
        SELECT @Anterior = Estado FROM dbo.Pedido WITH (UPDLOCK, HOLDLOCK) WHERE IdPedido = @IdPedido;
        IF @Anterior IS NULL OR @EstadoNuevo IS NULL OR @Anterior IN (N'Entregado', N'Cancelado')
           OR (@EstadoEsperado IS NOT NULL AND @Anterior <> @EstadoEsperado)
            THROW 50512, N'El estado cambió o el pedido ya está cerrado.', 1;

        IF @EstadoNuevo = N'Cancelado'
        BEGIN
            IF NULLIF(TRIM(@Motivo), N'') IS NULL
                THROW 50513, N'Indica el motivo de cancelación.', 1;
            IF EXISTS (SELECT 1 FROM dbo.Pago WHERE IdPedido = @IdPedido AND Estado = N'Confirmado')
                THROW 50514, N'El pedido tiene pagos confirmados.', 1;
            -- Los pedidos históricos deben mostrar una reserva de existencias vinculada.
            IF EXISTS (
                SELECT 1 FROM dbo.DetallePedido AS d
                WHERE d.IdPedido = @IdPedido
                GROUP BY d.IdProducto
                HAVING SUM(d.Cantidad) <> COALESCE((
                    SELECT SUM(m.Cantidad) FROM dbo.MovimientoInventario AS m
                    WHERE m.IdPedido = @IdPedido AND m.IdProducto = d.IdProducto AND m.TipoMovimiento = N'Salida'
                ), 0)
            )
                THROW 50521, N'No se pudo verificar la reserva original de inventario.', 1;
            DECLARE @Devueltos TABLE (IdProducto INT, Anterior INT, Nuevo INT);
            UPDATE p SET Stock = p.Stock + d.Cantidad
                OUTPUT inserted.IdProducto, deleted.Stock, inserted.Stock INTO @Devueltos
            FROM dbo.Producto AS p
            JOIN (SELECT IdProducto, SUM(Cantidad) AS Cantidad FROM dbo.DetallePedido
                  WHERE IdPedido = @IdPedido GROUP BY IdProducto) AS d ON d.IdProducto = p.IdProducto;
            INSERT dbo.MovimientoInventario
                (IdProducto, IdUsuario, IdPedido, TipoMovimiento, Cantidad, StockAnterior, StockNuevo, Motivo)
            SELECT IdProducto, @IdUsuario, @IdPedido, N'Devolucion', Nuevo - Anterior, Anterior, Nuevo, @Motivo
            FROM @Devueltos;
            UPDATE dbo.Pago SET Estado = N'Anulado' WHERE IdPedido = @IdPedido AND Estado = N'Pendiente';
        END
        ELSE IF @EstadoNuevo <> CASE @Anterior
            WHEN N'Pendiente' THEN N'Confirmado'
            WHEN N'Confirmado' THEN N'En preparación'
            WHEN N'En preparación' THEN N'Listo'
            WHEN N'Listo' THEN N'Entregado' END
            THROW 50515, N'La transición de estado no está autorizada.', 1;

        UPDATE dbo.Pedido SET Estado = @EstadoNuevo WHERE IdPedido = @IdPedido;
        INSERT dbo.HistorialPedido (IdPedido, IdUsuario, EstadoAnterior, EstadoNuevo, Observaciones)
        VALUES (@IdPedido, @IdUsuario, @Anterior, @EstadoNuevo, @Motivo);
        INSERT dbo.Auditoria (IdUsuario, Accion, TablaAfectada, IdRegistro, ValorAnterior, ValorNuevo)
        VALUES (@IdUsuario, N'Cambio de estado', N'Pedido', @IdPedido, @Anterior, @EstadoNuevo);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Pedido_Cancelar @IdPedido INT, @Motivo NVARCHAR(250), @IdUsuario INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    EXEC dbo.sp_Pedido_CambiarEstado @IdPedido, N'Cancelado', @IdUsuario, @Motivo = @Motivo;
END;
GO

-- Registrar pagos administrativos y evitar superar el saldo o repetir una referencia.
CREATE OR ALTER PROCEDURE dbo.sp_Pago_Registrar
    @IdPedido INT, @MetodoPago NVARCHAR(20), @Monto DECIMAL(12,2), @Referencia NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Total DECIMAL(13,2), @IdPago INT;
        SELECT @Total = Total FROM dbo.Pedido WITH (UPDLOCK, HOLDLOCK)
        WHERE IdPedido = @IdPedido AND Estado <> N'Cancelado';
        IF @Total IS NULL OR @Monto IS NULL OR @Monto <= 0 OR @Monto + (
            SELECT COALESCE(SUM(Monto), 0) FROM dbo.Pago WHERE IdPedido = @IdPedido AND Estado <> N'Anulado') > @Total
            THROW 50516, N'Revisa el saldo disponible.', 1;

        SET @Referencia = NULLIF(TRIM(@Referencia), N'');
        IF @Referencia IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Pago WITH (UPDLOCK, HOLDLOCK)
            WHERE MetodoPago = @MetodoPago AND Referencia = @Referencia AND Estado <> N'Anulado')
            THROW 50517, N'La referencia de pago ya está registrada.', 1;
        INSERT dbo.Pago (IdPedido, MetodoPago, Monto, Referencia)
        VALUES (@IdPedido, @MetodoPago, @Monto, @Referencia);
        SET @IdPago = CONVERT(INT, SCOPE_IDENTITY());
        INSERT dbo.Auditoria (Accion, TablaAfectada, IdRegistro) VALUES (N'Registro de pago', N'Pago', @IdPago);
        COMMIT TRANSACTION;
        SELECT IdPago, IdPedido, MetodoPago, Monto, Estado FROM dbo.Pago WHERE IdPago = @IdPago;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Pago_Estado @IdPago INT, @EstadoNuevo NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @IdPedido INT, @EstadoPedido NVARCHAR(20);
        SELECT @IdPedido = IdPedido FROM dbo.Pago WHERE IdPago = @IdPago;
        SELECT @EstadoPedido = Estado FROM dbo.Pedido WITH (UPDLOCK, HOLDLOCK) WHERE IdPedido = @IdPedido;
        IF @EstadoPedido IS NULL OR @EstadoPedido = N'Cancelado' OR @EstadoNuevo IS NULL
           OR @EstadoNuevo NOT IN (N'Confirmado', N'Anulado')
            THROW 50518, N'Revisa el estado del pedido y del pago.', 1;
        UPDATE dbo.Pago SET Estado = @EstadoNuevo,
            FechaConfirmacion = CASE WHEN @EstadoNuevo = N'Confirmado' THEN SYSUTCDATETIME() END
        WHERE IdPago = @IdPago AND Estado = N'Pendiente';
        IF @@ROWCOUNT = 0 THROW 50518, N'Solo se pueden cambiar pagos pendientes.', 1;
        INSERT dbo.Auditoria (Accion, TablaAfectada, IdRegistro, ValorAnterior, ValorNuevo)
        VALUES (N'Cambio de estado', N'Pago', @IdPago, N'Pendiente', @EstadoNuevo);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

-- Ajuste expresa la existencia final. Entrada, salida y devolución expresan un delta positivo.
CREATE OR ALTER PROCEDURE dbo.sp_Inventario_Movimiento
    @IdProducto INT, @TipoMovimiento NVARCHAR(20), @Cantidad INT, @Motivo NVARCHAR(250), @IdUsuario INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NULLIF(TRIM(@Motivo), N'') IS NULL OR @Cantidad IS NULL OR @TipoMovimiento IS NULL
       OR @TipoMovimiento NOT IN (N'Entrada', N'Salida', N'Ajuste', N'Devolucion')
       OR (@TipoMovimiento <> N'Ajuste' AND @Cantidad <= 0)
        THROW 50519, N'Revisa el tipo, la cantidad y el motivo.', 1;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Anterior INT, @Nuevo BIGINT;
        SELECT @Anterior = Stock FROM dbo.Producto WITH (UPDLOCK, HOLDLOCK) WHERE IdProducto = @IdProducto;
        SET @Nuevo = CASE @TipoMovimiento
            WHEN N'Ajuste' THEN @Cantidad
            WHEN N'Salida' THEN CONVERT(BIGINT, @Anterior) - @Cantidad
            ELSE CONVERT(BIGINT, @Anterior) + @Cantidad END;
        IF @Nuevo IS NULL OR @Nuevo NOT BETWEEN 0 AND 2147483647 OR @Nuevo = @Anterior
            THROW 50520, N'El movimiento no produce una existencia válida.', 1;
        UPDATE dbo.Producto SET Stock = @Nuevo WHERE IdProducto = @IdProducto;
        INSERT dbo.MovimientoInventario
            (IdProducto, IdUsuario, TipoMovimiento, Cantidad, StockAnterior, StockNuevo, Motivo)
        VALUES (@IdProducto, @IdUsuario, @TipoMovimiento, ABS(@Nuevo - @Anterior), @Anterior, @Nuevo, @Motivo);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Inventario_Listar @IdProducto INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.MovimientoInventario
    WHERE @IdProducto IS NULL OR IdProducto = @IdProducto ORDER BY FechaMovimiento DESC, IdMovimiento DESC;
END;
GO
