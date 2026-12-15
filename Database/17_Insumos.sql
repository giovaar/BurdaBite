:ON ERROR EXIT
SET XACT_ABORT ON;
IF DB_NAME() NOT IN (N'BurgerBite_Dev', N'BurgerBite_Demo')
    THROW 50001, N'Base de datos incorrecta.', 1;
BEGIN TRANSACTION;
IF OBJECT_ID(N'dbo.Insumo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Insumo (
        IdInsumo int IDENTITY PRIMARY KEY, Nombre nvarchar(100) NOT NULL UNIQUE,
        Unidad nvarchar(20) NOT NULL, Existencia decimal(12,3) NOT NULL DEFAULT 0 CHECK (Existencia >= 0),
        Minimo decimal(12,3) NOT NULL CHECK (Minimo >= 0), Activo bit NOT NULL DEFAULT 1
    );
    CREATE TABLE dbo.RecetaInsumo (
        IdProducto int NOT NULL REFERENCES dbo.Producto(IdProducto),
        IdInsumo int NOT NULL REFERENCES dbo.Insumo(IdInsumo),
        Cantidad decimal(12,3) NOT NULL CHECK (Cantidad > 0),
        EstimacionAcademica bit NOT NULL DEFAULT 1,
        PRIMARY KEY (IdProducto, IdInsumo)
    );
    CREATE TABLE dbo.MovimientoInsumo (
        IdMovimiento bigint IDENTITY PRIMARY KEY,
        IdInsumo int NOT NULL REFERENCES dbo.Insumo(IdInsumo),
        IdUsuario int NULL REFERENCES dbo.Usuario(IdUsuario),
        Tipo nvarchar(10) NOT NULL CHECK (Tipo IN (N'Entrada', N'Ajuste')),
        Anterior decimal(12,3) NOT NULL CHECK (Anterior >= 0),
        Nuevo decimal(12,3) NOT NULL CHECK (Nuevo >= 0),
        Motivo nvarchar(300) NOT NULL, Fecha datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_Insumos @IdUsuario int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario=@IdUsuario AND Activo=1)
        THROW 51001, N'Acceso administrativo requerido.', 1;
    SELECT IdInsumo, Nombre, Unidad, Existencia, Minimo, Activo FROM dbo.Insumo ORDER BY Nombre;
    SELECT r.IdProducto, r.IdInsumo, p.Nombre, i.Nombre, r.Cantidad, i.Unidad, r.EstimacionAcademica
    FROM dbo.RecetaInsumo r JOIN dbo.Producto p ON p.IdProducto=r.IdProducto
    JOIN dbo.Insumo i ON i.IdInsumo=r.IdInsumo ORDER BY p.Nombre, i.Nombre;
    SELECT m.IdInsumo, i.Nombre, m.Tipo, m.Anterior, m.Nuevo, m.Motivo, m.Fecha
    FROM dbo.MovimientoInsumo m JOIN dbo.Insumo i ON i.IdInsumo=m.IdInsumo ORDER BY m.IdMovimiento DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_InsumoGuardar
    @IdUsuario int, @IdInsumo int, @Nombre nvarchar(100), @Unidad nvarchar(20), @Minimo decimal(12,3), @Activo bit
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario=@IdUsuario AND Activo=1)
        THROW 51001, N'Acceso administrativo requerido.', 1;
    IF @IdInsumo=0
        INSERT dbo.Insumo (Nombre,Unidad,Minimo,Activo) VALUES (@Nombre,@Unidad,@Minimo,@Activo);
    ELSE
    BEGIN
        UPDATE dbo.Insumo SET Nombre=@Nombre, Unidad=@Unidad, Minimo=@Minimo, Activo=@Activo
        WHERE IdInsumo=@IdInsumo AND (Unidad=@Unidad OR
            (Existencia=0 AND NOT EXISTS (SELECT 1 FROM dbo.MovimientoInsumo WHERE IdInsumo=@IdInsumo)
                AND NOT EXISTS (SELECT 1 FROM dbo.RecetaInsumo WHERE IdInsumo=@IdInsumo)));
        IF @@ROWCOUNT=0 THROW 50519, N'No se puede cambiar la unidad de un insumo con historial o recetas.', 1;
    END;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_InsumoMover
    @IdUsuario int, @IdInsumo int, @Tipo nvarchar(10), @Cantidad decimal(12,3), @Motivo nvarchar(300)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario=@IdUsuario AND Activo=1)
        THROW 51001, N'Acceso administrativo requerido.', 1;
    IF @Cantidad<0 OR @Tipo NOT IN (N'Entrada',N'Ajuste') OR (@Tipo=N'Entrada' AND @Cantidad=0)
        OR NULLIF(TRIM(@Motivo),N'') IS NULL THROW 50519, N'Movimiento inválido.', 1;
    BEGIN TRANSACTION;
    DECLARE @Cambio table (Anterior decimal(12,3), Nuevo decimal(12,3));
    UPDATE dbo.Insumo SET Existencia=CASE WHEN @Tipo=N'Entrada' THEN Existencia+@Cantidad ELSE @Cantidad END
    OUTPUT deleted.Existencia, inserted.Existencia INTO @Cambio
    WHERE IdInsumo=@IdInsumo AND Activo=1;
    IF @@ROWCOUNT=0 THROW 50401, N'Insumo no disponible.', 1;
    INSERT dbo.MovimientoInsumo (IdInsumo,IdUsuario,Tipo,Anterior,Nuevo,Motivo)
    SELECT @IdInsumo,@IdUsuario,@Tipo,Anterior,Nuevo,@Motivo FROM @Cambio;
    COMMIT TRANSACTION;
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_RecetaGuardar
    @IdUsuario int, @IdProducto int, @IdInsumo int, @Cantidad decimal(12,3)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario=@IdUsuario AND Activo=1)
        THROW 51001, N'Acceso administrativo requerido.', 1;
    BEGIN TRANSACTION;
    IF @Cantidad=0
        DELETE dbo.RecetaInsumo WHERE IdProducto=@IdProducto AND IdInsumo=@IdInsumo;
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM dbo.Insumo WHERE IdInsumo=@IdInsumo AND Activo=1)
            THROW 50401, N'Insumo no disponible.', 1;
        UPDATE dbo.RecetaInsumo WITH (UPDLOCK, SERIALIZABLE) SET Cantidad=@Cantidad, EstimacionAcademica=1
        WHERE IdProducto=@IdProducto AND IdInsumo=@IdInsumo;
        IF @@ROWCOUNT=0 INSERT dbo.RecetaInsumo VALUES (@IdProducto,@IdInsumo,@Cantidad,1);
    END;
    COMMIT TRANSACTION;
END;
GO
GRANT EXECUTE ON dbo.sp_BurdaBite_Insumos TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurdaBite_InsumoGuardar TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurdaBite_InsumoMover TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurdaBite_RecetaGuardar TO rol_burgerbite_admin;
COMMIT TRANSACTION;
GO
