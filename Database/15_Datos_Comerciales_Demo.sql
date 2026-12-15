-- Semilla comercial ficticia, idempotente y sin cambios de esquema.
-- Requisitos: scripts 01–06 y al menos un Usuario activo aprovisionado por el flujo autorizado.
-- No crea usuarios, contraseñas, imágenes físicas ni objetos de base de datos.
-- NO ejecutar en Azure sin contraste de contratos, copia de seguridad y autorización expresa.
-- Las claves y el prefijo DEMO-COMERCIAL identifican el escenario y evitan duplicarlo.

IF DB_NAME() <> N'BurgerBite_Dev' AND DB_NAME() NOT LIKE N'BurgerBite[_]Demo%'
    THROW 51501, N'Usa BurgerBite_Dev o una base BurgerBite_Demo autorizada.', 1;

IF OBJECT_ID(N'dbo.Categoria', N'U') IS NULL
    OR OBJECT_ID(N'dbo.Producto', N'U') IS NULL
    OR OBJECT_ID(N'dbo.Cliente', N'U') IS NULL
    OR OBJECT_ID(N'dbo.Pedido', N'U') IS NULL
    OR OBJECT_ID(N'dbo.DetallePedido', N'U') IS NULL
    OR OBJECT_ID(N'dbo.Pago', N'U') IS NULL
    OR OBJECT_ID(N'dbo.MovimientoInventario', N'U') IS NULL
    OR OBJECT_ID(N'dbo.HistorialPedido', N'U') IS NULL
    OR OBJECT_ID(N'dbo.Promocion', N'U') IS NULL
    OR OBJECT_ID(N'dbo.MetaVenta', N'U') IS NULL
    OR OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
    THROW 51502, N'Faltan tablas de los scripts 01, 02 o 03.', 1;

IF COL_LENGTH(N'dbo.DetallePedido', N'Descuento') IS NULL
    OR COL_LENGTH(N'dbo.Pago', N'FechaConfirmacion') IS NULL
    THROW 51503, N'Aplica primero las columnas propuestas por el script 05.', 1;

-- MetaVenta.IdUsuario es obligatorio. No se fabrican credenciales para sortear esa FK.
IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE Activo = 1)
    THROW 51504, N'Provisiona primero un usuario activo para asociar las cuatro metas.', 1;

SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Ahora DATETIME2 = SYSUTCDATETIME();
DECLARE @HoyLocal DATE = CONVERT(DATE, DATEADD(HOUR, -5, @Ahora));
DECLARE @IdUsuarioDemo INT;
SELECT @IdUsuarioDemo = MIN(IdUsuario) FROM dbo.Usuario WHERE Activo = 1;

DECLARE @Categorias TABLE
(
    Numero INT PRIMARY KEY,
    Nombre NVARCHAR(80) NOT NULL,
    Descripcion NVARCHAR(250) NOT NULL,
    IdCategoria INT NULL
);

INSERT @Categorias (Numero, Nombre, Descripcion) VALUES
    (1, N'Hamburguesas', N'DEMO-COMERCIAL | Hamburguesas de res, pollo y vegetales.'),
    (2, N'Pepitos', N'DEMO-COMERCIAL | Pepitos venezolanos con rellenos y salsas.'),
    (3, N'Perros calientes', N'DEMO-COMERCIAL | Perros calientes de preparación artesanal.'),
    (4, N'Salchipapas', N'DEMO-COMERCIAL | Salchipapas individuales y para compartir.'),
    (5, N'Combos', N'DEMO-COMERCIAL | Combinaciones de comida, acompañamiento y bebida.'),
    (6, N'Bebidas', N'DEMO-COMERCIAL | Bebidas frías, jugos y malteadas.'),
    (7, N'Adicionales', N'DEMO-COMERCIAL | Acompañamientos, quesos, proteínas y salsas.');

DECLARE @Productos TABLE
(
    Numero INT PRIMARY KEY,
    NumeroCategoria INT NOT NULL,
    Codigo NVARCHAR(20) NOT NULL UNIQUE,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(500) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    StockFinal INT NOT NULL,
    StockMinimo INT NOT NULL,
    Imagen NVARCHAR(500) NOT NULL,
    IdProducto INT NULL
);

-- Los nombres de imagen cumplen el contrato de archivo local de la aplicación.
-- Los JPG no se incluyen en este script: la interfaz mostrará su ilustración de respaldo
-- hasta que el equipo copie archivos propios o autorizados a %LOCALAPPDATA%\BurdaBite\Imagenes.
INSERT @Productos
    (Numero, NumeroCategoria, Codigo, Nombre, Descripcion, Precio, StockFinal, StockMinimo, Imagen)
