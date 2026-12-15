:ON ERROR EXIT
/*
    BURDABITE - REPARACIÓN NO DESTRUCTIVA DE OBJETOS SQL
    Ejecutar conectado a BurgerBite_Demo.
    Vuelve a aplicar procedimientos, vistas, roles, permisos, contratos y triggers.
    NO crea ni elimina la base, NO vuelve a cargar el catálogo y NO elimina pedidos,
    clientes, pagos ni movimientos de inventario.
*/
USE [BurgerBite_Demo];
GO
SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

IF CONVERT(INT, SERVERPROPERTY('EngineEdition')) IN (5, 8)
    THROW 50001, N'Este script es exclusivo de SQL Server local.', 1;
IF DB_NAME() <> N'BurgerBite_Demo'
    THROW 50002, N'Conéctate a BurgerBite_Demo antes de reparar.', 1;
IF OBJECT_ID(N'dbo.Categoria', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Producto', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Cliente', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Pedido', N'U') IS NULL
   OR OBJECT_ID(N'dbo.DetallePedido', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Pago', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
   OR OBJECT_ID(N'dbo.MovimientoInventario', N'U') IS NULL
   OR OBJECT_ID(N'dbo.HistorialPedido', N'U') IS NULL
   OR OBJECT_ID(N'dbo.MetaVenta', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Promocion', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Auditoria', N'U') IS NULL
    THROW 50003, N'Faltan tablas base. No se ejecutó la reparación.', 1;
GO


/* ===== Procedimientos CRUD | fuente: Database/04_Procedimientos_CRUD.sql ===== */
-- Propuesta nueva para una base reconstruida. Contrastar con el catálogo remoto antes de migrar.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Registrar, consultar, editar y administrar la baja lógica de Categoria.
CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Registrar
    @Nombre NVARCHAR(80),
    @Descripcion NVARCHAR(250) = NULL,
    @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Categoria (Nombre, Descripcion, Activo) VALUES (@Nombre, @Descripcion, @Activo);
    SELECT CONVERT(INT, SCOPE_IDENTITY()) AS IdCategoria;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Listar @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Categoria WHERE @Activo IS NULL OR Activo = @Activo ORDER BY IdCategoria;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Modificar
    @IdCategoria INT,
    @Nombre NVARCHAR(80),
    @Descripcion NVARCHAR(250) = NULL,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Categoria SET Nombre = @Nombre, Descripcion = @Descripcion, Activo = COALESCE(@Activo, Activo)
    WHERE IdCategoria = @IdCategoria;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Estado @IdCategoria INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Categoria SET Activo = @Activo WHERE IdCategoria = @IdCategoria;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

-- Registrar, consultar, editar y administrar la baja lógica de Producto.
CREATE OR ALTER PROCEDURE dbo.sp_Producto_Registrar
    @IdCategoria INT,
    @Codigo NVARCHAR(20),
    @Nombre NVARCHAR(100),
    @Precio DECIMAL(10,2),
    @Descripcion NVARCHAR(500) = NULL,
    @StockMinimo INT = 5,
    @Imagen NVARCHAR(500) = NULL,
    @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Producto (IdCategoria, Codigo, Nombre, Precio, Descripcion, StockMinimo, Imagen, Activo) VALUES (@IdCategoria, @Codigo, @Nombre, @Precio, @Descripcion, @StockMinimo, @Imagen, @Activo);
    SELECT CONVERT(INT, SCOPE_IDENTITY()) AS IdProducto;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Producto_Listar @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Producto WHERE @Activo IS NULL OR Activo = @Activo ORDER BY IdProducto;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Producto_Modificar
    @IdProducto INT,
    @IdCategoria INT,
    @Codigo NVARCHAR(20),
    @Nombre NVARCHAR(100),
    @Precio DECIMAL(10,2),
    @Descripcion NVARCHAR(500) = NULL,
    @StockMinimo INT = 5,
    @Imagen NVARCHAR(500) = NULL,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Producto SET IdCategoria = @IdCategoria, Codigo = @Codigo, Nombre = @Nombre, Precio = @Precio, Descripcion = @Descripcion, StockMinimo = @StockMinimo, Imagen = @Imagen, Activo = COALESCE(@Activo, Activo)
    WHERE IdProducto = @IdProducto;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Producto_Estado @IdProducto INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Producto SET Activo = @Activo WHERE IdProducto = @IdProducto;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

-- Registrar, consultar, editar y administrar la baja lógica de Cliente.
CREATE OR ALTER PROCEDURE dbo.sp_Cliente_Registrar
    @Nombre NVARCHAR(100),
    @Telefono NVARCHAR(25) = NULL,
    @Correo NVARCHAR(150) = NULL,
    @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Cliente (Nombre, Telefono, Correo, Activo) VALUES (@Nombre, @Telefono, @Correo, @Activo);
    SELECT CONVERT(INT, SCOPE_IDENTITY()) AS IdCliente;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Cliente_Listar @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Cliente WHERE @Activo IS NULL OR Activo = @Activo ORDER BY IdCliente;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Cliente_Modificar
    @IdCliente INT,
    @Nombre NVARCHAR(100),
    @Telefono NVARCHAR(25) = NULL,
    @Correo NVARCHAR(150) = NULL,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Cliente SET Nombre = @Nombre, Telefono = @Telefono, Correo = @Correo, Activo = COALESCE(@Activo, Activo)
    WHERE IdCliente = @IdCliente;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Cliente_Estado @IdCliente INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Cliente SET Activo = @Activo WHERE IdCliente = @IdCliente;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

-- Registrar, consultar, editar y administrar la baja lógica de MetaVenta.
CREATE OR ALTER PROCEDURE dbo.sp_MetaVenta_Registrar
    @IdUsuario INT,
    @Nombre NVARCHAR(100),
    @TipoMeta NVARCHAR(20),
    @MontoObjetivo DECIMAL(12,2),
    @FechaInicio DATE,
    @FechaFin DATE,
    @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.MetaVenta (IdUsuario, Nombre, TipoMeta, MontoObjetivo, FechaInicio, FechaFin, Activo) VALUES (@IdUsuario, @Nombre, @TipoMeta, @MontoObjetivo, @FechaInicio, @FechaFin, @Activo);
    SELECT CONVERT(INT, SCOPE_IDENTITY()) AS IdMeta;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MetaVenta_Listar @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.MetaVenta WHERE @Activo IS NULL OR Activo = @Activo ORDER BY IdMeta;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MetaVenta_Modificar
    @IdMeta INT,
    @IdUsuario INT,
    @Nombre NVARCHAR(100),
    @TipoMeta NVARCHAR(20),
    @MontoObjetivo DECIMAL(12,2),
    @FechaInicio DATE,
    @FechaFin DATE,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.MetaVenta SET IdUsuario = @IdUsuario, Nombre = @Nombre, TipoMeta = @TipoMeta, MontoObjetivo = @MontoObjetivo, FechaInicio = @FechaInicio, FechaFin = @FechaFin, Activo = COALESCE(@Activo, Activo)
    WHERE IdMeta = @IdMeta;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MetaVenta_Estado @IdMeta INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.MetaVenta SET Activo = @Activo WHERE IdMeta = @IdMeta;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

-- Importar únicamente altas. La clave única protege también frente a importaciones concurrentes.
IF TYPE_ID(N'dbo.TipoImportacionProducto') IS NULL
    EXEC(N'CREATE TYPE dbo.TipoImportacionProducto AS TABLE (
        Codigo NVARCHAR(20) NOT NULL PRIMARY KEY, Nombre NVARCHAR(100) NOT NULL,
        IdCategoria INT NOT NULL, Precio DECIMAL(10,2) NOT NULL,
        Descripcion NVARCHAR(500) NULL, StockMinimo INT NOT NULL)');
GO
CREATE OR ALTER PROCEDURE dbo.sp_Producto_ImportarCSV @Productos dbo.TipoImportacionProducto READONLY
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM @Productos)
        THROW 50402, N'El archivo no contiene productos.', 1;

    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF EXISTS (SELECT 1 FROM @Productos AS p LEFT JOIN dbo.Categoria AS c WITH (UPDLOCK, HOLDLOCK)
                   ON c.IdCategoria = p.IdCategoria WHERE ISNULL(c.Activo, 0) = 0)
            THROW 50403, N'Una categoría del archivo no está activa.', 1;
        INSERT dbo.Producto (Codigo, Nombre, IdCategoria, Precio, Descripcion, StockMinimo)
        SELECT Codigo, Nombre, IdCategoria, Precio, Descripcion, StockMinimo FROM @Productos;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
GO


/* ===== Operaciones, inventario y pagos | fuente: Database/05_Procedimientos_Operaciones.sql ===== */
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
GO


/* ===== Vistas e informes | fuente: Database/06_Vistas_Informes.sql ===== */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Propuestas de informes. Ventas por fecha del pedido y cobros confirmados por fecha de pago.
CREATE OR ALTER VIEW dbo.vw_MenuDisponible AS
SELECT p.IdProducto, p.IdCategoria, p.Codigo, p.Nombre, p.Descripcion, p.Precio, p.Stock, c.Nombre AS Categoria
FROM dbo.Producto p JOIN dbo.Categoria c ON c.IdCategoria = p.IdCategoria
WHERE p.Activo = 1 AND c.Activo = 1 AND p.Stock > 0;
GO
CREATE OR ALTER VIEW dbo.vw_Ventas AS
SELECT IdPedido, Modalidad, CONVERT(DATE, DATEADD(HOUR, -5, FechaPedido)) AS FechaLocal, Subtotal, Descuento, Total
FROM dbo.Pedido WHERE Estado <> N'Cancelado';
GO
CREATE OR ALTER VIEW dbo.vw_EvolucionVentas AS
SELECT FechaLocal, COUNT(*) AS Pedidos, SUM(Subtotal) AS Bruto, SUM(Descuento) AS Descuento, SUM(Total) AS Neto
FROM dbo.vw_Ventas GROUP BY FechaLocal;
GO
CREATE OR ALTER VIEW dbo.vw_CumplimientoMetas AS
SELECT m.*, COALESCE(x.Cobrado, 0) AS Alcanzado
FROM dbo.MetaVenta AS m
OUTER APPLY (
    SELECT SUM(p.Monto) AS Cobrado
    FROM dbo.Pago AS p JOIN dbo.Pedido AS o ON o.IdPedido = p.IdPedido
    WHERE p.Estado = N'Confirmado' AND o.Estado <> N'Cancelado'
      AND CONVERT(DATE, DATEADD(HOUR, -5, COALESCE(p.FechaConfirmacion, p.FechaPago))) BETWEEN m.FechaInicio AND m.FechaFin
) AS x;
GO

-- Alertas de existencias y pedidos abiertos.
CREATE OR ALTER VIEW dbo.vw_AlertasInventario AS
SELECT IdProducto, Codigo, Nombre, Stock, StockMinimo,
    CASE WHEN Stock = 0 THEN N'Agotado' ELSE N'Stock bajo' END AS Prioridad
FROM dbo.Producto WHERE Activo = 1 AND Stock <= StockMinimo;
GO
CREATE OR ALTER VIEW dbo.vw_AlertasPedidos AS
SELECT IdPedido, FechaPedido, Estado, DATEDIFF(MINUTE, FechaPedido, SYSUTCDATETIME()) AS Minutos
FROM dbo.Pedido WHERE Estado NOT IN (N'Entregado', N'Cancelado')
    AND FechaPedido <= DATEADD(MINUTE, -30, SYSUTCDATETIME());
GO

-- Consultas de períodos inclusivos en hora de Panamá.
CREATE OR ALTER PROCEDURE dbo.sp_EvolucionVentas @FechaInicio DATE, @FechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;
    IF @FechaInicio IS NULL OR @FechaFin IS NULL OR @FechaInicio > @FechaFin
        THROW 50601, N'El periodo de consulta no es válido.', 1;
    SELECT * FROM dbo.vw_EvolucionVentas WHERE FechaLocal BETWEEN @FechaInicio AND @FechaFin ORDER BY FechaLocal;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_InformeVentas @FechaInicio DATE, @FechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;
    IF @FechaInicio IS NULL OR @FechaFin IS NULL OR @FechaInicio > @FechaFin
        THROW 50601, N'El periodo de consulta no es válido.', 1;
    SELECT * FROM dbo.vw_Ventas WHERE FechaLocal BETWEEN @FechaInicio AND @FechaFin ORDER BY FechaLocal, IdPedido;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_EstadisticasProductos @FechaInicio DATE, @FechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;
    IF @FechaInicio IS NULL OR @FechaFin IS NULL OR @FechaInicio > @FechaFin
        THROW 50601, N'El periodo de consulta no es válido.', 1;
    SELECT p.Nombre AS Producto, COUNT(DISTINCT v.IdPedido) AS Pedidos,
        SUM(CONVERT(BIGINT, d.Cantidad)) AS Unidades, SUM(d.Subtotal) AS Bruto
    FROM dbo.vw_Ventas AS v JOIN dbo.DetallePedido AS d ON d.IdPedido = v.IdPedido
    JOIN dbo.Producto AS p ON p.IdProducto = d.IdProducto
    JOIN dbo.Categoria AS c ON c.IdCategoria = p.IdCategoria
    WHERE v.FechaLocal BETWEEN @FechaInicio AND @FechaFin
    GROUP BY p.IdProducto, p.Nombre ORDER BY Bruto DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_EstadisticasCategorias @FechaInicio DATE, @FechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;
    IF @FechaInicio IS NULL OR @FechaFin IS NULL OR @FechaInicio > @FechaFin
        THROW 50601, N'El periodo de consulta no es válido.', 1;
    SELECT c.Nombre AS Categoria, COUNT(DISTINCT v.IdPedido) AS Pedidos,
        SUM(CONVERT(BIGINT, d.Cantidad)) AS Unidades, SUM(d.Subtotal) AS Bruto
    FROM dbo.vw_Ventas AS v JOIN dbo.DetallePedido AS d ON d.IdPedido = v.IdPedido
    JOIN dbo.Producto AS p ON p.IdProducto = d.IdProducto
    JOIN dbo.Categoria AS c ON c.IdCategoria = p.IdCategoria
    WHERE v.FechaLocal BETWEEN @FechaInicio AND @FechaFin
    GROUP BY c.IdCategoria, c.Nombre ORDER BY Bruto DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_EstadisticasModalidad @FechaInicio DATE, @FechaFin DATE
AS
BEGIN
    SET NOCOUNT ON;
    IF @FechaInicio IS NULL OR @FechaFin IS NULL OR @FechaInicio > @FechaFin
        THROW 50601, N'El periodo de consulta no es válido.', 1;
    SELECT Modalidad, COUNT(*) AS Pedidos, SUM(Total) AS Neto
    FROM dbo.vw_Ventas WHERE FechaLocal BETWEEN @FechaInicio AND @FechaFin GROUP BY Modalidad ORDER BY Neto DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Alertas_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.vw_AlertasInventario ORDER BY Stock, Nombre;
    SELECT * FROM dbo.vw_AlertasPedidos ORDER BY FechaPedido;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ComprobantePedido @IdPedido INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT N'Comprobante no fiscal' AS Documento, IdPedido, FechaPedido, Modalidad, Subtotal, Descuento, Total
    FROM dbo.Pedido WHERE IdPedido = @IdPedido;
    SELECT p.Nombre, d.Cantidad, d.PrecioUnitario, d.Subtotal
    FROM dbo.DetallePedido AS d JOIN dbo.Producto AS p ON p.IdProducto = d.IdProducto
    WHERE d.IdPedido = @IdPedido ORDER BY d.IdDetalle;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Dashboard
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Hoy DATE = CONVERT(DATE, DATEADD(HOUR, -5, SYSUTCDATETIME()));
    SELECT COALESCE(SUM(CASE WHEN FechaLocal = @Hoy THEN Total END), 0) AS Hoy,
        COALESCE(SUM(CASE WHEN FechaLocal >= DATEADD(DAY, -6, @Hoy) THEN Total END), 0) AS UltimosSieteDias,
        COALESCE(SUM(CASE WHEN FechaLocal >= DATEFROMPARTS(YEAR(@Hoy), MONTH(@Hoy), 1) THEN Total END), 0) AS Mes,
        (SELECT COUNT(*) FROM dbo.vw_AlertasInventario) AS AlertasInventario,
        (SELECT COUNT(*) FROM dbo.vw_AlertasPedidos) AS PedidosDemorados
    FROM dbo.vw_Ventas WHERE FechaLocal <= @Hoy;
END;
GO
GO


/* ===== Roles y permisos | fuente: Database/08_Seguridad.sql ===== */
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
GO


/* ===== Contrato público y seguimiento | fuente: Database/10_Contrato_Publico.sql ===== */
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
GO


/* ===== Promociones y autenticación | fuente: Database/12_Propuesta_Promociones_Usuario.sql ===== */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
-- Revisar con los contratos reales antes de aplicar. Sin datos iniciales ni credenciales.
IF DB_NAME() <> N'BurgerBite_Dev' AND DB_NAME() NOT LIKE N'BurgerBite[_]Demo%'
    THROW 50001, N'Base de datos incorrecta.', 1;
IF OBJECT_ID(N'dbo.Promocion', N'U') IS NULL
    OR OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
    OR DATABASE_PRINCIPAL_ID(N'rol_burgerbite_admin') IS NULL
    THROW 50002, N'Faltan objetos o roles requeridos.', 1;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Promocion_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdPromocion, IdProducto, Nombre, Descripcion, PorcentajeDescuento,
        FechaInicio, FechaFin, Activo
    FROM dbo.Promocion
    ORDER BY FechaInicio DESC, IdPromocion DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Promocion_Guardar
    @IdProducto INT,
    @Nombre NVARCHAR(100),
    @PorcentajeDescuento DECIMAL(5,2),
    @FechaInicio DATETIME2,
    @FechaFin DATETIME2,
    @Descripcion NVARCHAR(250) = NULL,
    @IdPromocion INT = NULL,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NULLIF(LTRIM(RTRIM(@Nombre)), N'') IS NULL
        OR @PorcentajeDescuento IS NULL OR @PorcentajeDescuento NOT BETWEEN 0.01 AND 100
        OR @FechaInicio IS NULL OR @FechaFin IS NULL OR @FechaFin <= @FechaInicio
        THROW 50511, N'Revisa el nombre, porcentaje y fechas.', 1;

    IF @IdPromocion IS NULL
    BEGIN
        INSERT INTO dbo.Promocion (IdProducto, Nombre, Descripcion, PorcentajeDescuento, FechaInicio, FechaFin, Activo)
        VALUES (@IdProducto, @Nombre, @Descripcion, @PorcentajeDescuento, @FechaInicio, @FechaFin, COALESCE(@Activo, 1));
        SELECT CONVERT(INT, SCOPE_IDENTITY()) AS IdPromocion;
        RETURN;
    END;

    UPDATE dbo.Promocion
    SET IdProducto = @IdProducto, Nombre = @Nombre, Descripcion = COALESCE(@Descripcion, Descripcion),
        PorcentajeDescuento = @PorcentajeDescuento, FechaInicio = @FechaInicio, FechaFin = @FechaFin,
        Activo = COALESCE(@Activo, Activo)
    WHERE IdPromocion = @IdPromocion;
    IF @@ROWCOUNT <> 1 THROW 50512, N'La promoción no existe.', 1;
    SELECT @IdPromocion AS IdPromocion;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Promocion_Estado
    @IdPromocion INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Promocion SET Activo = @Activo WHERE IdPromocion = @IdPromocion;
    IF @@ROWCOUNT <> 1 THROW 50512, N'La promoción no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Usuario_Inicial
    @NombreCompleto NVARCHAR(100),
    @UsuarioHash VARBINARY(32),
    @ContrasenaHash VARBINARY(32),
    @Sal VARBINARY(32)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@NombreCompleto)), N'') IS NULL
        OR ISNULL(DATALENGTH(@UsuarioHash), 0) <> 32
        OR ISNULL(DATALENGTH(@ContrasenaHash), 0) <> 32
        OR ISNULL(DATALENGTH(@Sal), 0) <> 32
        THROW 50513, N'Datos de cuenta inicial inválidos.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WITH (TABLOCKX, HOLDLOCK))
            THROW 50522, N'Ya existen usuarios. Usa el proceso administrativo de cuentas.', 1;

        INSERT INTO dbo.Usuario (NombreCompleto, UsuarioHash, ContrasenaHash, Sal)
        VALUES (@NombreCompleto, @UsuarioHash, @ContrasenaHash, @Sal);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Usuario_Verificador @UsuarioHash BINARY(32)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, ContrasenaHash, Sal
    FROM dbo.Usuario
    WHERE UsuarioHash = @UsuarioHash AND Activo = 1;
