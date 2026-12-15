:ON ERROR EXIT
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

-- Verificar la base de datos correcta
IF CONVERT(INT, SERVERPROPERTY('EngineEdition')) IN (5, 8) OR DB_NAME() NOT LIKE N'BurgerBite[_]Demo%'
    THROW 50001, 'Base de datos incorrecta.', 1;

-- Consultar resumen de objetos
SELECT
    DB_NAME() AS BaseDatos,

    (SELECT COUNT(*)
     FROM sys.tables) AS Tablas,

    (SELECT COUNT(*)
     FROM sys.views) AS Vistas,

    (SELECT COUNT(*)
     FROM sys.procedures) AS Procedimientos,

    (SELECT COUNT(*)
     FROM sys.foreign_keys) AS Relaciones,

    (SELECT COUNT(*)
     FROM sys.check_constraints) AS Restricciones,

    (SELECT COUNT(*)
     FROM sys.table_types) AS TiposTabla,

    (SELECT COUNT(*)
     FROM sys.database_principals
     WHERE name LIKE 'rol_burgerbite%') AS Roles;

-- Verificar registros de demostracion
SELECT N'Categorias' AS Tabla, COUNT(*) AS Registros
FROM dbo.Categoria

UNION ALL
SELECT N'Productos', COUNT(*) FROM dbo.Producto

UNION ALL
SELECT N'Clientes', COUNT(*) FROM dbo.Cliente

UNION ALL
SELECT N'Pedidos', COUNT(*) FROM dbo.Pedido

UNION ALL
SELECT N'Detalles', COUNT(*) FROM dbo.DetallePedido

UNION ALL
SELECT N'Pagos', COUNT(*) FROM dbo.Pago

UNION ALL
SELECT N'Promociones', COUNT(*) FROM dbo.Promocion

UNION ALL
SELECT N'Historial', COUNT(*) FROM dbo.HistorialPedido

UNION ALL
SELECT N'Inventario', COUNT(*) FROM dbo.MovimientoInventario;

-- Verificar integridad de restricciones
DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;









GO
-- Probar ciclo completo de un pedido
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @IdProducto INT;
    DECLARE @IdPedido INT;
    DECLARE @IdPago INT;
    DECLARE @StockInicial INT;
    DECLARE @StockFinal INT;
    DECLARE @Total DECIMAL(12,2);

    DECLARE @Carrito dbo.TipoDetallePedido;

    DECLARE @Resultado TABLE (
        IdPedido INT,
        Subtotal DECIMAL(12,2),
        Descuento DECIMAL(12,2),
        Total DECIMAL(12,2),
        Estado NVARCHAR(20)
    );

    DECLARE @ResultadoPago TABLE (IdPago INT, IdPedido INT, MetodoPago NVARCHAR(20), Monto DECIMAL(12,2), Estado NVARCHAR(20));

    -- Seleccionar producto disponible
    SELECT TOP 1
        @IdProducto = p.IdProducto,
        @StockInicial = p.Stock
    FROM dbo.Producto AS p
    INNER JOIN dbo.Categoria AS c
        ON p.IdCategoria = c.IdCategoria
    WHERE p.Stock >= 2
      AND p.Activo = 1
      AND c.Activo = 1
      AND NOT EXISTS (
          SELECT 1
          FROM dbo.Promocion AS pr
          WHERE pr.IdProducto = p.IdProducto
            AND pr.Activo = 1
            AND SYSUTCDATETIME() >= pr.FechaInicio
            AND SYSUTCDATETIME() < pr.FechaFin
            AND pr.PorcentajeDescuento = 100
      )
    ORDER BY p.IdProducto;

    IF @IdProducto IS NULL
        THROW 50401, 'No hay productos disponibles.', 1;

    -- Preparar carrito
    INSERT INTO @Carrito
    VALUES (@IdProducto, 2, N'Prueba integral');

    -- Registrar pedido
    INSERT INTO @Resultado
    EXEC dbo.sp_Pedido_Registrar
        @Modalidad = N'Local',
        @Detalles = @Carrito;

    SELECT
        @IdPedido = IdPedido,
        @Total = Total
    FROM @Resultado;

    -- Verificar descuento de inventario
    SELECT @StockFinal = Stock
    FROM dbo.Producto
    WHERE IdProducto = @IdProducto;

    IF @StockFinal <> @StockInicial - 2
        THROW 50402, 'Error de inventario.', 1;

    PRINT 'PRUEBA 1: Registro de pedido correcto.';
    PRINT 'PRUEBA 2: Descuento de inventario correcto.';

    -- Registrar pago
    INSERT INTO @ResultadoPago
    EXEC dbo.sp_Pago_Registrar
        @IdPedido = @IdPedido,
        @MetodoPago = N'Efectivo',
        @Monto = @Total;

    SELECT @IdPago = IdPago
    FROM @ResultadoPago;

    -- Confirmar pago
    EXEC dbo.sp_Pago_Estado
        @IdPago = @IdPago,
        @EstadoNuevo = N'Confirmado';

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Pago
        WHERE IdPago = @IdPago
          AND Estado = N'Confirmado'
          AND Monto = @Total
    )
        THROW 50403, 'Error de confirmacion del pago.', 1;

    PRINT 'PRUEBA 3: Pago confirmado correctamente.';

    -- Confirmar pedido
    EXEC dbo.sp_Pedido_CambiarEstado
        @IdPedido = @IdPedido,
        @IdUsuario = NULL,
        @EstadoNuevo = N'Confirmado';

    -- Enviar a cocina
    EXEC dbo.sp_Pedido_CambiarEstado
        @IdPedido = @IdPedido,
        @IdUsuario = NULL,
        @EstadoNuevo = N'En preparación';

    -- Marcar pedido listo
    EXEC dbo.sp_Pedido_CambiarEstado
        @IdPedido = @IdPedido,
        @IdUsuario = NULL,
        @EstadoNuevo = N'Listo';

    -- Entregar pedido
    EXEC dbo.sp_Pedido_CambiarEstado
        @IdPedido = @IdPedido,
        @IdUsuario = NULL,
        @EstadoNuevo = N'Entregado';

    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Pedido
        WHERE IdPedido = @IdPedido
          AND Estado = N'Entregado'
    )
        THROW 50404, 'Error de estado final.', 1;

    PRINT 'PRUEBA 4: Flujo de cocina correcto.';

    -- Verificar historial
    IF (
        SELECT COUNT(*)
        FROM dbo.HistorialPedido
        WHERE IdPedido = @IdPedido
    ) <> 5
        THROW 50405, 'Historial incompleto.', 1;

    PRINT 'PRUEBA 5: Historial correcto.';

    -- Consultar comprobante
    EXEC dbo.sp_ComprobantePedido
        @IdPedido = @IdPedido;

    -- Revertir datos de prueba
    ROLLBACK TRANSACTION;

    PRINT 'TODAS LAS PRUEBAS DEL PEDIDO SUPERADAS.';
    PRINT 'Los datos de prueba fueron revertidos.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;