VALUES
    (1, 1, N'DEMO-HAM-001', N'Hamburguesa clásica', N'DEMO-COMERCIAL | Res de 120 g, lechuga, tomate, cebolla, queso y salsas de la casa.', 5.75, 45, 10, N'demo-hamburguesa-clasica.jpg'),
    (2, 1, N'DEMO-HAM-002', N'Hamburguesa con queso', N'DEMO-COMERCIAL | Res de 150 g, doble queso amarillo, vegetales frescos y mayonesa.', 6.25, 8, 10, N'demo-hamburguesa-queso.jpg'),
    (3, 1, N'DEMO-HAM-003', N'Hamburguesa doble', N'DEMO-COMERCIAL | Dos carnes de res de 120 g, queso, tocineta, vegetales y salsa especial.', 8.50, 32, 8, N'demo-hamburguesa-doble.jpg'),
    (4, 1, N'DEMO-HAM-004', N'Hamburguesa de pollo', N'DEMO-COMERCIAL | Pechuga de pollo a la plancha, queso, lechuga, tomate y salsa de ajo.', 6.00, 28, 8, N'demo-hamburguesa-pollo.jpg'),
    (5, 1, N'DEMO-HAM-005', N'Hamburguesa vegetariana', N'DEMO-COMERCIAL | Tortilla de garbanzos y vegetales, queso, lechuga, tomate y aguacate.', 6.50, 0, 6, N'demo-hamburguesa-vegetariana.jpg'),
    (6, 2, N'DEMO-PEP-001', N'Pepito de pollo', N'DEMO-COMERCIAL | Pan artesanal con pollo guisado, queso, papas al hilo y salsas.', 6.75, 30, 8, N'demo-pepito-pollo.jpg'),
    (7, 2, N'DEMO-PEP-002', N'Pepito de res', N'DEMO-COMERCIAL | Pan artesanal con res desmenuzada, queso, vegetales y papas al hilo.', 7.25, 24, 8, N'demo-pepito-res.jpg'),
    (8, 2, N'DEMO-PEP-003', N'Pepito mixto', N'DEMO-COMERCIAL | Pollo y res, queso fundido, jamón, vegetales, papas al hilo y salsas.', 8.25, 20, 6, N'demo-pepito-mixto.jpg'),
    (9, 2, N'DEMO-PEP-004', N'Pepito de queso', N'DEMO-COMERCIAL | Pan artesanal con mezcla de quesos fundidos, vegetales y salsa de ajo.', 7.00, 18, 6, N'demo-pepito-queso.jpg'),
    (10, 2, N'DEMO-PEP-005', N'Pepito vegetal', N'DEMO-COMERCIAL | Vegetales salteados, aguacate, queso, papas al hilo y salsa de la casa.', 6.50, 4, 8, N'demo-pepito-vegetal.jpg'),
    (11, 3, N'DEMO-PER-001', N'Perro venezolano', N'DEMO-COMERCIAL | Salchicha, repollo, zanahoria, queso rallado, papas al hilo y salsas.', 3.75, 38, 10, N'demo-perro-venezolano.jpg'),
    (12, 3, N'DEMO-PER-002', N'Perro clásico', N'DEMO-COMERCIAL | Salchicha, pan suave, mostaza, ketchup y mayonesa.', 3.25, 8, 10, N'demo-perro-clasico.jpg'),
    (13, 3, N'DEMO-PER-003', N'Perro con queso', N'DEMO-COMERCIAL | Salchicha, queso fundido y queso rallado, papas al hilo y salsas.', 4.00, 34, 10, N'demo-perro-queso.jpg'),
    (14, 3, N'DEMO-PER-004', N'Perro doble', N'DEMO-COMERCIAL | Dos salchichas, queso, repollo, papas al hilo y salsas de la casa.', 5.25, 22, 8, N'demo-perro-doble.jpg'),
    (15, 3, N'DEMO-PER-005', N'Perro mixto', N'DEMO-COMERCIAL | Salchicha, pollo desmenuzado, queso, maíz, papas al hilo y salsas.', 4.75, 0, 8, N'demo-perro-mixto.jpg'),
    (16, 4, N'DEMO-SAL-001', N'Salchipapas personal', N'DEMO-COMERCIAL | Papas fritas, salchicha, queso rallado y salsas en porción individual.', 4.50, 35, 8, N'demo-salchipapas-personal.jpg'),
    (17, 4, N'DEMO-SAL-002', N'Salchipapas clásicas', N'DEMO-COMERCIAL | Papas fritas, salchichas, repollo, queso y salsas de la casa.', 5.25, 26, 8, N'demo-salchipapas-clasicas.jpg'),
    (18, 4, N'DEMO-SAL-003', N'Salchipapas mixtas', N'DEMO-COMERCIAL | Papas, salchicha, pollo y res, queso fundido y salsas.', 6.50, 20, 6, N'demo-salchipapas-mixtas.jpg'),
    (19, 4, N'DEMO-SAL-004', N'Salchipapas con queso', N'DEMO-COMERCIAL | Papas y salchichas cubiertas con queso fundido y salsa de ajo.', 5.75, 16, 6, N'demo-salchipapas-queso.jpg'),
    (20, 4, N'DEMO-SAL-005', N'Salchipapas familiares', N'DEMO-COMERCIAL | Porción para compartir con papas, salchichas, pollo, queso y salsas.', 9.75, 6, 10, N'demo-salchipapas-familiares.jpg'),
    (21, 5, N'DEMO-COM-001', N'Combo clásico', N'DEMO-COMERCIAL | Hamburguesa clásica, papas medianas y refresco de 12 onzas.', 8.50, 40, 10, N'demo-combo-clasico.jpg'),
    (22, 5, N'DEMO-COM-002', N'Combo doble', N'DEMO-COMERCIAL | Hamburguesa doble, papas medianas y refresco de 12 onzas.', 11.50, 30, 8, N'demo-combo-doble.jpg'),
    (23, 5, N'DEMO-COM-003', N'Combo pepito', N'DEMO-COMERCIAL | Pepito de pollo, papas medianas y limonada natural.', 10.25, 25, 8, N'demo-combo-pepito.jpg'),
    (24, 5, N'DEMO-COM-004', N'Combo dos perros', N'DEMO-COMERCIAL | Dos perros venezolanos, papas pequeñas y refresco de 12 onzas.', 8.75, 18, 6, N'demo-combo-dos-perros.jpg'),
    (25, 5, N'DEMO-COM-005', N'Combo familiar', N'DEMO-COMERCIAL | Cuatro hamburguesas clásicas, dos papas familiares y cuatro refrescos.', 22.50, 3, 6, N'demo-combo-familiar.jpg'),
    (26, 6, N'DEMO-BEB-001', N'Agua embotellada', N'DEMO-COMERCIAL | Botella de agua de 500 ml, servida fría.', 1.00, 60, 15, N'demo-agua.jpg'),
    (27, 6, N'DEMO-BEB-002', N'Refresco', N'DEMO-COMERCIAL | Refresco embotellado de 12 onzas; sabores según disponibilidad.', 1.50, 48, 12, N'demo-refresco.jpg'),
    (28, 6, N'DEMO-BEB-003', N'Limonada natural', N'DEMO-COMERCIAL | Limonada de 16 onzas con hielo y azúcar ajustable.', 2.25, 36, 10, N'demo-limonada.jpg'),
    (29, 6, N'DEMO-BEB-004', N'Jugo natural', N'DEMO-COMERCIAL | Jugo de 16 onzas preparado con fruta de temporada y hielo.', 2.75, 30, 10, N'demo-jugo-natural.jpg'),
    (30, 6, N'DEMO-BEB-005', N'Malteada', N'DEMO-COMERCIAL | Malteada de 16 onzas con helado; sabores según disponibilidad.', 3.75, 0, 8, N'demo-malteada.jpg'),
    (31, 7, N'DEMO-ADI-001', N'Papas fritas', N'DEMO-COMERCIAL | Porción mediana de papas fritas con sal y salsas.', 2.50, 42, 10, N'demo-papas-fritas.jpg'),
    (32, 7, N'DEMO-ADI-002', N'Queso adicional', N'DEMO-COMERCIAL | Porción adicional de queso amarillo o queso rallado.', 0.75, 50, 12, N'demo-queso-adicional.jpg'),
    (33, 7, N'DEMO-ADI-003', N'Tocineta adicional', N'DEMO-COMERCIAL | Porción de tocineta dorada para complementar el pedido.', 1.25, 25, 8, N'demo-tocineta.jpg'),
    (34, 7, N'DEMO-ADI-004', N'Salsa de ajo', N'DEMO-COMERCIAL | Recipiente individual de salsa cremosa de ajo.', 0.50, 55, 15, N'demo-salsa-ajo.jpg'),
    (35, 7, N'DEMO-ADI-005', N'Ensalada adicional', N'DEMO-COMERCIAL | Porción individual de lechuga, tomate, repollo y zanahoria.', 1.50, 5, 8, N'demo-ensalada.jpg');