END;
GO

GRANT EXECUTE ON dbo.sp_BurgerBite_Promocion_Listar TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurgerBite_Promocion_Guardar TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurgerBite_Promocion_Estado TO rol_burgerbite_admin;
-- El aprovisionamiento y la lectura del verificador permanecen reservados a una identidad
-- interna autorizada por el responsable de Azure. No concederlos al rol cliente.
COMMIT TRANSACTION;
GO
GO


/* ===== Administración y auditoría | fuente: Database/13_Propuesta_Administracion.sql ===== */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
-- Propuesta incremental. Instalar después de 04–06, 08 y 12 en una copia validada.
IF DB_NAME() <> N'BurgerBite_Dev' AND DB_NAME() NOT LIKE N'BurgerBite[_]Demo%'
    THROW 50001, N'Base de datos incorrecta.', 1;
IF DATABASE_PRINCIPAL_ID(N'rol_burgerbite_admin') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Usuario_Verificador', N'P') IS NULL
   OR COL_LENGTH(N'dbo.DetallePedido', N'Descuento') IS NULL
   OR COL_LENGTH(N'dbo.Pago', N'FechaConfirmacion') IS NULL
   OR COL_LENGTH(N'dbo.Pedido', N'MetodoPagoElegido') IS NULL
    THROW 50002, N'Faltan dependencias de los scripts 05, 08 o 12.', 1;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;