GO
-- Probar cancelacion de pedido
SET XACT_ABORT ON;
SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @IdProducto INT;
    DECLARE @IdPedido INT;
    DECLARE @StockInicial INT;
    DECLARE @StockFinal INT;

    DECLARE @Carrito dbo.TipoDetallePedido;

    DECLARE @Resultado TABLE (
        IdPedido INT,
        Subtotal DECIMAL(12,2),
        Descuento DECIMAL(12,2),
        Total DECIMAL(12,2),
        Estado NVARCHAR(20)
    );

    -- Seleccionar producto
    SELECT TOP 1
        @IdProducto = p.IdProducto,
        @StockInicial = p.Stock
    FROM dbo.Producto AS p
    INNER JOIN dbo.Categoria AS c
        ON p.IdCategoria = c.IdCategoria
    WHERE p.Stock >= 3
      AND p.Activo = 1
      AND c.Activo = 1
    ORDER BY p.IdProducto;

    IF @IdProducto IS NULL
        THROW 50406, 'Producto no disponible.', 1;

    -- Crear pedido
    INSERT INTO @Carrito
    VALUES (@IdProducto, 3, NULL);

    INSERT INTO @Resultado
    EXEC dbo.sp_Pedido_Registrar
        @Modalidad = N'Para llevar',
        @Detalles = @Carrito;

    SELECT @IdPedido = IdPedido
    FROM @Resultado;

    -- Cancelar pedido
    EXEC dbo.sp_Pedido_Cancelar
        @IdPedido = @IdPedido,
        @IdUsuario = NULL,
        @Motivo = N'Prueba de cancelacion';

    -- Verificar devolucion de inventario
    SELECT @StockFinal = Stock
    FROM dbo.Producto
    WHERE IdProducto = @IdProducto;

    IF @StockInicial <> @StockFinal
        THROW 50407, 'Inventario no restaurado.', 1;

    -- Verificar estado cancelado
    IF NOT EXISTS (
        SELECT 1
        FROM dbo.Pedido
        WHERE IdPedido = @IdPedido
          AND Estado = N'Cancelado'
    )
        THROW 50408, 'Error al cancelar pedido.', 1;

    PRINT 'PRUEBA 6: Cancelacion correcta.';
    PRINT 'PRUEBA 7: Inventario restaurado.';

    ROLLBACK TRANSACTION;

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;















