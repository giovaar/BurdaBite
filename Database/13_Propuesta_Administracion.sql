:ON ERROR EXIT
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