DECLARE @Clientes TABLE
(
    Numero INT PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Telefono NVARCHAR(25) NOT NULL,
    Correo NVARCHAR(150) NOT NULL,
    IdCliente INT NULL
);

INSERT @Clientes (Numero, Nombre, Telefono, Correo) VALUES
    (1, N'Cliente demo 01', N'+507 0000-0001', N'cliente01@demo.burdabite.invalid'),
    (2, N'Cliente demo 02', N'+507 0000-0002', N'cliente02@demo.burdabite.invalid'),
    (3, N'Cliente demo 03', N'+507 0000-0003', N'cliente03@demo.burdabite.invalid'),
    (4, N'Cliente demo 04', N'+507 0000-0004', N'cliente04@demo.burdabite.invalid'),
    (5, N'Cliente demo 05', N'+507 0000-0005', N'cliente05@demo.burdabite.invalid'),
    (6, N'Cliente demo 06', N'+507 0000-0006', N'cliente06@demo.burdabite.invalid'),
    (7, N'Cliente demo 07', N'+507 0000-0007', N'cliente07@demo.burdabite.invalid'),
    (8, N'Cliente demo 08', N'+507 0000-0008', N'cliente08@demo.burdabite.invalid'),
    (9, N'Cliente demo 09', N'+507 0000-0009', N'cliente09@demo.burdabite.invalid'),
    (10, N'Cliente demo 10', N'+507 0000-0010', N'cliente10@demo.burdabite.invalid'),
    (11, N'Cliente demo 11', N'+507 0000-0011', N'cliente11@demo.burdabite.invalid'),
    (12, N'Cliente demo 12', N'+507 0000-0012', N'cliente12@demo.burdabite.invalid'),
    (13, N'Cliente demo 13', N'+507 0000-0013', N'cliente13@demo.burdabite.invalid'),
    (14, N'Cliente demo 14', N'+507 0000-0014', N'cliente14@demo.burdabite.invalid'),
    (15, N'Cliente demo 15', N'+507 0000-0015', N'cliente15@demo.burdabite.invalid'),
    (16, N'Cliente demo 16', N'+507 0000-0016', N'cliente16@demo.burdabite.invalid'),
    (17, N'Cliente demo 17', N'+507 0000-0017', N'cliente17@demo.burdabite.invalid'),
    (18, N'Cliente demo 18', N'+507 0000-0018', N'cliente18@demo.burdabite.invalid'),
    (19, N'Cliente demo 19', N'+507 0000-0019', N'cliente19@demo.burdabite.invalid'),
    (20, N'Cliente demo 20', N'+507 0000-0020', N'cliente20@demo.burdabite.invalid'),
    (21, N'Cliente demo 21', N'+507 0000-0021', N'cliente21@demo.burdabite.invalid'),
    (22, N'Cliente demo 22', N'+507 0000-0022', N'cliente22@demo.burdabite.invalid'),
    (23, N'Cliente demo 23', N'+507 0000-0023', N'cliente23@demo.burdabite.invalid'),
    (24, N'Cliente demo 24', N'+507 0000-0024', N'cliente24@demo.burdabite.invalid'),
    (25, N'Cliente demo 25', N'+507 0000-0025', N'cliente25@demo.burdabite.invalid'),
    (26, N'Cliente demo 26', N'+507 0000-0026', N'cliente26@demo.burdabite.invalid'),
    (27, N'Cliente demo 27', N'+507 0000-0027', N'cliente27@demo.burdabite.invalid'),
    (28, N'Cliente demo 28', N'+507 0000-0028', N'cliente28@demo.burdabite.invalid'),
    (29, N'Cliente demo 29', N'+507 0000-0029', N'cliente29@demo.burdabite.invalid'),
    (30, N'Cliente demo 30', N'+507 0000-0030', N'cliente30@demo.burdabite.invalid');

DECLARE @Pedidos TABLE
(
    Numero INT PRIMARY KEY,
    FechaPedido DATETIME2 NOT NULL,
    IdCliente INT NOT NULL,
    Modalidad NVARCHAR(20) NOT NULL,
    Estado NVARCHAR(20) NOT NULL,
    Observaciones NVARCHAR(500) NOT NULL,
    Subtotal DECIMAL(12,2) NOT NULL DEFAULT 0,
    Descuento DECIMAL(12,2) NOT NULL DEFAULT 0,
    IdPedido INT NULL
);

DECLARE @Lineas TABLE
(
    NumeroPedido INT NOT NULL,
    NumeroLinea INT NOT NULL,
    NumeroProducto INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Descuento DECIMAL(12,2) NOT NULL,
    Observaciones NVARCHAR(250) NOT NULL,
    PRIMARY KEY (NumeroPedido, NumeroLinea)
);

DECLARE @Promociones TABLE
(
    Nombre NVARCHAR(100) PRIMARY KEY,
    NumeroProducto INT NOT NULL,
    Descripcion NVARCHAR(250) NOT NULL,
    PorcentajeDescuento DECIMAL(5,2) NOT NULL,
    FechaInicio DATETIME2 NOT NULL,
    FechaFin DATETIME2 NOT NULL,
    Activo BIT NOT NULL
);