GO
-- Probar rechazo de carrito vacio
BEGIN TRY

    DECLARE @CarritoVacio dbo.TipoDetallePedido;

    EXEC dbo.sp_Pedido_Registrar
        @Modalidad = N'Local',
        @Detalles = @CarritoVacio;

    THROW 50999, 'FALLO: Se acepto carrito vacio.', 1;

END TRY
BEGIN CATCH

    IF ERROR_NUMBER() = 50510
        PRINT 'PRUEBA 8: Carrito vacio rechazado.';
    ELSE
        THROW;

END CATCH;
GO

-- Probar rechazo de existencias insuficientes
BEGIN TRY

    DECLARE @IdProducto INT;
    DECLARE @Cantidad INT;

    DECLARE @Carrito dbo.TipoDetallePedido;

    SELECT TOP 1
        @IdProducto = p.IdProducto,
        @Cantidad = p.Stock + 1
    FROM dbo.Producto AS p
    INNER JOIN dbo.Categoria AS c
        ON p.IdCategoria = c.IdCategoria
    WHERE p.Activo = 1
      AND c.Activo = 1;

    IF @IdProducto IS NULL
        THROW 50409, 'No hay productos para probar.', 1;

    INSERT INTO @Carrito
    VALUES (@IdProducto, @Cantidad, NULL);

    EXEC dbo.sp_Pedido_Registrar
        @Modalidad = N'Local',
        @Detalles = @Carrito;

    THROW 50999, 'FALLO: Se acepto stock insuficiente.', 1;

END TRY
BEGIN CATCH

    IF ERROR_NUMBER() = 50511
        PRINT 'PRUEBA 9: Stock insuficiente rechazado.';
    ELSE
        THROW;

END CATCH;
GO

-- Probar rechazo de precio negativo
BEGIN TRY

    EXEC dbo.sp_Producto_Registrar
        @IdCategoria = 1,
        @Codigo = N'PRUEBA-ERROR',
        @Nombre = N'Producto invalido',
        @Precio = -5;

    THROW 50999, 'FALLO: Se acepto precio negativo.', 1;

END TRY
BEGIN CATCH

    IF ERROR_NUMBER() = 547
        PRINT 'PRUEBA 10: Precio negativo rechazado.';
    ELSE
        THROW;

END CATCH;
GO

-- Probar rechazo de fechas incorrectas
BEGIN TRY

    EXEC dbo.sp_InformeVentas
        @FechaInicio = '2026-12-31',
        @FechaFin = '2026-01-01';

    THROW 50999, 'FALLO: Se aceptaron fechas invalidas.', 1;

END TRY
BEGIN CATCH

    IF ERROR_NUMBER() = 50601
        PRINT 'PRUEBA 11: Fechas invalidas rechazadas.';
    ELSE
        THROW;

END CATCH;
GO




-- Crear usuario temporal para probar permisos
CREATE USER burgerbite_prueba_cliente WITHOUT LOGIN;

ALTER ROLE rol_burgerbite_cliente
ADD MEMBER burgerbite_prueba_cliente;
GO

-- Verificar permisos del cliente
EXECUTE AS USER = 'burgerbite_prueba_cliente';

DECLARE @PermisosCorrectos BIT = CASE WHEN
    HAS_PERMS_BY_NAME('dbo.sp_BurgerBite_PedidoPublico', 'OBJECT', 'EXECUTE') = 1
    AND ISNULL(HAS_PERMS_BY_NAME('dbo.Usuario', 'OBJECT', 'SELECT'), 0) = 0
    AND ISNULL(HAS_PERMS_BY_NAME('dbo.sp_BurgerBite_Usuario_Verificador', 'OBJECT', 'EXECUTE'), 0) = 0
    AND ISNULL(HAS_PERMS_BY_NAME('dbo.sp_BurgerBite_Administracion', 'OBJECT', 'EXECUTE'), 0) = 0
    THEN 1 ELSE 0 END;

SELECT
    USER_NAME() AS Usuario,

    HAS_PERMS_BY_NAME(
        'dbo.vw_MenuDisponible',
        'OBJECT', 'SELECT'
    ) AS PuedeVerMenu,

    HAS_PERMS_BY_NAME(
        'dbo.sp_BurgerBite_PedidoPublico',
        'OBJECT', 'EXECUTE'
    ) AS PuedeCrearPedido,

    HAS_PERMS_BY_NAME(
        'dbo.Usuario',
        'OBJECT', 'SELECT'
    ) AS PuedeVerCredenciales,

    HAS_PERMS_BY_NAME(
        'dbo.sp_Dashboard',
        'OBJECT', 'EXECUTE'
    ) AS PuedeVerDashboard,

    HAS_PERMS_BY_NAME(
        'dbo.sp_Producto_Modificar',
        'OBJECT', 'EXECUTE'
    ) AS PuedeModificarProductos;

