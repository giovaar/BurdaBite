-- Verificar la base de datos correcta
IF DB_NAME() <> N'BurgerBite_Dev' AND DB_NAME() NOT LIKE N'BurgerBite[_]Demo%'
    THROW 50001, 'Base de datos incorrecta.', 1;

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Crear tabla MovimientoInventario
    CREATE TABLE dbo.MovimientoInventario (
        IdMovimiento INT IDENTITY(1,1) PRIMARY KEY,
        IdProducto INT NOT NULL,
        IdUsuario INT NULL,
        IdPedido INT NULL,

        TipoMovimiento NVARCHAR(20) NOT NULL,
        Cantidad INT NOT NULL,
        StockAnterior INT NOT NULL,
        StockNuevo INT NOT NULL,

        Motivo NVARCHAR(250) NOT NULL,

        FechaMovimiento DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT FK_Movimiento_Producto
            FOREIGN KEY (IdProducto)
            REFERENCES dbo.Producto(IdProducto),

        CONSTRAINT FK_Movimiento_Usuario
            FOREIGN KEY (IdUsuario)
            REFERENCES dbo.Usuario(IdUsuario),

        CONSTRAINT FK_Movimiento_Pedido
            FOREIGN KEY (IdPedido)
            REFERENCES dbo.Pedido(IdPedido),

        CONSTRAINT CK_Movimiento_Tipo
            CHECK (TipoMovimiento IN (
                N'Entrada',
                N'Salida',
                N'Ajuste',
                N'Devolucion'
            )),

        CONSTRAINT CK_Movimiento_Cantidad
            CHECK (Cantidad > 0),

        CONSTRAINT CK_Movimiento_Stock
            CHECK (
                StockAnterior >= 0
                AND StockNuevo >= 0
            ),

        CONSTRAINT CK_Movimiento_Coherencia
            CHECK (
                (
                    TipoMovimiento IN (
                        N'Entrada', N'Devolucion'
                    )
                    AND StockNuevo - StockAnterior
                        = Cantidad
                )
                OR
                (
                    TipoMovimiento = N'Salida'
                    AND StockAnterior - StockNuevo
                        = Cantidad
                )
                OR
                (
                    TipoMovimiento = N'Ajuste'
                    AND ABS(StockNuevo - StockAnterior)
                        = Cantidad
                )
            )
    );

    -- Crear tabla HistorialPedido
    CREATE TABLE dbo.HistorialPedido (
        IdHistorial INT IDENTITY(1,1) PRIMARY KEY,
        IdPedido INT NOT NULL,
        IdUsuario INT NULL,

        EstadoAnterior NVARCHAR(20),
        EstadoNuevo NVARCHAR(20) NOT NULL,

        Observaciones NVARCHAR(250),

        FechaCambio DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT FK_Historial_Pedido
            FOREIGN KEY (IdPedido)
            REFERENCES dbo.Pedido(IdPedido),

        CONSTRAINT FK_Historial_Usuario
            FOREIGN KEY (IdUsuario)
            REFERENCES dbo.Usuario(IdUsuario),

        CONSTRAINT CK_Historial_EstadoAnterior
            CHECK (EstadoAnterior IN (
                N'Pendiente',
                N'Confirmado',
                N'En preparación',
                N'Listo',
                N'Entregado',
                N'Cancelado'
            )),

        CONSTRAINT CK_Historial_EstadoNuevo
            CHECK (EstadoNuevo IN (
                N'Pendiente',
                N'Confirmado',
                N'En preparación',
                N'Listo',
                N'Entregado',
                N'Cancelado'
            )),

        CONSTRAINT CK_Historial_Cambio
            CHECK (
                EstadoAnterior IS NULL
                OR EstadoAnterior <> EstadoNuevo
            )
    );

    -- Crear tabla MetaVenta
    CREATE TABLE dbo.MetaVenta (
        IdMeta INT IDENTITY(1,1) PRIMARY KEY,
        IdUsuario INT NOT NULL,

        Nombre NVARCHAR(100) NOT NULL,
        TipoMeta NVARCHAR(20) NOT NULL,

        MontoObjetivo DECIMAL(12,2) NOT NULL,

        FechaInicio DATE NOT NULL,
        FechaFin DATE NOT NULL,

        Activo BIT NOT NULL DEFAULT 1,

        FechaRegistro DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT FK_MetaVenta_Usuario
            FOREIGN KEY (IdUsuario)
            REFERENCES dbo.Usuario(IdUsuario),

        CONSTRAINT CK_MetaVenta_Tipo
            CHECK (TipoMeta IN (
                N'Diaria',
                N'Semanal',
                N'Mensual',
                N'Personalizada'
            )),

        CONSTRAINT CK_MetaVenta_Monto
            CHECK (MontoObjetivo > 0),

        CONSTRAINT CK_MetaVenta_Fechas
            CHECK (FechaFin >= FechaInicio)
    );

    -- Crear tabla Promocion
    CREATE TABLE dbo.Promocion (
        IdPromocion INT IDENTITY(1,1) PRIMARY KEY,
        IdProducto INT NOT NULL,

        Nombre NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(250),

        PorcentajeDescuento DECIMAL(5,2) NOT NULL,

        FechaInicio DATETIME2 NOT NULL,
        FechaFin DATETIME2 NOT NULL,

        Activo BIT NOT NULL DEFAULT 1,

        CONSTRAINT FK_Promocion_Producto
            FOREIGN KEY (IdProducto)
            REFERENCES dbo.Producto(IdProducto),

        CONSTRAINT CK_Promocion_Descuento
            CHECK (
                PorcentajeDescuento > 0
                AND PorcentajeDescuento <= 100
            ),

        CONSTRAINT CK_Promocion_Fechas
            CHECK (FechaFin > FechaInicio)
    );

    -- Crear tabla Auditoria
    CREATE TABLE dbo.Auditoria (
        IdAuditoria BIGINT IDENTITY(1,1) PRIMARY KEY,
        IdUsuario INT NULL,

        Accion NVARCHAR(50) NOT NULL,
        TablaAfectada NVARCHAR(100) NOT NULL,
        IdRegistro NVARCHAR(50),

        Descripcion NVARCHAR(500),

        ValorAnterior NVARCHAR(MAX),
        ValorNuevo NVARCHAR(MAX),

        FechaAccion DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT FK_Auditoria_Usuario
            FOREIGN KEY (IdUsuario)
            REFERENCES dbo.Usuario(IdUsuario)
    );

    -- Crear indices de inventario
    CREATE INDEX IX_Movimiento_Producto_Fecha
        ON dbo.MovimientoInventario(
            IdProducto, FechaMovimiento
        );

    -- Crear indices de historial
    CREATE INDEX IX_Historial_Pedido_Fecha
        ON dbo.HistorialPedido(
            IdPedido, FechaCambio
        );

    -- Crear indices de metas
    CREATE INDEX IX_MetaVenta_Fechas
        ON dbo.MetaVenta(
            FechaInicio, FechaFin
        );

    -- Crear indices de promociones
    CREATE INDEX IX_Promocion_Producto_Fechas
        ON dbo.Promocion(
            IdProducto, FechaInicio, FechaFin
        );

    -- Crear indices de auditoria
    CREATE INDEX IX_Auditoria_Fecha
        ON dbo.Auditoria(FechaAccion);

    COMMIT TRANSACTION;

    PRINT 'Tablas de gestion comercial creadas correctamente.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;