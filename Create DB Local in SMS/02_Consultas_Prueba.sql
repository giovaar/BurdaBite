/*
    BURDABITE - CONSULTAS DE EXPLORACIÓN Y PRUEBA
    Todas las consultas de este archivo son de solo lectura.
*/
USE [BurgerBite_Demo];
GO
IF CONVERT(INT, SERVERPROPERTY('EngineEdition')) IN (5, 8)
    THROW 50800, N'Este archivo es exclusivo de SQL Server local.', 1;
IF DB_NAME() <> N'BurgerBite_Demo'
    THROW 50800, N'Conéctate a BurgerBite_Demo.', 1;
GO
SET NOCOUNT ON;

-- 1. Categorías y cantidad de productos.
SELECT c.IdCategoria, c.Nombre AS Categoria, COUNT(p.IdProducto) AS Productos,
       SUM(CASE WHEN p.Stock > 0 AND p.Activo = 1 THEN 1 ELSE 0 END) AS Disponibles,
       SUM(CASE WHEN p.Stock = 0 AND p.Activo = 1 THEN 1 ELSE 0 END) AS Agotados
FROM dbo.Categoria AS c
LEFT JOIN dbo.Producto AS p ON p.IdCategoria = c.IdCategoria
GROUP BY c.IdCategoria, c.Nombre
ORDER BY c.Nombre;

-- 2. Catálogo completo y disponibilidad.
SELECT p.IdProducto, p.Codigo, p.Nombre, c.Nombre AS Categoria, p.Precio,
       p.Stock, p.StockMinimo, p.Activo,
       CASE WHEN p.Activo = 0 THEN N'Deshabilitado'
            WHEN p.Stock = 0 THEN N'Agotado'
            ELSE N'Disponible' END AS Disponibilidad
FROM dbo.Producto AS p
JOIN dbo.Categoria AS c ON c.IdCategoria = p.IdCategoria
ORDER BY c.Nombre, p.Nombre;

-- 3. Clientes ficticios.
SELECT IdCliente, Nombre, Telefono, Correo,
       CASE WHEN Activo = 1 THEN N'Activo' ELSE N'Inactivo' END AS Estado
FROM dbo.Cliente
ORDER BY Nombre;

-- 4. Pedidos, cliente y pago acumulado.
SELECT p.IdPedido, p.FechaPedido, COALESCE(c.Nombre, N'Consumidor final') AS Cliente,
       p.Modalidad, p.Estado, p.Subtotal, p.Descuento, p.Total,
       COALESCE(SUM(CASE WHEN pa.Estado = N'Confirmado' THEN pa.Monto ELSE 0 END), 0) AS Cobrado
FROM dbo.Pedido AS p
LEFT JOIN dbo.Cliente AS c ON c.IdCliente = p.IdCliente
LEFT JOIN dbo.Pago AS pa ON pa.IdPedido = p.IdPedido
GROUP BY p.IdPedido, p.FechaPedido, c.Nombre, p.Modalidad, p.Estado, p.Subtotal, p.Descuento, p.Total
ORDER BY p.IdPedido DESC;

-- 5. Detalle de cada pedido.
SELECT p.IdPedido, p.Estado, pr.Nombre AS Producto, d.Cantidad,
       d.PrecioUnitario, d.Descuento, d.Subtotal
FROM dbo.DetallePedido AS d
JOIN dbo.Pedido AS p ON p.IdPedido = d.IdPedido
JOIN dbo.Producto AS pr ON pr.IdProducto = d.IdProducto
ORDER BY p.IdPedido DESC, d.IdDetalle;

-- 6. Pagos e historial de estados.
SELECT IdPago, IdPedido, FechaPago, MetodoPago, Monto, Referencia, Estado, FechaConfirmacion
FROM dbo.Pago
ORDER BY IdPago DESC;

SELECT IdPedido, EstadoAnterior, EstadoNuevo, FechaCambio, Observaciones
FROM dbo.HistorialPedido
ORDER BY IdHistorial DESC;

-- 7. Inventario y movimientos.
SELECT p.Codigo, p.Nombre, p.Stock,
       m.TipoMovimiento, m.Cantidad, m.StockAnterior, m.StockNuevo, m.Motivo, m.FechaMovimiento
FROM dbo.MovimientoInventario AS m
JOIN dbo.Producto AS p ON p.IdProducto = m.IdProducto
ORDER BY m.IdMovimiento DESC;

-- 8. Comprobar el contrato del menú público.
EXEC dbo.sp_BurgerBite_Menu;

-- 9. Estadísticas por producto del último mes.
DECLARE @Desde DATE = DATEADD(DAY, -30, CONVERT(DATE, GETDATE()));
DECLARE @Hasta DATE = CONVERT(DATE, GETDATE());
EXEC dbo.sp_EstadisticasProductos @FechaInicio = @Desde, @FechaFin = @Hasta;
GO
