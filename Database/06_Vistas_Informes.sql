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
