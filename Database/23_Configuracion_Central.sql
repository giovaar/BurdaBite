:ON ERROR EXIT
IF DB_NAME() NOT IN (N'BurgerBite_Dev',N'BurgerBite_Demo')
    THROW 52300,N'Destino incorrecto para la configuración de BurdaBite.',1;
IF OBJECT_ID(N'dbo.ConfiguracionRestaurante',N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ConfiguracionRestaurante (
        Id tinyint NOT NULL PRIMARY KEY CHECK(Id=1),
        Contacto nvarchar(250) NOT NULL,
        ActualizacionCocina int NOT NULL CHECK(ActualizacionCocina BETWEEN 5 AND 300),
        Demora int NOT NULL CHECK(Demora BETWEEN 5 AND 240)
    );
    INSERT dbo.ConfiguracionRestaurante VALUES
    (1,N'+507 6797-1179 · Todos los días de 6:30 p. m. a 11:30 p. m. · Vía Porras, Panamá',15,30);
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_Contacto
AS
    SELECT Contacto FROM dbo.ConfiguracionRestaurante WHERE Id=1;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_Configuracion
AS
    SELECT Contacto,ActualizacionCocina,Demora FROM dbo.ConfiguracionRestaurante WHERE Id=1;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_ConfiguracionGuardar
    @IdUsuario int,@Contacto nvarchar(250),@ActualizacionCocina int,@Demora int
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE IdUsuario=@IdUsuario AND Activo=1)
        THROW 51001,N'Acceso administrativo requerido.',1;
    UPDATE dbo.ConfiguracionRestaurante SET Contacto=@Contacto,ActualizacionCocina=@ActualizacionCocina,Demora=@Demora WHERE Id=1;
END;
GO
GRANT EXECUTE ON dbo.sp_BurdaBite_Contacto TO rol_burgerbite_cliente;
GRANT EXECUTE ON dbo.sp_BurdaBite_Configuracion TO rol_burgerbite_admin;
GRANT EXECUTE ON dbo.sp_BurdaBite_ConfiguracionGuardar TO rol_burgerbite_admin;
GO