INSERT @Promociones VALUES
    (N'DEMO COMERCIAL | Clásica al 10 %', 1, N'DEMO-COMERCIAL | Descuento ficticio vigente para hamburguesa clásica.', 10.00, DATEADD(DAY, -7, @Ahora), DATEADD(DAY, 30, @Ahora), 1),
    (N'DEMO COMERCIAL | Pepito mixto al 12 %', 8, N'DEMO-COMERCIAL | Descuento ficticio vigente para pepito mixto.', 12.00, DATEADD(DAY, -3, @Ahora), DATEADD(DAY, 21, @Ahora), 1),
    (N'DEMO COMERCIAL | Combo familiar al 8 %', 25, N'DEMO-COMERCIAL | Descuento ficticio vigente para combo familiar.', 8.00, DATEADD(DAY, -1, @Ahora), DATEADD(DAY, 14, @Ahora), 1),
    (N'DEMO COMERCIAL | Limonada al 15 %', 28, N'DEMO-COMERCIAL | Promoción futura ficticia para limonada natural.', 15.00, DATEADD(DAY, 7, @Ahora), DATEADD(DAY, 37, @Ahora), 1),
    (N'DEMO COMERCIAL | Papas al 5 %', 31, N'DEMO-COMERCIAL | Promoción histórica ficticia conservada inactiva.', 5.00, DATEADD(DAY, -45, @Ahora), DATEADD(DAY, -15, @Ahora), 0);

DECLARE @Metas TABLE
(
    Nombre NVARCHAR(100) PRIMARY KEY,
    TipoMeta NVARCHAR(20) NOT NULL,
    MontoObjetivo DECIMAL(12,2) NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE NOT NULL
);

