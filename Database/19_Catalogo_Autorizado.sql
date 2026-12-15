-- Propuesta incremental del catálogo autorizado. Ejecutar en Azure solo con autorización.
:ON ERROR EXIT
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF DB_NAME() NOT IN (N'BurgerBite_Dev',N'BurgerBite_Demo') OR COL_LENGTH(N'dbo.Producto',N'Imagen') IS NULL
    THROW 51520, N'Comprueba la base y el contrato Imagen del producto.', 1;
BEGIN TRANSACTION;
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
IF EXISTS (SELECT 1 FROM dbo.Producto p WITH (UPDLOCK,HOLDLOCK)
    JOIN @Catalogo a ON a.Codigo=p.Codigo WHERE p.Nombre<>a.Producto)
    THROW 51521, N'Hay códigos comerciales ocupados. Revisa las colisiones antes de continuar.', 1;

INSERT dbo.Categoria (Nombre,Descripcion)
SELECT a.Categoria,N'Catálogo autorizado BurdaBite'
FROM (SELECT DISTINCT Categoria FROM @Catalogo) a
WHERE NOT EXISTS (SELECT 1 FROM dbo.Categoria c WITH (UPDLOCK,HOLDLOCK) WHERE c.Nombre=a.Categoria);

-- Las altas empiezan agotadas. El titular registra la existencia real por el flujo de inventario.
INSERT dbo.Producto (IdCategoria,Codigo,Nombre,Descripcion,Precio,Stock,StockMinimo,Imagen)
SELECT c.IdCategoria,a.Codigo,a.Producto,a.Descripcion,a.Precio,0,5,a.Imagen
FROM @Catalogo a JOIN dbo.Categoria c ON c.Nombre=a.Categoria
WHERE NOT EXISTS (SELECT 1 FROM dbo.Producto p WITH (UPDLOCK,HOLDLOCK) WHERE p.Codigo=a.Codigo);
DECLARE @Altas int=@@ROWCOUNT;

-- Solo se retiran coincidencias del catálogo provisional confirmado en SSMS.
UPDATE p SET Activo=0
FROM dbo.Producto p
JOIN (VALUES
 (N'ADI001',N'Papas fritas'),(N'ADI002',N'Bacon adicional'),(N'ADI003',N'Queso adicional'),
 (N'BEB001',N'Coca-Cola'),(N'BEB002',N'Sprite'),(N'BEB003',N'Agua embotellada'),(N'BEB004',N'Nestea'),
 (N'COM001',N'Combo Burger Bite'),(N'COM002',N'Combo Pepito'),(N'COM003',N'Combo para dos'),
 (N'HAM001',N'Hamburguesa clasica'),(N'HAM002',N'Hamburguesa especial'),(N'HAM003',N'Doble Burger Bite'),
 (N'HAM004',N'Hamburguesa de pollo'),(N'PEP001',N'Pepito de carne'),(N'PEP002',N'Pepito de pollo'),
 (N'PEP003',N'Pepito mixto'),(N'PER001',N'Perro caliente clasico'),(N'PER002',N'Perro caliente especial'),
 (N'PER003',N'Perro caliente gigante'),(N'SAL001',N'Salchipapa clasica'),(N'SAL002',N'Salchipapa especial'),
 (N'SAL003',N'Salchipapa familiar')) anterior(Codigo,Nombre)
 ON p.Codigo=anterior.Codigo AND p.Nombre=anterior.Nombre
WHERE p.Activo=1;
DECLARE @Retirados int=@@ROWCOUNT;
COMMIT;
SELECT @Altas Altas, @Retirados ProvisionalesDesactivados,
 (SELECT COUNT(*) FROM dbo.Producto) TotalProductos,
 (SELECT COUNT(*) FROM dbo.Pedido) PedidosConservados;
GO