REVERT;

ALTER ROLE rol_burgerbite_cliente DROP MEMBER burgerbite_prueba_cliente;
DROP USER burgerbite_prueba_cliente;
IF @PermisosCorrectos = 0 THROW 50998, N'Permisos del cliente incorrectos.', 1;
GO

-- Confirmar que los reintentos públicos devuelven el mismo pedido y código.
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Solicitud UNIQUEIDENTIFIER = NEWID();
    DECLARE @Carrito dbo.TipoDetallePedido;
    INSERT @Carrito
    SELECT TOP (1) p.IdProducto, 1, NULL FROM dbo.Producto AS p
    JOIN dbo.Categoria AS c ON c.IdCategoria = p.IdCategoria
    WHERE p.Stock >= 2 AND p.Activo = 1 AND c.Activo = 1 ORDER BY p.IdProducto;
    DECLARE @Respuestas TABLE (IdPedido INT, FechaPedido DATETIME2, Estado NVARCHAR(20),
        Subtotal DECIMAL(12,2), Descuento DECIMAL(12,2), Token BINARY(32),
        Modalidad NVARCHAR(20), Observaciones NVARCHAR(500), MetodoPagoElegido NVARCHAR(20));
    INSERT @Respuestas EXEC dbo.sp_BurgerBite_PedidoPublico
        @Solicitud, N'Local', @Carrito, @Observaciones = N'Contenido original', @MetodoPagoElegido = N'Yappy';
    INSERT @Respuestas EXEC dbo.sp_BurgerBite_PedidoPublico
        @Solicitud, N'Para llevar', @Carrito, @Observaciones = N'Contenido cambiado', @MetodoPagoElegido = N'Tarjeta';
    IF (SELECT COUNT(*) FROM @Respuestas) <> 2
       OR (SELECT COUNT(*) FROM (SELECT DISTINCT IdPedido, Token FROM @Respuestas) AS r) <> 1
       OR EXISTS (SELECT 1 FROM @Respuestas
           WHERE Modalidad <> N'Local' OR Observaciones <> N'Contenido original' OR MetodoPagoElegido <> N'Yappy')
        THROW 50997, N'El reintento no conservó el pedido, token y contenido original.', 1;
    DECLARE @Token BINARY(32) = (SELECT TOP (1) Token FROM @Respuestas);
    DECLARE @Seguimiento TABLE (IdPedido INT, Estado NVARCHAR(20));
    INSERT @Seguimiento EXEC dbo.sp_BurgerBite_Seguimiento @Token;
    IF NOT EXISTS (SELECT 1 FROM @Seguimiento AS s JOIN @Respuestas AS r ON r.IdPedido = s.IdPedido)
        THROW 50996, N'El código no resolvió el pedido registrado.', 1;
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
























-- Definir periodo de consulta
DECLARE @FechaFin DATE =
    CONVERT(DATE, DATEADD(HOUR, -5, SYSUTCDATETIME()));

DECLARE @FechaInicio DATE =
    DATEADD(DAY, -30, @FechaFin);

-- Herramienta 1: Evolucion de ventas
EXEC dbo.sp_EvolucionVentas
    @FechaInicio, @FechaFin;

-- Herramienta 2: Informe para CSV
EXEC dbo.sp_InformeVentas
    @FechaInicio, @FechaFin;

-- Herramienta 3: Metas comerciales
EXEC dbo.sp_MetaVenta_Listar;

-- Herramienta 4: Estadisticas
EXEC dbo.sp_EstadisticasProductos
    @FechaInicio, @FechaFin;

EXEC dbo.sp_EstadisticasCategorias
    @FechaInicio, @FechaFin;

EXEC dbo.sp_EstadisticasModalidad
    @FechaInicio, @FechaFin;

-- Herramienta 5: Alertas
EXEC dbo.sp_Alertas_Listar;

-- Herramienta 6: Comprobante
DECLARE @IdPedido INT;

SELECT TOP 1 @IdPedido = IdPedido
FROM dbo.Pedido
WHERE Estado = N'Entregado'
ORDER BY IdPedido;

IF @IdPedido IS NOT NULL
    EXEC dbo.sp_ComprobantePedido @IdPedido;

-- Herramienta 7: Verificar procedimiento de importacion
SELECT name AS ProcedimientoImportacion
FROM sys.procedures
WHERE name = 'sp_Producto_ImportarCSV';

-- Consultar panel administrativo
EXEC dbo.sp_Dashboard;