INSERT @Metas VALUES
    (N'DEMO COMERCIAL | Venta diaria', N'Diaria', 65.00, @HoyLocal, @HoyLocal),
    (N'DEMO COMERCIAL | Venta semanal', N'Semanal', 425.00, DATEADD(DAY, -(DATEPART(WEEKDAY, @HoyLocal) - 1), @HoyLocal), DATEADD(DAY, 7 - DATEPART(WEEKDAY, @HoyLocal), @HoyLocal)),
    (N'DEMO COMERCIAL | Venta mensual', N'Mensual', 1650.00, DATEFROMPARTS(YEAR(@HoyLocal), MONTH(@HoyLocal), 1), EOMONTH(@HoyLocal)),
    (N'DEMO COMERCIAL | Trimestre demostrativo', N'Personalizada', 4500.00, DATEADD(DAY, -89, @HoyLocal), @HoyLocal);

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @EstadoBloqueo INT;
    EXEC @EstadoBloqueo = sys.sp_getapplock
        @Resource = N'BurdaBite_Datos_Comerciales_Demo',
        @LockMode = N'Exclusive',
        @LockOwner = N'Transaction',
        @LockTimeout = 10000;
    IF @EstadoBloqueo < 0
        THROW 51505, N'No se pudo reservar la carga comercial; inténtala de nuevo.', 1;

    -- Un código reservado no debe adoptar ni sobrescribir un producto ajeno a la demo.
    IF EXISTS
    (
        SELECT 1
        FROM dbo.Producto AS p
        JOIN @Productos AS d ON d.Codigo = p.Codigo
        WHERE p.Descripcion IS NULL OR p.Descripcion NOT LIKE N'DEMO-COMERCIAL | Producto%'
    )
        THROW 51506, N'Un código DEMO ya pertenece a un producto no identificado como demo.', 1;

    -- Las categorías usan su nombre único como clave natural. Si ya existían, se conservan.
    INSERT dbo.Categoria (Nombre, Descripcion, Activo)
    SELECT d.Nombre, d.Descripcion, 1
    FROM @Categorias AS d
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Categoria AS c WHERE c.Nombre = d.Nombre);

    UPDATE d SET IdCategoria = c.IdCategoria
    FROM @Categorias AS d
    JOIN dbo.Categoria AS c ON c.Nombre = d.Nombre;

    INSERT dbo.Producto
        (IdCategoria, Codigo, Nombre, Descripcion, Precio, Stock, StockMinimo, Imagen, Activo, FechaRegistro)
    SELECT c.IdCategoria, d.Codigo, d.Nombre,
        N'DEMO-COMERCIAL | Producto · ' + d.Descripcion,
        d.Precio, 0, d.StockMinimo, d.Imagen, 1, @Ahora
    FROM @Productos AS d
    JOIN @Categorias AS c ON c.Numero = d.NumeroCategoria
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Producto AS p WHERE p.Codigo = d.Codigo);

    UPDATE d SET IdProducto = p.IdProducto
    FROM @Productos AS d
    JOIN dbo.Producto AS p ON p.Codigo = d.Codigo;

    IF EXISTS (SELECT 1 FROM @Productos WHERE IdProducto IS NULL)
        THROW 51507, N'No se pudieron resolver los 35 productos de la demo.', 1;

    -- El dominio reservado .invalid y los teléfonos cero impiden confundirlos con clientes reales.
    INSERT dbo.Cliente (Nombre, Telefono, Correo, Activo, FechaRegistro)
    SELECT d.Nombre, d.Telefono, d.Correo, 1, @Ahora
    FROM @Clientes AS d
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Cliente AS c WHERE c.Correo = d.Correo);

    UPDATE d SET IdCliente = x.IdCliente
    FROM @Clientes AS d
    CROSS APPLY
    (
        SELECT MIN(c.IdCliente) AS IdCliente
        FROM dbo.Cliente AS c
        WHERE c.Correo = d.Correo
    ) AS x;

    IF EXISTS (SELECT 1 FROM @Clientes WHERE IdCliente IS NULL)
        THROW 51508, N'No se pudieron resolver los 30 clientes de la demo.', 1;

    -- Las observaciones son la clave idempotente de cada pedido; no se usan identidades fijas.
    IF EXISTS
    (
        SELECT p.Observaciones
        FROM dbo.Pedido AS p
        WHERE p.Observaciones LIKE N'DEMO-COMERCIAL | Pedido histórico %'
        GROUP BY p.Observaciones
        HAVING COUNT(*) > 1
    )
        THROW 51509, N'Hay observaciones duplicadas en pedidos comerciales demo.', 1;

    DECLARE @Numero INT = 1;
    DECLARE @Consecutivo NCHAR(3);
    DECLARE @MinutosAtras INT;
    DECLARE @FechaPedido DATETIME2;
    DECLARE @EstadoPedido NVARCHAR(20);

    WHILE @Numero <= 200
    BEGIN
        SET @Consecutivo = RIGHT(N'000' + CONVERT(NVARCHAR(3), @Numero), 3);
        SET @MinutosAtras = 60 + ((200 - @Numero) * 129480) / 199;
        SET @FechaPedido = DATEADD(MINUTE, -@MinutosAtras, @Ahora);
        SET @EstadoPedido = CASE
            WHEN (@Numero <= 190 AND @Numero % 19 = 0) OR @Numero = 200 THEN N'Cancelado'
            WHEN @Numero = 195 THEN N'Pendiente'
            WHEN @Numero = 196 THEN N'Confirmado'
            WHEN @Numero = 197 THEN N'En preparación'
            WHEN @Numero = 198 THEN N'Listo'
            ELSE N'Entregado' END;

        INSERT @Pedidos
            (Numero, FechaPedido, IdCliente, Modalidad, Estado, Observaciones)
        SELECT
            @Numero,
            @FechaPedido,
            c.IdCliente,
            CASE @Numero % 3 WHEN 0 THEN N'Local' WHEN 1 THEN N'Para llevar' ELSE N'Delivery' END,
            @EstadoPedido,
            N'DEMO-COMERCIAL | Pedido histórico ' + @Consecutivo
                + N' | Datos ficticios; importes USD de Panamá.'
        FROM @Clientes AS c
        WHERE c.Numero = 1 + ((@Numero * 7) % 30);

        SET @Numero += 1;
    END;

    -- Dos líneas por pedido y una tercera cada cuatro: 450 detalles, con productos distintos.
    INSERT @Lineas
        (NumeroPedido, NumeroLinea, NumeroProducto, Cantidad, PrecioUnitario, Descuento, Observaciones)
    SELECT
        o.Numero, 1, p.Numero, 1 + (o.Numero % 3), p.Precio,
        CASE WHEN o.Numero % 10 = 0
            THEN CONVERT(DECIMAL(12,2), ROUND((1 + (o.Numero % 3)) * p.Precio * 0.10, 2))
            ELSE 0 END,
        N'DEMO-COMERCIAL | Pedido ' + RIGHT(N'000' + CONVERT(NVARCHAR(3), o.Numero), 3) + N' | Línea 1'
    FROM @Pedidos AS o
    JOIN @Productos AS p ON p.Numero = 1 + ((o.Numero - 1) % 35);

    INSERT @Lineas
        (NumeroPedido, NumeroLinea, NumeroProducto, Cantidad, PrecioUnitario, Descuento, Observaciones)
    SELECT
        o.Numero, 2, p.Numero, 1 + ((o.Numero / 2) % 2), p.Precio, 0,
        N'DEMO-COMERCIAL | Pedido ' + RIGHT(N'000' + CONVERT(NVARCHAR(3), o.Numero), 3) + N' | Línea 2'
    FROM @Pedidos AS o
    JOIN @Productos AS p ON p.Numero = 1 + (o.Numero % 35);

    INSERT @Lineas
        (NumeroPedido, NumeroLinea, NumeroProducto, Cantidad, PrecioUnitario, Descuento, Observaciones)
    SELECT
        o.Numero, 3, p.Numero, 1 + (o.Numero % 2), p.Precio, 0,
        N'DEMO-COMERCIAL | Pedido ' + RIGHT(N'000' + CONVERT(NVARCHAR(3), o.Numero), 3) + N' | Línea 3'
    FROM @Pedidos AS o
    JOIN @Productos AS p ON p.Numero = 1 + ((o.Numero + 1) % 35)
    WHERE o.Numero % 4 = 0;

    UPDATE o
    SET Subtotal = x.Subtotal, Descuento = x.Descuento
    FROM @Pedidos AS o
    JOIN
    (
        SELECT NumeroPedido,
            CONVERT(DECIMAL(12,2), SUM(Cantidad * PrecioUnitario)) AS Subtotal,
            CONVERT(DECIMAL(12,2), SUM(Descuento)) AS Descuento
        FROM @Lineas
        GROUP BY NumeroPedido
    ) AS x ON x.NumeroPedido = o.Numero;

    IF (SELECT COUNT(*) FROM @Pedidos) <> 200 OR (SELECT COUNT(*) FROM @Lineas) <> 450
        THROW 51510, N'La generación controlada no produjo 200 pedidos y 450 líneas.', 1;

    -- Apertura suficiente para ninguna reserva negativa. Los cancelados se devuelven y,
    -- al final de la primera carga, un Ajuste deja el stock normal, bajo o agotado previsto.
    DECLARE @FechaApertura DATETIME2;
    SELECT @FechaApertura = DATEADD(MINUTE, -1, MIN(FechaPedido)) FROM @Pedidos;

    DECLARE @NumeroProducto INT = 1;
    DECLARE @IdProducto INT;
    DECLARE @StockObjetivo INT;
    DECLARE @StockApertura INT;
    DECLARE @StockAnterior INT;
    DECLARE @Motivo NVARCHAR(250);

    WHILE @NumeroProducto <= 35
    BEGIN
        SELECT @IdProducto = IdProducto, @StockObjetivo = StockFinal
        FROM @Productos WHERE Numero = @NumeroProducto;

        SELECT @StockApertura = @StockObjetivo + COALESCE(SUM(Cantidad), 0)
        FROM @Lineas WHERE NumeroProducto = @NumeroProducto;

        SET @Motivo = N'DEMO-COMERCIAL | Apertura de inventario | Producto '
            + RIGHT(N'00' + CONVERT(NVARCHAR(2), @NumeroProducto), 2);

        IF NOT EXISTS (SELECT 1 FROM dbo.MovimientoInventario WHERE Motivo = @Motivo)
        BEGIN
            SELECT @StockAnterior = Stock
            FROM dbo.Producto WITH (UPDLOCK, HOLDLOCK)
            WHERE IdProducto = @IdProducto;

            UPDATE dbo.Producto SET Stock = Stock + @StockApertura WHERE IdProducto = @IdProducto;

            INSERT dbo.MovimientoInventario
                (IdProducto, IdUsuario, TipoMovimiento, Cantidad, StockAnterior, StockNuevo,
                 Motivo, FechaMovimiento)
            VALUES
                (@IdProducto, @IdUsuarioDemo, N'Entrada', @StockApertura, @StockAnterior,
                 @StockAnterior + @StockApertura, @Motivo, @FechaApertura);
        END;

        SET @NumeroProducto += 1;
    END;

    DECLARE @IdPedido INT;
    DECLARE @ObservacionesPedido NVARCHAR(500);
    DECLARE @SubtotalPedido DECIMAL(12,2);
    DECLARE @DescuentoPedido DECIMAL(12,2);
    DECLARE @ModalidadPedido NVARCHAR(20);
    DECLARE @IdClientePedido INT;
    DECLARE @PedidosNuevos INT = 0;
    DECLARE @CantidadLineas INT;
    DECLARE @MetodoPago NVARCHAR(20);
    DECLARE @EstadoPago NVARCHAR(20);

    DECLARE @Reservas TABLE (IdProducto INT PRIMARY KEY, Anterior INT, Nuevo INT);
    DECLARE @Devueltos TABLE (IdProducto INT PRIMARY KEY, Anterior INT, Nuevo INT);

    SET @Numero = 1;
    WHILE @Numero <= 200
    BEGIN
        SELECT
            @FechaPedido = FechaPedido,
            @EstadoPedido = Estado,
            @ObservacionesPedido = Observaciones,
            @SubtotalPedido = Subtotal,
            @DescuentoPedido = Descuento,
            @ModalidadPedido = Modalidad,
            @IdClientePedido = IdCliente
        FROM @Pedidos WHERE Numero = @Numero;

        SELECT @IdPedido = IdPedido FROM dbo.Pedido WHERE Observaciones = @ObservacionesPedido;

        IF @IdPedido IS NULL
        BEGIN
            INSERT dbo.Pedido
                (IdCliente, IdUsuario, FechaPedido, Modalidad, Estado, Subtotal, Descuento, Observaciones)
            VALUES
                (@IdClientePedido, @IdUsuarioDemo, @FechaPedido, @ModalidadPedido, @EstadoPedido,
                 @SubtotalPedido, @DescuentoPedido, @ObservacionesPedido);
            SET @IdPedido = CONVERT(INT, SCOPE_IDENTITY());
            SET @PedidosNuevos += 1;

            INSERT dbo.DetallePedido
                (IdPedido, IdProducto, Cantidad, PrecioUnitario, Descuento, Observaciones)
            SELECT @IdPedido, p.IdProducto, l.Cantidad, l.PrecioUnitario, l.Descuento, l.Observaciones
            FROM @Lineas AS l
            JOIN @Productos AS p ON p.Numero = l.NumeroProducto
            WHERE l.NumeroPedido = @Numero;

            SELECT @CantidadLineas = COUNT(*) FROM @Lineas WHERE NumeroPedido = @Numero;
            DELETE @Reservas;

            UPDATE p SET Stock = p.Stock - l.Cantidad
            OUTPUT inserted.IdProducto, deleted.Stock, inserted.Stock INTO @Reservas
            FROM dbo.Producto AS p WITH (UPDLOCK, HOLDLOCK)
            JOIN @Lineas AS l ON l.NumeroPedido = @Numero
            JOIN @Productos AS d ON d.Numero = l.NumeroProducto AND d.IdProducto = p.IdProducto;

            IF @@ROWCOUNT <> @CantidadLineas OR EXISTS (SELECT 1 FROM @Reservas WHERE Nuevo < 0)
                THROW 51511, N'La reserva histórica no pudo mantener un stock válido.', 1;

            INSERT dbo.MovimientoInventario
                (IdProducto, IdUsuario, IdPedido, TipoMovimiento, Cantidad,
                 StockAnterior, StockNuevo, Motivo, FechaMovimiento)
            SELECT r.IdProducto, @IdUsuarioDemo, @IdPedido, N'Salida', r.Anterior - r.Nuevo,
                r.Anterior, r.Nuevo,
                N'DEMO-COMERCIAL | Reserva de pedido ' + RIGHT(N'000' + CONVERT(NVARCHAR(3), @Numero), 3),
                @FechaPedido
            FROM @Reservas AS r;

            IF @EstadoPedido = N'Cancelado'
            BEGIN
                DELETE @Devueltos;

                UPDATE p SET Stock = p.Stock + l.Cantidad
                OUTPUT inserted.IdProducto, deleted.Stock, inserted.Stock INTO @Devueltos
                FROM dbo.Producto AS p WITH (UPDLOCK, HOLDLOCK)
                JOIN @Lineas AS l ON l.NumeroPedido = @Numero
                JOIN @Productos AS d ON d.Numero = l.NumeroProducto AND d.IdProducto = p.IdProducto;

                IF @@ROWCOUNT <> @CantidadLineas
                    THROW 51512, N'La devolución histórica no cubrió todas las líneas.', 1;

                INSERT dbo.MovimientoInventario
                    (IdProducto, IdUsuario, IdPedido, TipoMovimiento, Cantidad,
                     StockAnterior, StockNuevo, Motivo, FechaMovimiento)
                SELECT d.IdProducto, @IdUsuarioDemo, @IdPedido, N'Devolucion', d.Nuevo - d.Anterior,
                    d.Anterior, d.Nuevo,
                    N'DEMO-COMERCIAL | Devolución por cancelación de pedido '
                        + RIGHT(N'000' + CONVERT(NVARCHAR(3), @Numero), 3),
                    DATEADD(MINUTE, 10, @FechaPedido)
                FROM @Devueltos AS d;
            END;

            SET @MetodoPago = CASE @Numero % 4
                WHEN 0 THEN N'Efectivo' WHEN 1 THEN N'Tarjeta'
                WHEN 2 THEN N'Yappy' ELSE N'Transferencia' END;
            SET @EstadoPago = CASE
                WHEN @EstadoPedido = N'Cancelado' THEN N'Anulado'
                WHEN @EstadoPedido = N'Pendiente' THEN N'Pendiente'
                ELSE N'Confirmado' END;

            -- Los once cancelados solo tienen pagos Anulado: nunca computan como cobro válido.
            INSERT dbo.Pago
                (IdPedido, FechaPago, FechaConfirmacion, MetodoPago, Monto, Referencia, Estado)
            VALUES
                (@IdPedido, DATEADD(MINUTE, 7, @FechaPedido),
                 CASE WHEN @EstadoPago = N'Confirmado' THEN DATEADD(MINUTE, 8, @FechaPedido) ELSE NULL END,
                 @MetodoPago, @SubtotalPedido - @DescuentoPedido,
                 N'DEMO-COMERCIAL-P' + RIGHT(N'0000' + CONVERT(NVARCHAR(4), @Numero), 4), @EstadoPago);

            INSERT dbo.HistorialPedido
                (IdPedido, IdUsuario, EstadoAnterior, EstadoNuevo, Observaciones, FechaCambio)
            VALUES
                (@IdPedido, @IdUsuarioDemo, NULL, N'Pendiente',
                 N'DEMO-COMERCIAL | Registro histórico ficticio.', @FechaPedido);

            IF @EstadoPedido = N'Cancelado'
                INSERT dbo.HistorialPedido
                    (IdPedido, IdUsuario, EstadoAnterior, EstadoNuevo, Observaciones, FechaCambio)
                VALUES
                    (@IdPedido, @IdUsuarioDemo, N'Pendiente', N'Cancelado',
                     N'DEMO-COMERCIAL | Cancelación ficticia y pago anulado.', DATEADD(MINUTE, 10, @FechaPedido));
            ELSE
            BEGIN
                IF @EstadoPedido IN (N'Confirmado', N'En preparación', N'Listo', N'Entregado')
                    INSERT dbo.HistorialPedido
                        (IdPedido, IdUsuario, EstadoAnterior, EstadoNuevo, Observaciones, FechaCambio)
                    VALUES
                        (@IdPedido, @IdUsuarioDemo, N'Pendiente', N'Confirmado',
                         N'DEMO-COMERCIAL | Confirmación ficticia.', DATEADD(MINUTE, 2, @FechaPedido));
                IF @EstadoPedido IN (N'En preparación', N'Listo', N'Entregado')
                    INSERT dbo.HistorialPedido
                        (IdPedido, IdUsuario, EstadoAnterior, EstadoNuevo, Observaciones, FechaCambio)
                    VALUES
                        (@IdPedido, @IdUsuarioDemo, N'Confirmado', N'En preparación',
                         N'DEMO-COMERCIAL | Preparación ficticia.', DATEADD(MINUTE, 4, @FechaPedido));
                IF @EstadoPedido IN (N'Listo', N'Entregado')
                    INSERT dbo.HistorialPedido
                        (IdPedido, IdUsuario, EstadoAnterior, EstadoNuevo, Observaciones, FechaCambio)
                    VALUES
                        (@IdPedido, @IdUsuarioDemo, N'En preparación', N'Listo',
                         N'DEMO-COMERCIAL | Pedido listo ficticio.', DATEADD(MINUTE, 6, @FechaPedido));
                IF @EstadoPedido = N'Entregado'
                    INSERT dbo.HistorialPedido
                        (IdPedido, IdUsuario, EstadoAnterior, EstadoNuevo, Observaciones, FechaCambio)
                    VALUES
                        (@IdPedido, @IdUsuarioDemo, N'Listo', N'Entregado',
                         N'DEMO-COMERCIAL | Entrega ficticia.', DATEADD(MINUTE, 9, @FechaPedido));
            END;
        END;

        UPDATE @Pedidos SET IdPedido = @IdPedido WHERE Numero = @Numero;
        SET @IdPedido = NULL;
        SET @Numero += 1;
    END;

    -- En una repetición completa no se repone ni se ajusta stock, preservando operaciones posteriores.
    IF @PedidosNuevos > 0
    BEGIN
        SET @NumeroProducto = 1;
        WHILE @NumeroProducto <= 35
        BEGIN
            SELECT @IdProducto = IdProducto, @StockObjetivo = StockFinal
            FROM @Productos WHERE Numero = @NumeroProducto;
            SELECT @StockAnterior = Stock FROM dbo.Producto WITH (UPDLOCK, HOLDLOCK)
            WHERE IdProducto = @IdProducto;

            IF @StockAnterior <> @StockObjetivo
            BEGIN
                UPDATE dbo.Producto SET Stock = @StockObjetivo WHERE IdProducto = @IdProducto;
                INSERT dbo.MovimientoInventario
                    (IdProducto, IdUsuario, TipoMovimiento, Cantidad, StockAnterior, StockNuevo,
                     Motivo, FechaMovimiento)
                VALUES
                    (@IdProducto, @IdUsuarioDemo, N'Ajuste', ABS(@StockObjetivo - @StockAnterior),
                     @StockAnterior, @StockObjetivo,
                     N'DEMO-COMERCIAL | Existencia final controlada | Producto '
                         + RIGHT(N'00' + CONVERT(NVARCHAR(2), @NumeroProducto), 2), @Ahora);
            END;
            SET @NumeroProducto += 1;
        END;
    END;

    INSERT dbo.Promocion
        (IdProducto, Nombre, Descripcion, PorcentajeDescuento, FechaInicio, FechaFin, Activo)
    SELECT p.IdProducto, d.Nombre, d.Descripcion, d.PorcentajeDescuento,
        d.FechaInicio, d.FechaFin, d.Activo
    FROM @Promociones AS d
    JOIN @Productos AS p ON p.Numero = d.NumeroProducto
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Promocion AS x WHERE x.Nombre = d.Nombre);

    INSERT dbo.MetaVenta
        (IdUsuario, Nombre, TipoMeta, MontoObjetivo, FechaInicio, FechaFin, Activo, FechaRegistro)
    SELECT @IdUsuarioDemo, d.Nombre, d.TipoMeta, d.MontoObjetivo,
        d.FechaInicio, d.FechaFin, 1, @Ahora
    FROM @Metas AS d
    WHERE NOT EXISTS (SELECT 1 FROM dbo.MetaVenta AS x WHERE x.Nombre = d.Nombre);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

