SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

-- Escenario ficticio y opcional. Ejecutar únicamente en una base desechable.
IF ISNULL(CONVERT(int, SERVERPROPERTY('IsLocalDB')), 0) <> 1 OR DB_NAME() <> N'BurgerBite_Demo' OR EXISTS (SELECT 1 FROM dbo.Producto)
    THROW 50701, N'Usa una base BurgerBite_Demo vacía.', 1;

SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    INSERT dbo.Usuario (NombreCompleto, UsuarioHash, ContrasenaHash, Sal, Activo)
    VALUES (N'Identidad de semilla académica', CRYPT_GEN_RANDOM(32), CRYPT_GEN_RANDOM(32), CRYPT_GEN_RANDOM(32), 0);
    DECLARE @AutorSemilla int = SCOPE_IDENTITY();
    DECLARE @HoyPanama date = CONVERT(date, DATEADD(hour,-5,SYSUTCDATETIME()));
    INSERT dbo.MetaVenta (IdUsuario, Nombre, TipoMeta, MontoObjetivo, FechaInicio, FechaFin)
    VALUES (@AutorSemilla, N'Ventas de la semana', N'Semanal', 300, DATEADD(day,-6,@HoyPanama), @HoyPanama);
    DECLARE @Catalogo TABLE (Numero INT PRIMARY KEY, Codigo NVARCHAR(20), Categoria NVARCHAR(80), Producto NVARCHAR(100), Descripcion NVARCHAR(500), Precio DECIMAL(10,2), Imagen NVARCHAR(500));
    INSERT @Catalogo VALUES
        (1, N'BURDA-001', N'Hamburguesas', N'BurdaBurger', N'Nuestra versión más cargada: tres proteínas a tu elección, bacon crujiente, huevo, queso amarillo, vegetales, papitas ralladas y salsa especial para hamburguesas, en brioche.', 10, N'burdaburger.png'),
        (2, N'BURDA-002', N'Hamburguesas', N'Sencilla', N'Carne o pollo, queso amarillo fundido, huevo, lechuga, tomate, papitas crujientes y nuestra salsa especial para hamburguesas, en pan brioche.', 6, N''),
        (3, N'BURDA-003', N'Hamburguesas', N'Doble', N'Dos proteínas a tu elección, bacon crujiente, queso amarillo fundido, huevo, vegetales, papitas ralladas y salsa especial para hamburguesas, en pan brioche.', 8, N''),
        (4, N'BURDA-004', N'WrapBurgers', N'WrapBurger', N'Carne o pollo, queso amarillo, huevo, vegetales, papitas ralladas y salsa especial, en tortilla.', 6.50, N'wrapburger.png'),
        (5, N'BURDA-005', N'WrapBurgers', N'Doble WrapBurger', N'Dos proteínas, bacon crujiente, queso amarillo, huevo, vegetales, papitas ralladas y salsa especial, en tortilla.', 8.50, N''),
        (6, N'BURDA-006', N'WrapBurgers', N'Burda WrapBurger', N'Tres proteínas, bacon crujiente, queso amarillo, huevo, vegetales, papitas ralladas y salsa especial, en tortilla.', 10.50, N''),
        (7, N'BURDA-007', N'Hamburguesas', N'Burger Cheese', N'Carne o pollo, bacon crujiente y queso de mano fundido, con queso amarillo, huevo, lechuga, tomate, papitas ralladas y salsa especial, en brioche.', 8, N'quesuda.png'),
        (8, N'BURDA-008', N'Hamburguesas', N'Burger Baconator', N'Carne o pollo con doble bacon crujiente, queso amarillo, huevo, lechuga, tomate, papitas ralladas y salsa especial para hamburguesas, en brioche.', 7, N''),
        (9, N'BURDA-009', N'Hamburguesas', N'SmashBurger', N'Doble carne con técnica smash, doble queso amarillo y doble bacon, papitas ralladas y salsa especial para hamburguesas, en brioche. Sin huevo ni vegetales.', 10, N''),
        (10, N'BURDA-010', N'Hamburguesas', N'La Criolla', N'Nuestra Sencilla con queso blanco frito, tajadas y topping de tequeños incluido. Carne o pollo, queso amarillo, huevo, lechuga, tomate, papitas ralladas y salsa especial, en pan brioche.', 12, N''),
        (11, N'BURDA-011', N'Hamburguesas', N'La Maracucha', N'Nuestra Sencilla con jamón y queso blanco. Carne o pollo, queso amarillo, huevo, lechuga, tomate, papitas ralladas y salsa especial, en pan brioche.', 8, N''),
        (12, N'BURDA-012', N'BurDogs', N'BurDog', N'Salchicha, repollo, cebolla y papitas ralladas, con nuestra salsa especial para hot dogs. Elige queso parmesano o amarillo.', 3.50, N'burdog.png'),
        (13, N'BURDA-013', N'BurDogs', N'BurDog Jr', N'Pan y salchicha pequeños, repollo, cebolla, papitas ralladas y salsa especial para hot dogs. Elige queso parmesano o amarillo.', 2, N''),
        (14, N'BURDA-014', N'BurDogs', N'Queso Caliente', N'BurDog con queso de mano fundido: salchicha, repollo, cebolla, papitas ralladas, queso parmesano o amarillo y nuestra salsa especial para hot dogs.', 5.50, N'queso-caliente.png'),
        (15, N'BURDA-015', N'BurDogs', N'Bacon Caliente', N'BurDog con bacon crujiente: salchicha, repollo, cebolla, papitas ralladas, queso parmesano o amarillo y nuestra salsa especial para hot dogs.', 4.50, N''),
        (16, N'BURDA-016', N'Bebidas', N'Sodas', N'', 1.50, N''),
        (17, N'BURDA-017', N'Bebidas', N'Té frío de la casa', N'', 1, N''),
        (18, N'BURDA-018', N'Bebidas', N'Frescolita', N'', 1.75, N''),
        (19, N'BURDA-019', N'Bebidas', N'Malta', N'', 1.75, N''),
        (20, N'BURDA-020', N'Adicionales', N'Bacon', N'', 1, N''),
        (21, N'BURDA-021', N'Adicionales', N'Huevo', N'', 1, N''),
        (22, N'BURDA-022', N'Adicionales', N'Maíz', N'', 1, N''),
        (23, N'BURDA-023', N'Adicionales', N'Queso de mano', N'', 2, N''),
        (24, N'BURDA-024', N'Adicionales', N'Tenders individuales', N'Tenders de pollo doraditos y crujientes, perfectos para agregar a tu pedido. Con salsa de la casa. Precio por unidad.', 1.50, N''),
        (25, N'BURDA-025', N'Pepitos', N'Pepito Burda', N'Pan viril completo con carne, pollo, chorizo y bacon; lechuga, maíz, queso parmesano y amarillo, papitas ralladas y salsas de la casa.', 14, N'pepito.png'),
        (26, N'BURDA-026', N'Pepitos', N'Pepito Sencillo', N'Medio pan viril con carne, pollo, chorizo y bacon; lechuga, maíz, queso parmesano y amarillo, papitas ralladas y salsas de la casa.', 8, N''),
        (27, N'BURDA-027', N'Pepitos', N'PepiWrap', N'Carne, pollo, chorizo y bacon, con lechuga, maíz, quesos parmesano y amarillo, papitas ralladas y salsas de la casa, en tortilla.', 10, N''),
        (28, N'BURDA-028', N'SalchiBurdas', N'SalchiBurda', N'Papas fritas con salchicha, chorizo, pollo, bacon, maíz, queso parmesano y amarillo y nuestras salsas. Cargada de sabor.', 8, N'salchiburda.png'),
        (29, N'BURDA-029', N'SalchiBurdas', N'SalchiBurda Jr', N'Una porción más pequeña: papas fritas, salchicha, chorizo, bacon, maíz, queso parmesano y amarillo y salsas de la casa. Sin pollo.', 5, N''),
        (30, N'BURDA-030', N'BurDogs', N'Vaca Flaca', N'Hot dog cargado de sabor: jamón, queso amarillo, queso blanco frito y bacon, con repollo, papitas ralladas y salsas.', 4.50, N'vaca-flaca.png'),
        (31, N'BURDA-031', N'Especialidades', N'Arepa Burger', N'Carne o pollo, queso amarillo, huevo, lechuga, tomate, papitas ralladas y salsa especial, en arepa.', 6, N'arepa-burger.jpg'),
        (32, N'BURDA-032', N'Pepitos', N'Pepito Sencillo + Queso de Mano', N'Medio pan viril.', 10, N''),
        (33, N'BURDA-033', N'Pepitos', N'Pepito Burda + Queso de Mano', N'Pan viril completo.', 16, N''),
        (34, N'BURDA-034', N'Combos', N'La Juntadera Burda', N'¡La juntadera tiene sabor Burda! Hamburguesa, pepito, BurDogs, papas y tenders crujientes, acompañados de cuatro tés fríos. Incluye: 2 BurDog Jr; 1 Hamburguesa Sencilla; 1 Pepito Sencillo; 2 raciones de papas fritas; 6 tenders de pollo; 4 tés fríos.', 25.99, N''),
        (35, N'BURDA-035', N'Combos', N'La Burda Fiesta', N'¡Una fiesta de sabores para compartir! Dos SalchiBurdas, BurDogs, hamburguesa y tenders crujientes, acompañados de cuatro tés fríos. Incluye: 2 SalchiBurda regulares; 2 BurDog Jr; 1 Hamburguesa Sencilla; 6 tenders de pollo; 4 tés fríos.', 29.99, N''),
        (36, N'BURDA-036', N'Combos', N'Par de BurDogs', N'2 BurDogs · 1 orden de papas fritas · 1 té frío de 12 oz.', 8, N''),
        (37, N'BURDA-037', N'Combos', N'Burda Dúo', N'2 Sencillas · 1 orden de papas para compartir · 2 tés fríos.', 14, N''),
        (38, N'BURDA-038', N'Combos', N'Burda Mix', N'1 BurdaBurger · 2 BurDogs · 1 orden de papas · 2 tés fríos.', 18, N''),
        (39, N'BURDA-039', N'Combos', N'Burda Crew', N'2 Dobles · 2 BurDogs · 2 órdenes de papas · 4 tés fríos.', 27.00, N''),
        (40, N'BURDA-040', N'Combos', N'Combo de Tenders', N'Cuatro tenders doraditos y crujientes, acompañados de papas fritas, té frío y salsa de la casa. Incluye: 4 tenders de pollo; Papas fritas; Té frío de la casa; Salsa de la casa incluida.', 6.00, N'tenders.png');
    INSERT dbo.Categoria (Nombre, Descripcion) SELECT DISTINCT Categoria, N'Catálogo autorizado BURDABITES' FROM @Catalogo;
    INSERT dbo.Categoria (Nombre, Descripcion) VALUES (N'Temporada', N'Categoría disponible para productos de temporada');
    INSERT dbo.Producto (IdCategoria, Codigo, Nombre, Descripcion, Precio, Stock, StockMinimo, Imagen)
    SELECT c.IdCategoria, a.Codigo, a.Producto, a.Descripcion, a.Precio, 20, 5, a.Imagen
    FROM @Catalogo AS a JOIN dbo.Categoria AS c ON c.Nombre = a.Categoria;
    DECLARE @Clientes TABLE (Numero INT PRIMARY KEY, Nombre NVARCHAR(120));
    DECLARE @ClienteDemo int = 1;
    WHILE @ClienteDemo <= 15
    BEGIN
        INSERT @Clientes VALUES (@ClienteDemo, CONCAT(N'Cliente de muestra ', RIGHT(CONCAT(N'0',@ClienteDemo),2)));
        SET @ClienteDemo += 1;
    END;
    INSERT dbo.Cliente (Nombre)
    SELECT Nombre FROM @Clientes;
    INSERT dbo.MovimientoInventario (IdProducto, TipoMovimiento, Cantidad, StockAnterior, StockNuevo, Motivo, FechaMovimiento)
    SELECT IdProducto, N'Entrada', 20, 0, 20, N'Stock inicial ficticio', DATEADD(DAY,-110,SYSUTCDATETIME()) FROM dbo.Producto;
    -- 199 movimientos fechados con pedido, detalle, pago e historial; después se agrega un pedido demorado sin pago.
    DECLARE @Numero INT = 1, @Fecha DATETIME2, @IdPedido INT, @IdProducto INT, @Precio DECIMAL(10,2),
        @IdCliente INT, @Cantidad INT, @Descuento DECIMAL(10,2), @Subtotal DECIMAL(10,2), @Total DECIMAL(10,2),
        @Modalidad NVARCHAR(20), @EstadoPedido NVARCHAR(20), @MetodoPago NVARCHAR(20), @EstadoPago NVARCHAR(20);
    WHILE @Numero <= 199
    BEGIN
        SET @Fecha = DATEADD(HOUR, -(200 - @Numero) * 13, SYSUTCDATETIME());
        SELECT @IdProducto = IdProducto, @Precio = Precio FROM dbo.Producto
        WHERE Codigo = (SELECT Codigo FROM @Catalogo WHERE Numero = 1 + (@Numero - 1) % 40);
        SELECT @IdCliente = c.IdCliente FROM dbo.Cliente AS c
        JOIN @Clientes AS cl ON cl.Nombre = c.Nombre
        WHERE cl.Numero = 1 + (@Numero - 1) % 15;
        SET @Cantidad = 1 + (@Numero % 3);
        SET @Subtotal = @Precio * @Cantidad;
        SET @Descuento = CASE WHEN @Numero % 4 = 0 THEN ROUND(@Subtotal * 0.10, 2) ELSE 0 END;
        SET @Total = @Subtotal - @Descuento;
        SET @Modalidad = CASE @Numero % 3 WHEN 0 THEN N'Delivery' WHEN 1 THEN N'Local' ELSE N'Para llevar' END;
        SET @EstadoPedido = CASE WHEN @Numero % 7 = 0 THEN N'Cancelado'
                                 WHEN @Numero = 1 THEN N'Pendiente'
                                 WHEN @Numero = 2 THEN N'Confirmado'
                                 WHEN @Numero = 3 THEN N'En preparación'
                                 ELSE N'Entregado' END;
        SET @MetodoPago = CASE @Numero % 4 WHEN 0 THEN N'Tarjeta' WHEN 1 THEN N'Efectivo' WHEN 2 THEN N'Yappy' ELSE N'Transferencia' END;
        SET @EstadoPago = CASE WHEN @EstadoPedido = N'Cancelado' THEN N'Anulado'
                               WHEN @Numero % 5 = 0 THEN N'Pendiente'
                               ELSE N'Confirmado' END;

        INSERT dbo.Pedido (IdCliente, FechaPedido, Modalidad, Estado, Subtotal, Descuento, Observaciones)
        VALUES (@IdCliente, @Fecha, @Modalidad, @EstadoPedido, @Subtotal, @Descuento, N'Pedido ficticio de demostración');
        SET @IdPedido = CONVERT(INT, SCOPE_IDENTITY());
        INSERT dbo.DetallePedido (IdPedido, IdProducto, Cantidad, PrecioUnitario, Descuento)
        VALUES (@IdPedido, @IdProducto, @Cantidad, @Precio, @Descuento);
        DECLARE @Stock INT;
        SELECT @Stock = Stock FROM dbo.Producto WITH (UPDLOCK, HOLDLOCK) WHERE IdProducto = @IdProducto;
        IF @EstadoPedido <> N'Cancelado'
        BEGIN
            UPDATE dbo.Producto SET Stock = @Stock - @Cantidad WHERE IdProducto = @IdProducto;
            INSERT dbo.MovimientoInventario (IdProducto, IdPedido, TipoMovimiento, Cantidad, StockAnterior, StockNuevo, Motivo, FechaMovimiento)
            VALUES (@IdProducto, @IdPedido, N'Salida', @Cantidad, @Stock, @Stock - @Cantidad, N'Venta ficticia', @Fecha);
        END
        INSERT dbo.Pago (IdPedido, FechaPago, MetodoPago, Monto, Estado, FechaConfirmacion)
        VALUES (@IdPedido, @Fecha, @MetodoPago, @Total, @EstadoPago, CASE WHEN @EstadoPago = N'Confirmado' THEN @Fecha ELSE NULL END);
        INSERT dbo.HistorialPedido (IdPedido, EstadoNuevo, FechaCambio)
        VALUES (@IdPedido, @EstadoPedido, @Fecha);
        SET @Numero += 1;
    END;
    SELECT @IdProducto = IdProducto FROM dbo.Producto WHERE Codigo = N'BURDA-001';
    INSERT dbo.Promocion (IdProducto, Nombre, PorcentajeDescuento, FechaInicio, FechaFin)
    VALUES (@IdProducto, N'Promoción ficticia', 10, DATEADD(DAY, -1, SYSUTCDATETIME()), DATEADD(DAY, 7, SYSUTCDATETIME()));

    DECLARE @Demorado dbo.TipoDetallePedido;
    INSERT @Demorado VALUES (@IdProducto, 1, NULL);
    EXEC dbo.sp_Pedido_Registrar @Modalidad = N'Para llevar', @Detalles = @Demorado,
        @Observaciones = N'Pedido ficticio demorado', @PedidoCreado = @IdPedido OUTPUT, @EmitirResultado = 0;
    UPDATE dbo.Pedido SET FechaPedido = DATEADD(MINUTE, -45, SYSUTCDATETIME()) WHERE IdPedido = @IdPedido;
    INSERT dbo.MovimientoInventario (IdProducto, TipoMovimiento, Cantidad, StockAnterior, StockNuevo, Motivo)
    SELECT IdProducto, N'Salida', Stock - objetivo, Stock, objetivo, N'Consumo de muestra'
    FROM dbo.Producto CROSS APPLY (VALUES (CASE Codigo WHEN N'BURDA-039' THEN 0 ELSE 2 END)) v(objetivo)
    WHERE Codigo IN (N'BURDA-039', N'BURDA-040') AND Stock > objetivo;
    UPDATE dbo.Producto SET Stock = CASE Codigo WHEN N'BURDA-039' THEN 0 ELSE 2 END WHERE Codigo IN (N'BURDA-039', N'BURDA-040');
    UPDATE dbo.Pedido SET Archivado=1
    WHERE IdPedido IN (SELECT TOP (4) IdPedido FROM dbo.Pedido WHERE Estado IN (N'Entregado',N'Cancelado') ORDER BY IdPedido);
    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
