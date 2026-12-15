:ON ERROR EXIT
IF ISNULL(CONVERT(int, SERVERPROPERTY('IsLocalDB')),0)<>1 OR DB_NAME()<>N'BurgerBite_Demo'
    THROW 50701, N'Usa BurgerBite_Demo en una instancia LocalDB.', 1;
GO
CREATE OR ALTER PROCEDURE dbo.sp_BurdaBite_CuentaLocal
    @UsuarioHash varbinary(32), @ContrasenaHash varbinary(32), @Sal varbinary(32)
AS
BEGIN
    SET NOCOUNT ON;
    IF ISNULL(CONVERT(int, SERVERPROPERTY('IsLocalDB')),0)<>1 OR DB_NAME()<>N'BurgerBite_Demo'
       OR ISNULL(IS_ROLEMEMBER(N'db_owner'),0)<>1
        THROW 51001, N'Solo el propietario de LocalDB puede crear una cuenta académica.', 1;
    IF ISNULL(DATALENGTH(@UsuarioHash),0)<>32 OR ISNULL(DATALENGTH(@ContrasenaHash),0)<>32
       OR ISNULL(DATALENGTH(@Sal),0)<>32
        THROW 50513, N'Verificador inválido.', 1;
    INSERT dbo.Usuario (NombreCompleto,UsuarioHash,ContrasenaHash,Sal)
    VALUES (N'Administración académica',@UsuarioHash,@ContrasenaHash,@Sal);
END;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;
IF NOT EXISTS (SELECT 1 FROM dbo.Insumo WITH (UPDLOCK,HOLDLOCK))
BEGIN
    INSERT dbo.Insumo (Nombre,Unidad,Minimo) VALUES
      (N'Pan de hamburguesa',N'unidad',12),(N'Pan de perro caliente',N'unidad',10),
      (N'Pan de pepito',N'unidad',10),(N'Carne',N'kg',2),(N'Pollo',N'kg',2),
      (N'Salchichas',N'unidad',12),(N'Papas',N'kg',3),(N'Queso',N'kg',1),
      (N'Bacon',N'kg',1),(N'Huevos',N'unidad',8),(N'Vegetales',N'kg',2),
      (N'Salsas',N'L',1),(N'Aceite',N'L',2),(N'Refrescos',N'unidad',12),
      (N'Agua',N'unidad',12),(N'Empaques',N'unidad',20);
    UPDATE dbo.Insumo SET Existencia=CASE Nombre WHEN N'Papas' THEN 2 WHEN N'Bacon' THEN 0
        ELSE Minimo*3 END;
    INSERT dbo.MovimientoInsumo (IdInsumo,Tipo,Anterior,Nuevo,Motivo)
    SELECT IdInsumo,N'Entrada',0,Existencia,N'Existencia inicial de simulación académica'
    FROM dbo.Insumo WHERE Existencia>0;
    -- Cantidades para mostrar el módulo. Son estimaciones académicas.
    INSERT dbo.RecetaInsumo (IdProducto,IdInsumo,Cantidad)
    SELECT p.IdProducto, i.IdInsumo, r.Cantidad
    FROM (VALUES (N'BURDA-001',N'Pan de hamburguesa',1.000),(N'BURDA-001',N'Carne',0.150),
                 (N'BURDA-001',N'Queso',0.025),(N'BURDA-001',N'Empaques',1.000),
                 (N'BURDA-012',N'Pan de perro caliente',1.000),(N'BURDA-012',N'Salchichas',1.000),
                 (N'BURDA-012',N'Empaques',1.000)) r(Codigo,Insumo,Cantidad)
    JOIN dbo.Producto p ON p.Codigo=r.Codigo JOIN dbo.Insumo i ON i.Nombre=r.Insumo;
END;
COMMIT;
GO