GO

IF COL_LENGTH(N'dbo.Pedido', N'Archivado') IS NULL
    ALTER TABLE dbo.Pedido ADD Archivado bit NOT NULL CONSTRAINT DF_Pedido_Archivado DEFAULT 0;
GO
CREATE OR ALTER PROCEDURE dbo.sp_Pedido_Archivar @IdPedido int, @Archivado bit, @IdUsuario int
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario=@IdUsuario AND Activo=1)
        THROW 51001, N'Acceso administrativo requerido.', 1;
    UPDATE dbo.Pedido SET Archivado=@Archivado WHERE IdPedido=@IdPedido
        AND Estado IN (N'Entregado', N'Cancelado') AND Archivado<>@Archivado;
    IF @@ROWCOUNT<>1 THROW 51002, N'El pedido cambió o todavía requiere atención.', 1;
    INSERT dbo.Auditoria (IdUsuario, Accion, TablaAfectada, IdRegistro)
    VALUES (@IdUsuario, CASE WHEN @Archivado=1 THEN N'Archivar' ELSE N'Restaurar' END, N'Pedido', @IdPedido);
    COMMIT;
END;
GO
GRANT EXECUTE ON dbo.sp_Pedido_Archivar TO rol_burgerbite_admin;
GO
-- Leer datos administrativos sin exponer credenciales ni códigos de seguimiento.
CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Administracion
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdCategoria, Nombre, COALESCE(Descripcion, N''), Activo FROM dbo.Categoria;
    SELECT IdProducto, IdCategoria, Codigo, Nombre, COALESCE(Descripcion, N''), Precio, Stock, StockMinimo, Activo,
        COALESCE(Imagen, N'') FROM dbo.Producto;
    SELECT IdCliente, Nombre, COALESCE(Telefono, N''), COALESCE(Correo, N''), Activo FROM dbo.Cliente;
    SELECT IdPromocion, IdProducto, Nombre, PorcentajeDescuento, FechaInicio, FechaFin, Activo FROM dbo.Promocion;
    SELECT IdMeta, Nombre, TipoMeta, MontoObjetivo, FechaInicio, FechaFin, Activo FROM dbo.MetaVenta;
    SELECT IdProducto, TipoMovimiento, Cantidad, StockAnterior, StockNuevo, Motivo, FechaMovimiento FROM dbo.MovimientoInventario;
    SELECT IdPedido, FechaPedido, Modalidad, Estado, COALESCE(Observaciones, N''), Subtotal, Descuento, Archivado,
        COALESCE((SELECT Nombre FROM dbo.Cliente c WHERE c.IdCliente=p.IdCliente), N''), COALESCE(p.MetodoPagoElegido,N'') FROM dbo.Pedido p;
    SELECT d.IdPedido, d.IdProducto, p.Nombre, c.Nombre, d.Cantidad, d.PrecioUnitario, d.Descuento
    FROM dbo.DetallePedido AS d
    JOIN dbo.Producto AS p ON p.IdProducto = d.IdProducto
    JOIN dbo.Categoria AS c ON c.IdCategoria = p.IdCategoria ORDER BY d.IdDetalle;
    SELECT IdPedido, EstadoNuevo, FechaCambio, COALESCE(Observaciones, N'') FROM dbo.HistorialPedido ORDER BY IdHistorial;
    SELECT IdPedido, IdPago, MetodoPago, Monto, COALESCE(Referencia, N''), Estado, FechaPago, FechaConfirmacion FROM dbo.Pago ORDER BY IdPago;
    SELECT FechaAccion, CONCAT(Accion, N' · ', TablaAfectada, N' #', IdRegistro) FROM dbo.Auditoria;