-- VALIDACIONES DE SOLO LECTURA -------------------------------------------------
-- En la primera carga se esperan 7, 35, 30, 200, 450, 200, 5 y 4 filas propias.
-- No se eliminan otras categorías ni otros datos que ya existieran en la base.
SELECT N'Categorías del escenario' AS Elemento, COUNT(DISTINCT c.IdCategoria) AS Cantidad
FROM dbo.Categoria AS c JOIN @Categorias AS d ON d.Nombre = c.Nombre
UNION ALL
SELECT N'Productos del escenario', COUNT(*)
FROM dbo.Producto AS p JOIN @Productos AS d ON d.Codigo = p.Codigo
UNION ALL
SELECT N'Clientes del escenario', COUNT(DISTINCT c.Correo)
FROM dbo.Cliente AS c JOIN @Clientes AS d ON d.Correo = c.Correo
UNION ALL
SELECT N'Pedidos del escenario', COUNT(*)
FROM dbo.Pedido AS p JOIN @Pedidos AS d ON d.Observaciones = p.Observaciones
UNION ALL
SELECT N'Detalles del escenario', COUNT(*)
FROM dbo.DetallePedido AS x
JOIN dbo.Pedido AS p ON p.IdPedido = x.IdPedido
JOIN @Pedidos AS d ON d.Observaciones = p.Observaciones
UNION ALL
SELECT N'Pagos del escenario', COUNT(*)
FROM dbo.Pago AS p
WHERE p.Referencia LIKE N'DEMO-COMERCIAL-P%'
UNION ALL
SELECT N'Promociones del escenario', COUNT(*)
FROM dbo.Promocion AS p JOIN @Promociones AS d ON d.Nombre = p.Nombre
UNION ALL
SELECT N'Metas del escenario', COUNT(*)
FROM dbo.MetaVenta AS m JOIN @Metas AS d ON d.Nombre = m.Nombre;

