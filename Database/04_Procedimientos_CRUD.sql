-- Propuesta nueva para una base reconstruida. Contrastar con el catálogo remoto antes de migrar.
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Registrar, consultar, editar y administrar la baja lógica de Categoria.
CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Registrar
    @Nombre NVARCHAR(80),
    @Descripcion NVARCHAR(250) = NULL,
    @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Categoria (Nombre, Descripcion, Activo) VALUES (@Nombre, @Descripcion, @Activo);
    SELECT CONVERT(INT, SCOPE_IDENTITY()) AS IdCategoria;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Listar @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Categoria WHERE @Activo IS NULL OR Activo = @Activo ORDER BY IdCategoria;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Modificar
    @IdCategoria INT,
    @Nombre NVARCHAR(80),
    @Descripcion NVARCHAR(250) = NULL,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Categoria SET Nombre = @Nombre, Descripcion = @Descripcion, Activo = COALESCE(@Activo, Activo)
    WHERE IdCategoria = @IdCategoria;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Categoria_Estado @IdCategoria INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Categoria SET Activo = @Activo WHERE IdCategoria = @IdCategoria;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

-- Registrar, consultar, editar y administrar la baja lógica de Producto.
CREATE OR ALTER PROCEDURE dbo.sp_Producto_Registrar
    @IdCategoria INT,
    @Codigo NVARCHAR(20),
    @Nombre NVARCHAR(100),
    @Precio DECIMAL(10,2),
    @Descripcion NVARCHAR(500) = NULL,
    @StockMinimo INT = 5,
    @Imagen NVARCHAR(500) = NULL,
    @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Producto (IdCategoria, Codigo, Nombre, Precio, Descripcion, StockMinimo, Imagen, Activo) VALUES (@IdCategoria, @Codigo, @Nombre, @Precio, @Descripcion, @StockMinimo, @Imagen, @Activo);
    SELECT CONVERT(INT, SCOPE_IDENTITY()) AS IdProducto;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Producto_Listar @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Producto WHERE @Activo IS NULL OR Activo = @Activo ORDER BY IdProducto;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Producto_Modificar
    @IdProducto INT,
    @IdCategoria INT,
    @Codigo NVARCHAR(20),
    @Nombre NVARCHAR(100),
    @Precio DECIMAL(10,2),
    @Descripcion NVARCHAR(500) = NULL,
    @StockMinimo INT = 5,
    @Imagen NVARCHAR(500) = NULL,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Producto SET IdCategoria = @IdCategoria, Codigo = @Codigo, Nombre = @Nombre, Precio = @Precio, Descripcion = @Descripcion, StockMinimo = @StockMinimo, Imagen = @Imagen, Activo = COALESCE(@Activo, Activo)
    WHERE IdProducto = @IdProducto;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Producto_Estado @IdProducto INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Producto SET Activo = @Activo WHERE IdProducto = @IdProducto;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

-- Registrar, consultar, editar y administrar la baja lógica de Cliente.
CREATE OR ALTER PROCEDURE dbo.sp_Cliente_Registrar
    @Nombre NVARCHAR(100),
    @Telefono NVARCHAR(25) = NULL,
    @Correo NVARCHAR(150) = NULL,
    @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.Cliente (Nombre, Telefono, Correo, Activo) VALUES (@Nombre, @Telefono, @Correo, @Activo);
    SELECT CONVERT(INT, SCOPE_IDENTITY()) AS IdCliente;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Cliente_Listar @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.Cliente WHERE @Activo IS NULL OR Activo = @Activo ORDER BY IdCliente;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Cliente_Modificar
    @IdCliente INT,
    @Nombre NVARCHAR(100),
    @Telefono NVARCHAR(25) = NULL,
    @Correo NVARCHAR(150) = NULL,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Cliente SET Nombre = @Nombre, Telefono = @Telefono, Correo = @Correo, Activo = COALESCE(@Activo, Activo)
    WHERE IdCliente = @IdCliente;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_Cliente_Estado @IdCliente INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Cliente SET Activo = @Activo WHERE IdCliente = @IdCliente;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

-- Registrar, consultar, editar y administrar la baja lógica de MetaVenta.
CREATE OR ALTER PROCEDURE dbo.sp_MetaVenta_Registrar
    @IdUsuario INT,
    @Nombre NVARCHAR(100),
    @TipoMeta NVARCHAR(20),
    @MontoObjetivo DECIMAL(12,2),
    @FechaInicio DATE,
    @FechaFin DATE,
    @Activo BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    INSERT dbo.MetaVenta (IdUsuario, Nombre, TipoMeta, MontoObjetivo, FechaInicio, FechaFin, Activo) VALUES (@IdUsuario, @Nombre, @TipoMeta, @MontoObjetivo, @FechaInicio, @FechaFin, @Activo);
    SELECT CONVERT(INT, SCOPE_IDENTITY()) AS IdMeta;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MetaVenta_Listar @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT * FROM dbo.MetaVenta WHERE @Activo IS NULL OR Activo = @Activo ORDER BY IdMeta;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MetaVenta_Modificar
    @IdMeta INT,
    @IdUsuario INT,
    @Nombre NVARCHAR(100),
    @TipoMeta NVARCHAR(20),
    @MontoObjetivo DECIMAL(12,2),
    @FechaInicio DATE,
    @FechaFin DATE,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.MetaVenta SET IdUsuario = @IdUsuario, Nombre = @Nombre, TipoMeta = @TipoMeta, MontoObjetivo = @MontoObjetivo, FechaInicio = @FechaInicio, FechaFin = @FechaFin, Activo = COALESCE(@Activo, Activo)
    WHERE IdMeta = @IdMeta;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_MetaVenta_Estado @IdMeta INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.MetaVenta SET Activo = @Activo WHERE IdMeta = @IdMeta;
    IF @@ROWCOUNT = 0 THROW 50401, N'El registro ya no existe.', 1;
END;
GO

-- Importar únicamente altas. La clave única protege también frente a importaciones concurrentes.
IF TYPE_ID(N'dbo.TipoImportacionProducto') IS NULL
    EXEC(N'CREATE TYPE dbo.TipoImportacionProducto AS TABLE (
        Codigo NVARCHAR(20) NOT NULL PRIMARY KEY, Nombre NVARCHAR(100) NOT NULL,
        IdCategoria INT NOT NULL, Precio DECIMAL(10,2) NOT NULL,
        Descripcion NVARCHAR(500) NULL, StockMinimo INT NOT NULL)');
GO
CREATE OR ALTER PROCEDURE dbo.sp_Producto_ImportarCSV @Productos dbo.TipoImportacionProducto READONLY
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM @Productos)
        THROW 50402, N'El archivo no contiene productos.', 1;

    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF EXISTS (SELECT 1 FROM @Productos AS p LEFT JOIN dbo.Categoria AS c WITH (UPDLOCK, HOLDLOCK)
                   ON c.IdCategoria = p.IdCategoria WHERE ISNULL(c.Activo, 0) = 0)
            THROW 50403, N'Una categoría del archivo no está activa.', 1;
        INSERT dbo.Producto (Codigo, Nombre, IdCategoria, Precio, Descripcion, StockMinimo)
        SELECT Codigo, Nombre, IdCategoria, Precio, Descripcion, StockMinimo FROM @Productos;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