END;
GO

-- Confirmar que la cuenta autenticada continúa activa.
CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Usuario_Activo @IdUsuario INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario FROM dbo.Usuario WHERE IdUsuario = @IdUsuario AND Activo = 1;
END;
GO

-- Auditar cambios de catálogos sin conservar el contenido de los campos.
CREATE OR ALTER TRIGGER dbo.tr_BurgerBite_Categoria_Auditoria ON dbo.Categoria
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Auditoria (Accion, TablaAfectada, IdRegistro)
    SELECT CASE WHEN d.IdCategoria IS NULL THEN N'Alta' ELSE N'Edición' END, N'Categoria', i.IdCategoria
    FROM inserted AS i LEFT JOIN deleted AS d ON d.IdCategoria = i.IdCategoria;
END;
GO
CREATE OR ALTER TRIGGER dbo.tr_BurgerBite_Producto_Auditoria ON dbo.Producto
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Auditoria (Accion, TablaAfectada, IdRegistro)
    SELECT CASE WHEN d.IdProducto IS NULL THEN N'Alta' ELSE N'Edición' END, N'Producto', i.IdProducto
    FROM inserted AS i LEFT JOIN deleted AS d ON d.IdProducto = i.IdProducto
    WHERE d.IdProducto IS NULL OR i.Stock = d.Stock;
