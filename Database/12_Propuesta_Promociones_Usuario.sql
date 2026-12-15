:ON ERROR EXIT
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO
-- Revisar con los contratos reales antes de aplicar. Sin datos iniciales ni credenciales.
IF DB_NAME() <> N'BurgerBite_Dev' AND DB_NAME() NOT LIKE N'BurgerBite[_]Demo%'
    THROW 50001, N'Base de datos incorrecta.', 1;
IF OBJECT_ID(N'dbo.Promocion', N'U') IS NULL
    OR OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
    OR DATABASE_PRINCIPAL_ID(N'rol_burgerbite_admin') IS NULL
    THROW 50002, N'Faltan objetos o roles requeridos.', 1;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Promocion_Listar
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdPromocion, IdProducto, Nombre, Descripcion, PorcentajeDescuento,
        FechaInicio, FechaFin, Activo
    FROM dbo.Promocion
    ORDER BY FechaInicio DESC, IdPromocion DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Promocion_Guardar
    @IdProducto INT,
    @Nombre NVARCHAR(100),
    @PorcentajeDescuento DECIMAL(5,2),
    @FechaInicio DATETIME2,
    @FechaFin DATETIME2,
    @Descripcion NVARCHAR(250) = NULL,
    @IdPromocion INT = NULL,
    @Activo BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF NULLIF(LTRIM(RTRIM(@Nombre)), N'') IS NULL
        OR @PorcentajeDescuento IS NULL OR @PorcentajeDescuento NOT BETWEEN 0.01 AND 100
        OR @FechaInicio IS NULL OR @FechaFin IS NULL OR @FechaFin <= @FechaInicio
        THROW 50511, N'Revisa el nombre, porcentaje y fechas.', 1;

    IF @IdPromocion IS NULL
    BEGIN
        INSERT INTO dbo.Promocion (IdProducto, Nombre, Descripcion, PorcentajeDescuento, FechaInicio, FechaFin, Activo)
        VALUES (@IdProducto, @Nombre, @Descripcion, @PorcentajeDescuento, @FechaInicio, @FechaFin, COALESCE(@Activo, 1));
        SELECT CONVERT(INT, SCOPE_IDENTITY()) AS IdPromocion;
        RETURN;
    END;

    UPDATE dbo.Promocion
    SET IdProducto = @IdProducto, Nombre = @Nombre, Descripcion = COALESCE(@Descripcion, Descripcion),
        PorcentajeDescuento = @PorcentajeDescuento, FechaInicio = @FechaInicio, FechaFin = @FechaFin,
        Activo = COALESCE(@Activo, Activo)
    WHERE IdPromocion = @IdPromocion;
    IF @@ROWCOUNT <> 1 THROW 50512, N'La promoción no existe.', 1;
    SELECT @IdPromocion AS IdPromocion;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Promocion_Estado
    @IdPromocion INT, @Activo BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Promocion SET Activo = @Activo WHERE IdPromocion = @IdPromocion;
    IF @@ROWCOUNT <> 1 THROW 50512, N'La promoción no existe.', 1;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Usuario_Inicial
    @NombreCompleto NVARCHAR(100),
    @UsuarioHash VARBINARY(32),
    @ContrasenaHash VARBINARY(32),
    @Sal VARBINARY(32)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NULLIF(LTRIM(RTRIM(@NombreCompleto)), N'') IS NULL
        OR ISNULL(DATALENGTH(@UsuarioHash), 0) <> 32
        OR ISNULL(DATALENGTH(@ContrasenaHash), 0) <> 32
        OR ISNULL(DATALENGTH(@Sal), 0) <> 32
        THROW 50513, N'Datos de cuenta inicial inválidos.', 1;

    BEGIN TRY
        BEGIN TRANSACTION;
        IF EXISTS (SELECT 1 FROM dbo.Usuario WITH (TABLOCKX, HOLDLOCK))
            THROW 50522, N'Ya existen usuarios. Usa el proceso administrativo de cuentas.', 1;

        INSERT INTO dbo.Usuario (NombreCompleto, UsuarioHash, ContrasenaHash, Sal)
        VALUES (@NombreCompleto, @UsuarioHash, @ContrasenaHash, @Sal);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

CREATE OR ALTER PROCEDURE dbo.sp_BurgerBite_Usuario_Verificador @UsuarioHash BINARY(32)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT IdUsuario, ContrasenaHash, Sal
    FROM dbo.Usuario
    WHERE UsuarioHash = @UsuarioHash AND Activo = 1;
END;
GO

GRANT EXECUTE ON dbo.sp_BurgerBite_Promocion_Listar TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurgerBite_Promocion_Guardar TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurgerBite_Promocion_Estado TO rol_burgerbite_admin;
-- El aprovisionamiento y la lectura del verificador permanecen reservados a una identidad
-- interna autorizada por el responsable de Azure. No concederlos al rol cliente.
COMMIT TRANSACTION;
GO