SELECT
    CASE WHEN p.Stock = 0 THEN N'Agotado'
         WHEN p.Stock <= p.StockMinimo THEN N'Stock bajo'
         ELSE N'Stock normal' END AS EstadoInventario,
    COUNT(*) AS Productos
FROM dbo.Producto AS p
JOIN @Productos AS d ON d.Codigo = p.Codigo
GROUP BY CASE WHEN p.Stock = 0 THEN N'Agotado'
              WHEN p.Stock <= p.StockMinimo THEN N'Stock bajo'
              ELSE N'Stock normal' END;

SELECT p.Estado, COUNT(*) AS Pedidos
FROM dbo.Pedido AS p
JOIN @Pedidos AS d ON d.Observaciones = p.Observaciones
GROUP BY p.Estado;

SELECT
    MIN(p.FechaPedido) AS PrimerPedidoUtc,
    MAX(p.FechaPedido) AS UltimoPedidoUtc,
    DATEDIFF(DAY, MIN(p.FechaPedido), MAX(p.FechaPedido)) + 1 AS DiasCalendario,
    SUM(CASE WHEN p.FechaPedido >= DATEADD(DAY, -90, @Ahora) AND p.FechaPedido < @Ahora
        THEN 1 ELSE 0 END) AS PedidosEnVentanaDeCarga