END;
GO
CREATE OR ALTER TRIGGER dbo.tr_BurgerBite_Cliente_Auditoria ON dbo.Cliente
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Auditoria (Accion, TablaAfectada, IdRegistro)
    SELECT CASE WHEN d.IdCliente IS NULL THEN N'Alta' ELSE N'Edición' END, N'Cliente', i.IdCliente
    FROM inserted AS i LEFT JOIN deleted AS d ON d.IdCliente = i.IdCliente;
END;
GO
CREATE OR ALTER TRIGGER dbo.tr_BurgerBite_Promocion_Auditoria ON dbo.Promocion
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Auditoria (Accion, TablaAfectada, IdRegistro)
    SELECT CASE WHEN d.IdPromocion IS NULL THEN N'Alta' ELSE N'Edición' END, N'Promocion', i.IdPromocion
    FROM inserted AS i LEFT JOIN deleted AS d ON d.IdPromocion = i.IdPromocion;
END;
GO
CREATE OR ALTER TRIGGER dbo.tr_BurgerBite_MetaVenta_Auditoria ON dbo.MetaVenta
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Auditoria (Accion, TablaAfectada, IdRegistro)
    SELECT CASE WHEN d.IdMeta IS NULL THEN N'Alta' ELSE N'Edición' END, N'MetaVenta', i.IdMeta
    FROM inserted AS i LEFT JOIN deleted AS d ON d.IdMeta = i.IdMeta;
