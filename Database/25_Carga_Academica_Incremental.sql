-- Ejecuta conectado directamente a BurgerBite_Dev. No requiere modo SQLCMD.
-- Por defecto, solo comprueba contratos y muestra el estado. Cambia @Aplicar a 1
-- únicamente después de revisar el resultado y recibir autorización.
SET NOCOUNT ON;
SET XACT_ABORT ON;
DECLARE @Aplicar bit=0;
-- Introduce el hash de usuario autorizado en el editor local de SSMS si debes identificar esa cuenta.
DECLARE @UsuarioHashAcademico varbinary(8000)=NULL;

IF DB_NAME()<>N'BurgerBite_Dev' OR CONVERT(int,SERVERPROPERTY('EngineEdition'))<>5
    THROW 52200,N'Destino incorrecto. Abre BurgerBite_Dev en Azure SQL.',1;

IF COL_LENGTH(N'dbo.Cliente',N'Correo') IS NULL OR COL_LENGTH(N'dbo.Insumo',N'Existencia') IS NULL
    OR COL_LENGTH(N'dbo.RecetaInsumo',N'EstimacionAcademica') IS NULL
    OR COL_LENGTH(N'dbo.MovimientoInsumo',N'Nuevo') IS NULL
    OR COL_LENGTH(N'dbo.Promocion',N'PorcentajeDescuento') IS NULL
    OR COL_LENGTH(N'dbo.MetaVenta',N'TipoMeta') IS NULL
    OR ISNULL(COL_LENGTH(N'dbo.Usuario',N'UsuarioHash'),0)<>32 OR COL_LENGTH(N'dbo.Usuario',N'Activo') IS NULL
    OR COL_LENGTH(N'dbo.Pedido',N'MetodoPagoElegido') IS NULL
    THROW 52202,N'Contratos no disponibles o permisos insuficientes. Revisa la migración ya aplicada con el responsable.',1;

DECLARE @Json nvarchar(max)=N'{"origen":"BurdaBite-Demo-2026-12","clientes":[{"id":1},{"id":2},{"id":3},{"id":4},{"id":5},{"id":6},{"id":7},{"id":8},{"id":9},{"id":10},{"id":11},{"id":12},{"id":13},{"id":14},{"id":15}],"insumos":[{"nombre":"Pan de hamburguesa","unidad":"unidad","existencia":36.0,"minimo":12.0,"activo":true},{"nombre":"Pan de perro caliente","unidad":"unidad","existencia":30.0,"minimo":10.0,"activo":true},{"nombre":"Pan de pepito","unidad":"unidad","existencia":30.0,"minimo":10.0,"activo":true},{"nombre":"Carne","unidad":"kg","existencia":6.0,"minimo":2.0,"activo":true},{"nombre":"Pollo","unidad":"kg","existencia":6.0,"minimo":2.0,"activo":true},{"nombre":"Salchichas","unidad":"unidad","existencia":36.0,"minimo":12.0,"activo":true},{"nombre":"Papas","unidad":"kg","existencia":2.0,"minimo":3.0,"activo":true},{"nombre":"Queso","unidad":"kg","existencia":3.0,"minimo":1.0,"activo":true},{"nombre":"Bacon","unidad":"kg","existencia":0.0,"minimo":1.0,"activo":true},{"nombre":"Huevos","unidad":"unidad","existencia":24.0,"minimo":8.0,"activo":true},{"nombre":"Vegetales","unidad":"kg","existencia":6.0,"minimo":2.0,"activo":true},{"nombre":"Salsas","unidad":"L","existencia":3.0,"minimo":1.0,"activo":true},{"nombre":"Aceite","unidad":"L","existencia":6.0,"minimo":2.0,"activo":true},{"nombre":"Refrescos","unidad":"unidad","existencia":36.0,"minimo":12.0,"activo":true},{"nombre":"Agua","unidad":"unidad","existencia":36.0,"minimo":12.0,"activo":true},{"nombre":"Empaques","unidad":"unidad","existencia":60.0,"minimo":20.0,"activo":true}],"recetas":[{"codigo":"BURDA-012","insumo":"Pan de perro caliente","cantidad":1.0},{"codigo":"BURDA-012","insumo":"Salchichas","cantidad":1.0},{"codigo":"BURDA-012","insumo":"Empaques","cantidad":1.0},{"codigo":"BURDA-001","insumo":"Pan de hamburguesa","cantidad":1.0},{"codigo":"BURDA-001","insumo":"Carne","cantidad":0.15},{"codigo":"BURDA-001","insumo":"Queso","cantidad":0.025},{"codigo":"BURDA-001","insumo":"Empaques","cantidad":1.0}],"promociones":[{"codigo":"BURDA-001","nombre":"Promoción ficticia","porcentaje":10.0,"inicio":"2026-12-07T03:53:15.5750430","fin":"2026-12-15T03:53:15.5750430","activo":true}],"metas":[{"nombre":"Ventas de la semana","tipo":"Semanal","monto":300.0,"inicio":"2026-12-01","fin":"2026-12-07","activo":true}]}';