FROM dbo.Pedido AS p
JOIN @Pedidos AS d ON d.Observaciones = p.Observaciones;

-- Todas las métricas de incoherencia deben ser cero inmediatamente después de la primera carga.
SELECT
(
    SELECT COUNT(*)
    FROM dbo.Pedido AS p
    JOIN @Pedidos AS d ON d.Observaciones = p.Observaciones
    CROSS APPLY
    (
        SELECT COALESCE(SUM(x.Subtotal), 0) AS Subtotal,
            COALESCE(SUM(x.Descuento), 0) AS Descuento
        FROM dbo.DetallePedido AS x WHERE x.IdPedido = p.IdPedido
    ) AS x
    WHERE p.Subtotal <> x.Subtotal OR p.Descuento <> x.Descuento
) AS PedidosConTotalesIncoherentes,
(
    SELECT COUNT(*)
    FROM dbo.Pago AS x
    JOIN dbo.Pedido AS p ON p.IdPedido = x.IdPedido
    JOIN @Pedidos AS d ON d.Observaciones = p.Observaciones
    WHERE p.Estado = N'Cancelado' AND x.Estado = N'Confirmado'
) AS PagosValidosEnCancelados,
(
    SELECT COUNT(*)
    FROM dbo.Pedido AS p
    JOIN @Pedidos AS d ON d.Observaciones = p.Observaciones
    CROSS APPLY
    (
        SELECT COALESCE(SUM(x.Monto), 0) AS Cobrado
        FROM dbo.Pago AS x
        WHERE x.IdPedido = p.IdPedido AND x.Estado = N'Confirmado'
    ) AS x
    WHERE p.Estado = N'Entregado' AND p.Total <> x.Cobrado
) AS EntregadosSinCobroExacto,
(
    SELECT COUNT(*)
    FROM
    (
        SELECT p.IdPedido
        FROM dbo.Pedido AS p
        JOIN @Pedidos AS d ON d.Observaciones = p.Observaciones
        JOIN dbo.Pago AS x ON x.IdPedido = p.IdPedido AND x.Estado <> N'Anulado'
        GROUP BY p.IdPedido, p.Total
        HAVING SUM(x.Monto) > p.Total
    ) AS excedidos
) AS PedidosConPagosExcedidos,
(
    SELECT COUNT(*)
    FROM
    (
        SELECT x.IdPedido, x.IdProducto
        FROM dbo.DetallePedido AS x
        JOIN dbo.Pedido AS p ON p.IdPedido = x.IdPedido
        JOIN @Pedidos AS d ON d.Observaciones = p.Observaciones
        GROUP BY x.IdPedido, x.IdProducto
        HAVING SUM(x.Cantidad) <> COALESCE
        ((
            SELECT SUM(m.Cantidad)
            FROM dbo.MovimientoInventario AS m
            WHERE m.IdPedido = x.IdPedido AND m.IdProducto = x.IdProducto
                AND m.TipoMovimiento = N'Salida'
        ), 0)
    ) AS reservas
) AS DetallesConReservaIncoherente,
(
    SELECT COUNT(*)
    FROM
    (
        SELECT x.IdPedido, x.IdProducto
        FROM dbo.DetallePedido AS x
        JOIN dbo.Pedido AS p ON p.IdPedido = x.IdPedido
        JOIN @Pedidos AS d ON d.Observaciones = p.Observaciones
        WHERE p.Estado = N'Cancelado'
        GROUP BY x.IdPedido, x.IdProducto
        HAVING SUM(x.Cantidad) <> COALESCE
        ((
            SELECT SUM(m.Cantidad)
            FROM dbo.MovimientoInventario AS m
            WHERE m.IdPedido = x.IdPedido AND m.IdProducto = x.IdProducto
                AND m.TipoMovimiento = N'Devolucion'
        ), 0)
    ) AS devoluciones
) AS CanceladosConDevolucionIncoherente,
(
    SELECT COUNT(*)
    FROM dbo.Producto AS p
    JOIN @Productos AS d ON d.Codigo = p.Codigo
    WHERE NULLIF(TRIM(p.Imagen), N'') IS NULL
) AS ProductosSinImagenAsociada;

SELECT TipoMovimiento, COUNT(*) AS Movimientos, SUM(Cantidad) AS Unidades
FROM dbo.MovimientoInventario
WHERE Motivo LIKE N'DEMO-COMERCIAL | %'
GROUP BY TipoMovimiento
ORDER BY TipoMovimiento;
