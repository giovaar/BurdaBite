:ON ERROR EXIT
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
-- Propuesta incremental. En Azure requiere comparar 05 y aprobar la migración antes de aplicar.
IF DB_NAME() <> N'BurgerBite_Dev' AND DB_NAME() NOT LIKE N'BurgerBite[_]Demo%'
    THROW 50001, N'Base de datos incorrecta.', 1;
IF NOT EXISTS (SELECT 1 FROM sys.parameters WHERE object_id = OBJECT_ID(N'dbo.sp_Pedido_Registrar')
               AND name = N'@PedidoCreado' AND is_output = 1)
    OR NOT EXISTS (SELECT 1 FROM sys.parameters WHERE object_id = OBJECT_ID(N'dbo.sp_Pedido_Registrar')
               AND name = N'@EmitirResultado')
    OR TYPE_ID(N'dbo.TipoDetallePedido') IS NULL
    OR DATABASE_PRINCIPAL_ID(N'rol_burgerbite_cliente') IS NULL
    THROW 50002, N'Faltan los objetos originales del flujo público.', 1;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF COL_LENGTH(N'dbo.Pedido', N'MetodoPagoElegido') IS NULL
    ALTER TABLE dbo.Pedido ADD MetodoPagoElegido NVARCHAR(20) NULL
        CONSTRAINT CK_Pedido_MetodoPagoElegido CHECK (MetodoPagoElegido IN (N'Efectivo', N'Yappy', N'Tarjeta', N'Transferencia'));
IF OBJECT_ID(N'dbo.PedidoSeguimiento', N'U') IS NULL
    CREATE TABLE dbo.PedidoSeguimiento
    (
        Solicitud UNIQUEIDENTIFIER PRIMARY KEY,
        IdPedido INT NOT NULL UNIQUE REFERENCES dbo.Pedido(IdPedido),
        Token BINARY(32) NOT NULL UNIQUE
    );
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Menu
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Ahora DATETIME2 = SYSUTCDATETIME();
    SELECT p.IdProducto, p.IdCategoria, p.Codigo, p.Nombre,
        ISNULL(p.Descripcion, N'') AS Descripcion, p.Precio, p.Stock,
        c.Nombre AS Categoria,
        CONVERT(DECIMAL(10,2), ROUND(p.Precio * ISNULL(pr.Porcentaje, 0) / 100, 2)) AS DescuentoUnitario,
        COALESCE(p.Imagen, N'') AS Imagen
    FROM dbo.Producto AS p
    JOIN dbo.Categoria AS c ON c.IdCategoria = p.IdCategoria
    OUTER APPLY
    (
        SELECT MAX(PorcentajeDescuento) AS Porcentaje
        FROM dbo.Promocion
        WHERE IdProducto = p.IdProducto AND Activo = 1
          AND FechaInicio <= @Ahora AND @Ahora < FechaFin
    ) AS pr
    WHERE p.Activo = 1 AND c.Activo = 1
    ORDER BY c.Nombre, p.Nombre;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_PedidoPublico
    @Solicitud UNIQUEIDENTIFIER,
    @Modalidad NVARCHAR(20),
    @Detalles dbo.TipoDetallePedido READONLY,
    @Observaciones NVARCHAR(500) = NULL,
    @MetodoPagoElegido NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF @Solicitud IS NULL OR @Solicitud = '00000000-0000-0000-0000-000000000000'
        THROW 50503, N'Solicitud inválida.', 1;
    IF @MetodoPagoElegido IS NOT NULL AND @MetodoPagoElegido NOT IN (N'Efectivo', N'Yappy', N'Tarjeta', N'Transferencia')
        THROW 50513, N'Método de pago inválido.', 1;
    DECLARE @IdPedido INT;
    DECLARE @Bloqueo NVARCHAR(80) = N'BurgerBite pedido ' + CONVERT(NVARCHAR(36), @Solicitud);
    DECLARE @EstadoBloqueo INT;

    BEGIN TRY
        BEGIN TRANSACTION;
        EXEC @EstadoBloqueo = sys.sp_getapplock
            @Resource = @Bloqueo, @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 5000;
        IF @EstadoBloqueo < 0
            THROW 50501, N'La solicitud está en proceso.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.PedidoSeguimiento WHERE Solicitud = @Solicitud)
        BEGIN
            EXEC dbo.sp_Pedido_Registrar @Modalidad, @Detalles, @Observaciones = @Observaciones,
                @PedidoCreado = @IdPedido OUTPUT, @EmitirResultado = 0;
            UPDATE dbo.Pedido SET MetodoPagoElegido = @MetodoPagoElegido WHERE IdPedido = @IdPedido;
            INSERT INTO dbo.PedidoSeguimiento (Solicitud, IdPedido, Token)
                VALUES (@Solicitud, @IdPedido, CRYPT_GEN_RANDOM(32));
        END;

        COMMIT TRANSACTION;
        SELECT p.IdPedido, p.FechaPedido, p.Estado, p.Subtotal, p.Descuento, s.Token,
            p.Modalidad, COALESCE(p.Observaciones, N'') AS Observaciones, COALESCE(p.MetodoPagoElegido, N'')
        FROM dbo.PedidoSeguimiento AS s
        JOIN dbo.Pedido AS p ON p.IdPedido = s.IdPedido
        WHERE s.Solicitud = @Solicitud;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Seguimiento @Token BINARY(32)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.IdPedido, p.Estado
    FROM dbo.PedidoSeguimiento AS s
    JOIN dbo.Pedido AS p ON p.IdPedido = s.IdPedido
    WHERE s.Token = @Token;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Comprobante @Token binary(32)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Pedido int = (SELECT IdPedido FROM dbo.PedidoSeguimiento WHERE Token=@Token);
    SELECT p.IdPedido,p.FechaPedido,p.Modalidad,p.Estado,COALESCE(p.Observaciones,N''),p.Subtotal,p.Descuento,
        COALESCE(c.Nombre,N''), COALESCE(p.MetodoPagoElegido,N'') FROM dbo.Pedido p LEFT JOIN dbo.Cliente c ON c.IdCliente=p.IdCliente WHERE p.IdPedido=@Pedido;
    SELECT d.IdProducto,p.Nombre,c.Nombre,d.Cantidad,d.PrecioUnitario,d.Descuento FROM dbo.DetallePedido d
        JOIN dbo.Producto p ON p.IdProducto=d.IdProducto JOIN dbo.Categoria c ON c.IdCategoria=p.IdCategoria
        WHERE d.IdPedido=@Pedido ORDER BY d.IdProducto;
    SELECT IdPago,MetodoPago,Monto,Estado,FechaPago,FechaConfirmacion FROM dbo.Pago WHERE IdPedido=@Pedido ORDER BY IdPago;
END;
GO
GRANT EXECUTE ON dbo.sp_BurgerBite_Comprobante TO rol_burgerbite_cliente;
GO

GRANT EXECUTE ON dbo.sp_BurgerBite_Menu TO rol_burgerbite_cliente;
GRANT EXECUTE ON dbo.sp_BurgerBite_PedidoPublico TO rol_burgerbite_cliente;
GRANT EXECUTE ON dbo.sp_BurgerBite_Seguimiento TO rol_burgerbite_cliente;
GO
COMMIT TRANSACTION;
GO
