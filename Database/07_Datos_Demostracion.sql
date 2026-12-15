SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

-- Escenario ficticio y opcional. Ejecutar únicamente en una base desechable.
IF CONVERT(INT, SERVERPROPERTY('EngineEdition')) IN (5, 8) OR DB_NAME() NOT LIKE N'BurgerBite[_]Demo%' OR EXISTS (SELECT 1 FROM dbo.Producto)
    THROW 50701, N'Usa una base BurgerBite_Demo vacía.', 1;

SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Catalogo TABLE (Numero INT PRIMARY KEY, Categoria NVARCHAR(80), Producto NVARCHAR(100), Precio DECIMAL(10,2));
    INSERT @Catalogo VALUES
        (1, N'Hamburguesas', N'Hamburguesa clásica', 6.50),
        (2, N'Pepitos', N'Pepito de pollo', 7.25),
        (3, N'Perros calientes', N'Perro venezolano', 4.25),
        (4, N'Salchipapas', N'Salchipapas clásicas', 5.50),
        (5, N'Bebidas', N'Limonada', 2),
        (6, N'Combos', N'Combo BurdaBite', 9.50),
        (7, N'Complementos', N'Papas fritas', 2.50),
        (8, N'Postres', N'Quesillo', 3),
        (9, N'Salsas', N'Salsa de ajo', 1),
        (10, N'Especiales', N'Pepito mixto', 8.50);
    INSERT dbo.Categoria (Nombre, Descripcion) SELECT Categoria, N'Categoría ficticia' FROM @Catalogo;
    INSERT dbo.Producto (IdCategoria, Codigo, Nombre, Descripcion, Precio, Stock)
    SELECT c.IdCategoria, CONCAT(N'DEMO-', a.Numero), a.Producto, N'Producto ficticio', a.Precio,
        CASE WHEN a.Numero = 10 THEN 0 ELSE 30 END
    FROM @Catalogo AS a JOIN dbo.Categoria AS c ON c.Nombre = a.Categoria;
    INSERT dbo.Cliente (Nombre, Telefono, Correo, Activo) VALUES
        (N'Carlos Mendoza', N'6000-1001', N'carlos.mendoza@example.com', 1),
        (N'María González', N'6000-1002', N'maria.gonzalez@example.com', 1),
        (N'José Rodríguez', N'6000-1003', N'jose.rodriguez@example.com', 0),
        (N'Ana Torres', N'6000-1004', N'ana.torres@example.com', 1),
        (N'Cliente Demostración 04', N'+507 0000-0004', N'cliente04@example.com', 1),
        (N'Sofía Pérez', N'6000-1006', N'sofia.perez@example.com', 1),
        (N'Cliente Demostración 03', N'+507 0000-0003', N'cliente03@example.com', 1),
        (N'Valeria Rojas', N'6000-1008', N'valeria.rojas@example.com', 0),
        (N'Cliente Demostración 01', N'+507 0000-0001', N'cliente01@example.com', 1),
        (N'Cliente Demostración 02', N'+507 0000-0002', N'cliente02@example.com', 1);

    -- Cuarenta movimientos fechados con pedido, detalle, pago e historial.
    DECLARE @Numero INT = 1, @Fecha DATETIME2, @IdPedido INT, @IdProducto INT, @Precio DECIMAL(10,2);
    WHILE @Numero <= 40
    BEGIN
        SET @Fecha = DATEADD(DAY, -2 * @Numero, SYSUTCDATETIME());
        SELECT @IdProducto = IdProducto, @Precio = Precio FROM dbo.Producto
        WHERE Codigo = CONCAT(N'DEMO-', 1 + (@Numero - 1) % 9);
        INSERT dbo.Pedido (FechaPedido, Modalidad, Estado, Subtotal, Observaciones)
        VALUES (@Fecha, N'Local', N'Entregado', @Precio, N'Venta ficticia académica');
        SET @IdPedido = CONVERT(INT, SCOPE_IDENTITY());
        INSERT dbo.DetallePedido (IdPedido, IdProducto, Cantidad, PrecioUnitario)
        VALUES (@IdPedido, @IdProducto, 1, @Precio);
        DECLARE @Stock INT;
        SELECT @Stock = Stock FROM dbo.Producto WITH (UPDLOCK, HOLDLOCK) WHERE IdProducto = @IdProducto;
        UPDATE dbo.Producto SET Stock = @Stock - 1 WHERE IdProducto = @IdProducto;
        INSERT dbo.MovimientoInventario (IdProducto, IdPedido, TipoMovimiento, Cantidad, StockAnterior, StockNuevo, Motivo, FechaMovimiento)
        VALUES (@IdProducto, @IdPedido, N'Salida', 1, @Stock, @Stock - 1, N'Venta ficticia', @Fecha);
        INSERT dbo.Pago (IdPedido, FechaPago, MetodoPago, Monto, Estado)
        VALUES (@IdPedido, @Fecha, N'Efectivo', @Precio, N'Confirmado');
        INSERT dbo.HistorialPedido (IdPedido, EstadoNuevo, FechaCambio)
        VALUES (@IdPedido, N'Entregado', @Fecha);
        SET @Numero += 1;
    END;
    SELECT @IdProducto = IdProducto FROM dbo.Producto WHERE Codigo = N'DEMO-1';
    INSERT dbo.Promocion (IdProducto, Nombre, PorcentajeDescuento, FechaInicio, FechaFin)
    VALUES (@IdProducto, N'Promoción ficticia', 10, DATEADD(DAY, -1, SYSUTCDATETIME()), DATEADD(DAY, 7, SYSUTCDATETIME()));

    DECLARE @Demorado dbo.TipoDetallePedido;
    INSERT @Demorado VALUES (@IdProducto, 1, NULL);
    EXEC dbo.sp_Pedido_Registrar @Modalidad = N'Para llevar', @Detalles = @Demorado,
        @Observaciones = N'Pedido ficticio demorado', @PedidoCreado = @IdPedido OUTPUT, @EmitirResultado = 0;
    UPDATE dbo.Pedido SET FechaPedido = DATEADD(MINUTE, -45, SYSUTCDATETIME()) WHERE IdPedido = @IdPedido;
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
