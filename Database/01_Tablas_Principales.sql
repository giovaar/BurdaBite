-- Verificar la base de datos correcta
IF DB_NAME() <> N'BurgerBite_Dev' AND DB_NAME() NOT LIKE N'BurgerBite[_]Demo%'
    THROW 50001, 'Base de datos incorrecta.', 1;

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Crear tabla Usuario
    CREATE TABLE dbo.Usuario (
        IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
        NombreCompleto NVARCHAR(100) NOT NULL,
        UsuarioHash BINARY(32) NOT NULL UNIQUE,
        ContrasenaHash VARBINARY(64) NOT NULL,
        Sal VARBINARY(32) NOT NULL,
        Activo BIT NOT NULL DEFAULT 1,
        FechaRegistro DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME()
    );

    -- Crear tabla Categoria
    CREATE TABLE dbo.Categoria (
        IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(80) NOT NULL UNIQUE,
        Descripcion NVARCHAR(250),
        Activo BIT NOT NULL DEFAULT 1
    );

    -- Crear tabla Producto
    CREATE TABLE dbo.Producto (
        IdProducto INT IDENTITY(1,1) PRIMARY KEY,
        IdCategoria INT NOT NULL,
        Codigo NVARCHAR(20) NOT NULL UNIQUE,
        Nombre NVARCHAR(100) NOT NULL,
        Descripcion NVARCHAR(500),
        Precio DECIMAL(10,2) NOT NULL,
        Stock INT NOT NULL DEFAULT 0,
        StockMinimo INT NOT NULL DEFAULT 5,
        Imagen NVARCHAR(500),
        Activo BIT NOT NULL DEFAULT 1,
        FechaRegistro DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME(),

        CONSTRAINT FK_Producto_Categoria
            FOREIGN KEY (IdCategoria)
            REFERENCES dbo.Categoria(IdCategoria),

        CONSTRAINT CK_Producto_Precio
            CHECK (Precio > 0),

        CONSTRAINT CK_Producto_Stock
            CHECK (Stock >= 0),

        CONSTRAINT CK_Producto_StockMinimo
            CHECK (StockMinimo >= 0)
    );

    -- Crear tabla Cliente
    CREATE TABLE dbo.Cliente (
        IdCliente INT IDENTITY(1,1) PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Telefono NVARCHAR(25),
        Correo NVARCHAR(150),
        Activo BIT NOT NULL DEFAULT 1,
        FechaRegistro DATETIME2 NOT NULL
            DEFAULT SYSUTCDATETIME()
    );

    COMMIT TRANSACTION;

    PRINT 'Tablas creadas correctamente.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;







-- Verificar las tablas creadas
SELECT name AS NombreTabla
FROM sys.tables
ORDER BY name;