SELECT (SELECT COUNT(*) FROM dbo.Pedido) AS PedidosExistentes,
       (SELECT COUNT(*) FROM dbo.Pedido WHERE Estado=N'Entregado') AS PedidosEntregados,
       (SELECT COUNT(DISTINCT CONVERT(char(7),FechaPedido,126)) FROM dbo.Pedido) AS MesesConPedidos,
       (SELECT MIN(FechaPedido) FROM dbo.Pedido) AS PrimerPedido,
       (SELECT MAX(FechaPedido) FROM dbo.Pedido) AS UltimoPedido,
       (SELECT COUNT(*) FROM dbo.Insumo) AS InsumosExistentes,
       (SELECT COUNT(*) FROM dbo.RecetaInsumo) AS RecetasExistentes,
       (SELECT COUNT(*) FROM dbo.Promocion) AS PromocionesExistentes,
       (SELECT COUNT(*) FROM dbo.MetaVenta) AS MetasExistentes,
       (SELECT COUNT(*) FROM dbo.Cliente) AS ClientesExistentes,
       CASE WHEN @UsuarioHashAcademico IS NOT NULL THEN
    (SELECT COUNT(*) FROM dbo.Usuario WHERE Activo=1 AND UsuarioHash=@UsuarioHashAcademico)
END AS CuentaAcademicaActiva;

IF EXISTS (
    SELECT 1 FROM (
        SELECT codigo FROM OPENJSON(@Json,'$.recetas') WITH (codigo nvarchar(20))
        UNION
        SELECT codigo FROM OPENJSON(@Json,'$.promociones') WITH (codigo nvarchar(20))
    ) s LEFT JOIN dbo.Producto p ON p.Codigo=s.codigo WHERE p.IdProducto IS NULL
) THROW 52208,N'Falta un código del catálogo usado por la semilla.',1;

IF @Aplicar=0 RETURN;
IF @UsuarioHashAcademico IS NULL OR DATALENGTH(@UsuarioHashAcademico)<>32
    THROW 52203,N'Indica el hash de usuario academico autorizado antes de aplicar la carga.',1;

BEGIN TRY
BEGIN TRANSACTION;
DECLARE @Bloqueo int;
EXEC @Bloqueo=sys.sp_getapplock @Resource=N'BurdaBite.CargaAcademica.2026.12', @LockMode='Exclusive',
    @LockOwner='Transaction', @LockTimeout=5000;
IF @Bloqueo<0 THROW 52204,N'Hay otra carga académica en curso.',1;

DECLARE @IdUsuarioAcademico int=(SELECT IdUsuario FROM dbo.Usuario WHERE Activo=1 AND UsuarioHash=@UsuarioHashAcademico);
IF @IdUsuarioAcademico IS NULL THROW 52205,N'Aprovisiona la cuenta interna autorizada de forma interactiva antes de asociar las metas.',1;
DECLARE @Clientes table (IdOrigen int PRIMARY KEY, Alias nvarchar(100) NOT NULL UNIQUE);
INSERT @Clientes
SELECT id,CONCAT(N'BB Académico ',id) FROM OPENJSON(@Json,'$.clientes') WITH (id int '$.id');
IF EXISTS (SELECT c.Alias FROM @Clientes c JOIN dbo.Cliente d ON d.Nombre=c.Alias
    GROUP BY c.Alias HAVING COUNT(*)>1 OR MAX(CASE WHEN d.Telefono IS NOT NULL OR d.Correo IS NOT NULL THEN 1 ELSE 0 END)=1)
    THROW 52206,N'Revisa una colisión con los alias académicos.',1;
