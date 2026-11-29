-- Verificar la base de datos correcta
IF DB_NAME() <> N'BurgerBite_Dev' AND DB_NAME() NOT LIKE N'BurgerBite[_]Demo%'
    THROW 50001, 'Base de datos incorrecta.', 1;

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Crear tabla Pedido
    CREATE TABLE dbo.Pedido (
        IdPedido INT IDENTITY(1,1) PRIMARY KEY,
        IdCliente INT NULL,
        IdUsuario INT NULL,

        FechaPedido DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        Modalidad NVARCHAR(20) NOT NULL,
        Estado NVARCHAR(20) NOT NULL
            DEFAULT 'Pendiente',

        Subtotal DECIMAL(12,2) NOT NULL
            DEFAULT 0,

        Descuento DECIMAL(12,2) NOT NULL
            DEFAULT 0,

        Total AS (Subtotal - Descuento) PERSISTED,

        Observaciones NVARCHAR(500),

        CONSTRAINT FK_Pedido_Cliente
            FOREIGN KEY (IdCliente)
            REFERENCES dbo.Cliente(IdCliente),

        CONSTRAINT FK_Pedido_Usuario
            FOREIGN KEY (IdUsuario)
            REFERENCES dbo.Usuario(IdUsuario),

        CONSTRAINT CK_Pedido_Modalidad
            CHECK (Modalidad IN (
                N'Local',
                N'Para llevar',
                N'Delivery'
            )),

        CONSTRAINT CK_Pedido_Estado
            CHECK (Estado IN (
                N'Pendiente',
                N'Confirmado',
                N'En preparación',
                N'Listo',
                N'Entregado',
                N'Cancelado'
            )),

        CONSTRAINT CK_Pedido_Subtotal
            CHECK (Subtotal >= 0),

        CONSTRAINT CK_Pedido_Descuento
            CHECK (
                Descuento >= 0
                AND Descuento <= Subtotal
            )
    );

    -- Crear tabla DetallePedido
    CREATE TABLE dbo.DetallePedido (
        IdDetalle INT IDENTITY(1,1) PRIMARY KEY,
        IdPedido INT NOT NULL,
        IdProducto INT NOT NULL,

        Cantidad INT NOT NULL,
        PrecioUnitario DECIMAL(10,2) NOT NULL,

        Subtotal AS (
            CONVERT(DECIMAL(18,2),
                Cantidad * PrecioUnitario)
        ) PERSISTED,

        Observaciones NVARCHAR(250),

        CONSTRAINT FK_DetallePedido_Pedido
            FOREIGN KEY (IdPedido)
            REFERENCES dbo.Pedido(IdPedido),

        CONSTRAINT FK_DetallePedido_Producto
            FOREIGN KEY (IdProducto)
            REFERENCES dbo.Producto(IdProducto),

        CONSTRAINT CK_DetallePedido_Cantidad
            CHECK (Cantidad > 0),

        CONSTRAINT CK_DetallePedido_Precio
            CHECK (PrecioUnitario > 0)
    );

    -- Crear tabla Pago
    CREATE TABLE dbo.Pago (
        IdPago INT IDENTITY(1,1) PRIMARY KEY,
        IdPedido INT NOT NULL,

        FechaPago DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        MetodoPago NVARCHAR(20) NOT NULL,
        Monto DECIMAL(12,2) NOT NULL,
        Referencia NVARCHAR(100),

        Estado NVARCHAR(20) NOT NULL
            DEFAULT 'Pendiente',

        CONSTRAINT FK_Pago_Pedido
            FOREIGN KEY (IdPedido)
            REFERENCES dbo.Pedido(IdPedido),

        CONSTRAINT CK_Pago_Monto
            CHECK (Monto > 0),

        CONSTRAINT CK_Pago_Metodo
            CHECK (MetodoPago IN (
                N'Efectivo',
                N'Tarjeta',
                N'Yappy',
                N'Transferencia'
            )),

        CONSTRAINT CK_Pago_Estado
            CHECK (Estado IN (
                N'Pendiente',
                N'Confirmado',
                N'Anulado'
            ))
    );

    -- Crear indices para optimizar consultas
    CREATE INDEX IX_Pedido_Fecha
        ON dbo.Pedido(FechaPedido);

    CREATE INDEX IX_Pedido_Estado
        ON dbo.Pedido(Estado);

    CREATE INDEX IX_DetallePedido_Pedido
        ON dbo.DetallePedido(IdPedido);

    CREATE INDEX IX_DetallePedido_Producto
        ON dbo.DetallePedido(IdProducto);

    CREATE INDEX IX_Pago_Pedido
        ON dbo.Pago(IdPedido);

    COMMIT TRANSACTION;

    PRINT 'Pedidos, detalles y pagos creados correctamente.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;


-- Verificar todas las tablas creadas
SELECT name AS NombreTabla
FROM sys.tables
ORDER BY name;