END;
GO
CREATE OR ALTER TRIGGER dbo.tr_BurgerBite_MovimientoInventario_Auditoria ON dbo.MovimientoInventario
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Auditoria (Accion, TablaAfectada, IdRegistro)
    SELECT CASE WHEN d.IdMovimiento IS NULL THEN N'Alta' ELSE N'Edición' END, N'MovimientoInventario', i.IdMovimiento
    FROM inserted AS i LEFT JOIN deleted AS d ON d.IdMovimiento = i.IdMovimiento;
END;
GO

-- Asignar este rol únicamente a una identidad interna de confianza.
GRANT EXECUTE ON dbo.sp_BurgerBite_Administracion TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurgerBite_Usuario_Verificador TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurgerBite_Usuario_Activo TO rol_burgerbite_admin;
-- El procedimiento de alta inicial permanece reservado a una identidad de aprovisionamiento.
COMMIT TRANSACTION;
GO
GO


/* Verificación final */
IF COL_LENGTH(N'dbo.DetallePedido', N'Descuento') IS NULL
   OR COL_LENGTH(N'dbo.Pago', N'FechaConfirmacion') IS NULL
   OR TYPE_ID(N'dbo.TipoDetallePedido') IS NULL
   OR TYPE_ID(N'dbo.TipoImportacionProducto') IS NULL
   OR OBJECT_ID(N'dbo.PedidoSeguimiento', N'U') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Menu', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_PedidoPublico', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Seguimiento', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Administracion', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Usuario_Verificador', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Usuario_Activo', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_Producto_ImportarCSV', N'P') IS NULL
   OR NOT EXISTS (SELECT 1 FROM sys.check_constraints
                  WHERE parent_object_id = OBJECT_ID(N'dbo.DetallePedido')
                    AND name = N'CK_DetallePedido_Descuento')
    THROW 50004, N'La verificación de objetos SQL no se completó.', 1;

SELECT
    DB_NAME() AS BaseDatos,
    (SELECT COUNT(*) FROM dbo.Producto) AS Productos,
    (SELECT COUNT(*) FROM dbo.Cliente) AS Clientes,
    (SELECT COUNT(*) FROM dbo.Pedido) AS Pedidos,
    N'Objetos reparados; no se cargaron ni eliminaron datos.' AS Resultado;

SELECT
    COUNT(*) AS ProcedimientosTotales,
    SUM(CASE WHEN uses_quoted_identifier = 1 AND uses_ansi_nulls = 1 THEN 1 ELSE 0 END) AS ProcedimientosConOpcionesCorrectas