INSERT dbo.Cliente(Nombre)
SELECT Alias FROM @Clientes c WHERE NOT EXISTS (SELECT 1 FROM dbo.Cliente d WHERE d.Nombre=c.Alias);
DECLARE @AltasClientes int=@@ROWCOUNT;

DECLARE @InsumosNuevos table (Id int NOT NULL, Existencia decimal(12,3) NOT NULL);
INSERT dbo.Insumo(Nombre,Unidad,Existencia,Minimo,Activo)
OUTPUT inserted.IdInsumo,inserted.Existencia INTO @InsumosNuevos
SELECT nombre,unidad,existencia,minimo,activo
FROM OPENJSON(@Json,'$.insumos') WITH (
    nombre nvarchar(100),unidad nvarchar(20),existencia decimal(12,3),minimo decimal(12,3),activo bit
) i WHERE NOT EXISTS (SELECT 1 FROM dbo.Insumo d WHERE d.Nombre=i.nombre);
INSERT dbo.MovimientoInsumo(IdInsumo,IdUsuario,Tipo,Anterior,Nuevo,Motivo)
SELECT Id,@IdUsuarioAcademico,N'Entrada',0,Existencia,N'Existencia inicial de simulación académica'
FROM @InsumosNuevos WHERE Existencia>0;
IF EXISTS (SELECT 1 FROM OPENJSON(@Json,'$.insumos') WITH (nombre nvarchar(100), unidad nvarchar(20)) s
    JOIN dbo.Insumo i ON i.Nombre=s.nombre WHERE i.Unidad<>s.unidad)
    THROW 52209,N'Una unidad existente no coincide con la receta académica. Revisa el insumo.',1;
INSERT dbo.RecetaInsumo(IdProducto,IdInsumo,Cantidad,EstimacionAcademica)
SELECT p.IdProducto,i.IdInsumo,r.cantidad,1
FROM OPENJSON(@Json,'$.recetas') WITH (codigo nvarchar(20),insumo nvarchar(100),cantidad decimal(12,3)) r
JOIN dbo.Producto p ON p.Codigo=r.codigo JOIN dbo.Insumo i ON i.Nombre=r.insumo
WHERE NOT EXISTS (SELECT 1 FROM dbo.RecetaInsumo d WHERE d.IdProducto=p.IdProducto AND d.IdInsumo=i.IdInsumo);
DECLARE @AltasRecetas int=@@ROWCOUNT;

INSERT dbo.Promocion(IdProducto,Nombre,PorcentajeDescuento,FechaInicio,FechaFin,Activo)
SELECT p.IdProducto,s.nombre,s.porcentaje,s.inicio,s.fin,s.activo
FROM OPENJSON(@Json,'$.promociones') WITH (codigo nvarchar(20),nombre nvarchar(100),porcentaje decimal(5,2),inicio datetime2,fin datetime2,activo bit) s
JOIN dbo.Producto p ON p.Codigo=s.codigo
WHERE NOT EXISTS (SELECT 1 FROM dbo.Promocion d WHERE d.IdProducto=p.IdProducto AND d.Nombre=s.nombre AND d.FechaInicio=s.inicio);
DECLARE @AltasPromociones int=@@ROWCOUNT;
INSERT dbo.MetaVenta(IdUsuario,Nombre,TipoMeta,MontoObjetivo,FechaInicio,FechaFin,Activo)
SELECT @IdUsuarioAcademico,s.nombre,s.tipo,s.monto,s.inicio,s.fin,s.activo
FROM OPENJSON(@Json,'$.metas') WITH (nombre nvarchar(100),tipo nvarchar(20),monto decimal(12,2),inicio date,fin date,activo bit) s
WHERE NOT EXISTS (SELECT 1 FROM dbo.MetaVenta d WHERE d.Nombre=s.nombre AND d.FechaInicio=s.inicio AND d.FechaFin=s.fin);

DECLARE @AltasMetas int=@@ROWCOUNT;
COMMIT TRANSACTION;

SELECT @AltasClientes AS ClientesAgregados,
       (SELECT COUNT(*) FROM @InsumosNuevos) AS InsumosAgregados,
       @AltasRecetas AS RecetasAgregadas, @AltasPromociones AS PromocionesAgregadas,
       @AltasMetas AS MetasAgregadas;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