FROM sys.sql_modules AS m
JOIN sys.objects AS o ON o.object_id = m.object_id
WHERE o.type = N'P' AND o.is_ms_shipped = 0;
GO

GO
:ON ERROR EXIT
SET XACT_ABORT ON;
IF DB_NAME() NOT IN (N'BurgerBite_Dev', N'BurgerBite_Demo')
    THROW 50001, N'Base de datos incorrecta.', 1;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.Insumo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Insumo (
        IdInsumo int IDENTITY PRIMARY KEY, Nombre nvarchar(100) NOT NULL UNIQUE,
        Unidad nvarchar(20) NOT NULL, Existencia decimal(12,3) NOT NULL DEFAULT 0 CHECK (Existencia >= 0),
        Minimo decimal(12,3) NOT NULL CHECK (Minimo >= 0), Activo bit NOT NULL DEFAULT 1
    );
    CREATE TABLE dbo.RecetaInsumo (
        IdProducto int NOT NULL REFERENCES dbo.Producto(IdProducto),
        IdInsumo int NOT NULL REFERENCES dbo.Insumo(IdInsumo),
        Cantidad decimal(12,3) NOT NULL CHECK (Cantidad > 0),
        EstimacionAcademica bit NOT NULL DEFAULT 1,
        PRIMARY KEY (IdProducto, IdInsumo)
    );
    CREATE TABLE dbo.MovimientoInsumo (
        IdMovimiento bigint IDENTITY PRIMARY KEY,
        IdInsumo int NOT NULL REFERENCES dbo.Insumo(IdInsumo),
        IdUsuario int NULL REFERENCES dbo.Usuario(IdUsuario),
        Tipo nvarchar(10) NOT NULL CHECK (Tipo IN (N'Entrada', N'Ajuste')),
        Anterior decimal(12,3) NOT NULL CHECK (Anterior >= 0),
        Nuevo decimal(12,3) NOT NULL CHECK (Nuevo >= 0),
        Motivo nvarchar(300) NOT NULL, Fecha datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_Insumos @IdUsuario int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario=@IdUsuario AND Activo=1)
        THROW 51001, N'Acceso administrativo requerido.', 1;
    SELECT IdInsumo, Nombre, Unidad, Existencia, Minimo, Activo FROM dbo.Insumo ORDER BY Nombre;
    SELECT r.IdProducto, r.IdInsumo, p.Nombre, i.Nombre, r.Cantidad, i.Unidad, r.EstimacionAcademica
    FROM dbo.RecetaInsumo r JOIN dbo.Producto p ON p.IdProducto=r.IdProducto
    JOIN dbo.Insumo i ON i.IdInsumo=r.IdInsumo ORDER BY p.Nombre, i.Nombre;
    SELECT m.IdInsumo, i.Nombre, m.Tipo, m.Anterior, m.Nuevo, m.Motivo, m.Fecha
    FROM dbo.MovimientoInsumo m JOIN dbo.Insumo i ON i.IdInsumo=m.IdInsumo ORDER BY m.IdMovimiento DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_InsumoGuardar
    @IdUsuario int, @IdInsumo int, @Nombre nvarchar(100), @Unidad nvarchar(20), @Minimo decimal(12,3), @Activo bit
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario=@IdUsuario AND Activo=1)
        THROW 51001, N'Acceso administrativo requerido.', 1;
    IF @IdInsumo=0
        INSERT dbo.Insumo (Nombre,Unidad,Minimo,Activo) VALUES (@Nombre,@Unidad,@Minimo,@Activo);
    ELSE
    BEGIN
        UPDATE dbo.Insumo SET Nombre=@Nombre, Unidad=@Unidad, Minimo=@Minimo, Activo=@Activo
        WHERE IdInsumo=@IdInsumo AND (Unidad=@Unidad OR
            (Existencia=0 AND NOT EXISTS (SELECT 1 FROM dbo.MovimientoInsumo WHERE IdInsumo=@IdInsumo)
                AND NOT EXISTS (SELECT 1 FROM dbo.RecetaInsumo WHERE IdInsumo=@IdInsumo)));
        IF @@ROWCOUNT=0 THROW 50519, N'No se puede cambiar la unidad de un insumo con historial o recetas.', 1;
    END;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_InsumoMover
    @IdUsuario int, @IdInsumo int, @Tipo nvarchar(10), @Cantidad decimal(12,3), @Motivo nvarchar(300)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario=@IdUsuario AND Activo=1)
        THROW 51001, N'Acceso administrativo requerido.', 1;
    IF @Cantidad<0 OR @Tipo NOT IN (N'Entrada',N'Ajuste') OR (@Tipo=N'Entrada' AND @Cantidad=0)
        OR NULLIF(TRIM(@Motivo),N'') IS NULL THROW 50519, N'Movimiento inválido.', 1;
    BEGIN TRANSACTION;
    DECLARE @Cambio table (Anterior decimal(12,3), Nuevo decimal(12,3));
    UPDATE dbo.Insumo SET Existencia=CASE WHEN @Tipo=N'Entrada' THEN Existencia+@Cantidad ELSE @Cantidad END
    OUTPUT deleted.Existencia, inserted.Existencia INTO @Cambio
    WHERE IdInsumo=@IdInsumo AND Activo=1;
    IF @@ROWCOUNT=0 THROW 50401, N'Insumo no disponible.', 1;
    INSERT dbo.MovimientoInsumo (IdInsumo,IdUsuario,Tipo,Anterior,Nuevo,Motivo)
    SELECT @IdInsumo,@IdUsuario,@Tipo,Anterior,Nuevo,@Motivo FROM @Cambio;
    COMMIT TRANSACTION;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_RecetaGuardar
    @IdUsuario int, @IdProducto int, @IdInsumo int, @Cantidad decimal(12,3)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario=@IdUsuario AND Activo=1)
        THROW 51001, N'Acceso administrativo requerido.', 1;
    BEGIN TRANSACTION;
    IF @Cantidad=0
        DELETE dbo.RecetaInsumo WHERE IdProducto=@IdProducto AND IdInsumo=@IdInsumo;
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.Insumo WHERE IdInsumo=@IdInsumo AND Activo=1)
            THROW 50401, N'Insumo no disponible.', 1;
        UPDATE dbo.RecetaInsumo WITH (UPDLOCK, SERIALIZABLE) SET Cantidad=@Cantidad, EstimacionAcademica=1
        WHERE IdProducto=@IdProducto AND IdInsumo=@IdInsumo;
        IF @@ROWCOUNT=0 INSERT dbo.RecetaInsumo VALUES (@IdProducto,@IdInsumo,@Cantidad,1);
    END;
    COMMIT TRANSACTION;
END;
GO
GRANT EXECUTE ON dbo.sp_BurdaBite_Insumos TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurdaBite_InsumoGuardar TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurdaBite_InsumoMover TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurdaBite_RecetaGuardar TO rol_burgerbite_admin;
COMMIT TRANSACTION;
GO

:ON ERROR EXIT
IF ISNULL(CONVERT(int, SERVERPROPERTY('IsLocalDB')),0)<>1 OR DB_NAME()<>N'BurgerBite_Demo'
    THROW 50701, N'Usa BurgerBite_Demo en una instancia LocalDB.', 1;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_CuentaLocal
    @UsuarioHash varbinary(32), @ContrasenaHash varbinary(32), @Sal varbinary(32)
AS
BEGIN
    SET NOCOUNT ON;
    IF ISNULL(CONVERT(int, SERVERPROPERTY('IsLocalDB')),0)<>1 OR DB_NAME()<>N'BurgerBite_Demo'
       OR ISNULL(IS_ROLEMEMBER(N'db_owner'),0)<>1
        THROW 51001, N'Solo el propietario de LocalDB puede crear una cuenta académica.', 1;
    IF ISNULL(DATALENGTH(@UsuarioHash),0)<>32 OR ISNULL(DATALENGTH(@ContrasenaHash),0)<>32
       OR ISNULL(DATALENGTH(@Sal),0)<>32
        THROW 50513, N'Verificador inválido.', 1;
    INSERT dbo.Usuario (NombreCompleto,UsuarioHash,ContrasenaHash,Sal)
    VALUES (N'Administración académica',@UsuarioHash,@ContrasenaHash,@Sal);
END;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF NOT EXISTS (SELECT 1 FROM dbo.Insumo WITH (UPDLOCK,HOLDLOCK))
BEGIN
    INSERT dbo.Insumo (Nombre,Unidad,Minimo) VALUES
      (N'Pan de hamburguesa',N'unidad',12),(N'Pan de perro caliente',N'unidad',10),
      (N'Pan de pepito',N'unidad',10),(N'Carne',N'kg',2),(N'Pollo',N'kg',2),
      (N'Salchichas',N'unidad',12),(N'Papas',N'kg',3),(N'Queso',N'kg',1),
      (N'Bacon',N'kg',1),(N'Huevos',N'unidad',8),(N'Vegetales',N'kg',2),
      (N'Salsas',N'L',1),(N'Aceite',N'L',2),(N'Refrescos',N'unidad',12),
      (N'Agua',N'unidad',12),(N'Empaques',N'unidad',20);
    UPDATE dbo.Insumo SET Existencia=CASE Nombre WHEN N'Papas' THEN 2 WHEN N'Bacon' THEN 0
        ELSE Minimo*3 END;
    INSERT dbo.MovimientoInsumo (IdInsumo,Tipo,Anterior,Nuevo,Motivo)
    SELECT IdInsumo,N'Entrada',0,Existencia,N'Existencia inicial de simulación académica'
    FROM dbo.Insumo WHERE Existencia>0;
    -- Cantidades para mostrar el módulo. Son estimaciones académicas.
    INSERT dbo.RecetaInsumo (IdProducto,IdInsumo,Cantidad)
    SELECT p.IdProducto, i.IdInsumo, r.Cantidad
    FROM (VALUES (N'BURDA-001',N'Pan de hamburguesa',1.000),(N'BURDA-001',N'Carne',0.150),
                 (N'BURDA-001',N'Queso',0.025),(N'BURDA-001',N'Empaques',1.000),
                 (N'BURDA-012',N'Pan de perro caliente',1.000),(N'BURDA-012',N'Salchichas',1.000),
                 (N'BURDA-012',N'Empaques',1.000)) r(Codigo,Insumo,Cantidad)
    JOIN dbo.Producto p ON p.Codigo=r.Codigo JOIN dbo.Insumo i ON i.Nombre=r.Insumo;
END;
COMMIT;
GO
