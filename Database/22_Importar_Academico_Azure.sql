:ON ERROR EXIT
-- Usa la salida privada de 21. Ajusta la ruta y elige expresamente Aplicar=SI.
:setvar Aplicar "NO"
:setvar ExistenciasAcademicas "NO"

IF DB_NAME()<>N'BurgerBite_Dev' OR CONVERT(int,SERVERPROPERTY('EngineEdition'))<>5
    THROW 52200,N'Destino incorrecto. Usa BurgerBite_Dev en Azure SQL.',1;
IF N'$(Aplicar)'<>N'SI' THROW 52201,N'Confirma la revisión y el respaldo antes de cambiar Aplicar a SI.',1;
IF OBJECT_ID(N'dbo.RecetaInsumo',N'U') IS NULL OR COL_LENGTH(N'dbo.Pedido',N'MetodoPagoElegido') IS NULL
    THROW 52202,N'Aplica los contratos revisados y el catálogo antes de importar.',1;
DROP TABLE IF EXISTS #CargaAcademica;
CREATE TABLE #CargaAcademica(Contenido nvarchar(max) NOT NULL CHECK (ISJSON(Contenido)=1));
GO
:r "CargaAcademica.local.sql"
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;
-- Introduce el hash de la cuenta académica autorizada en una copia local del script.
DECLARE @UsuarioHashAcademico varbinary(8000)=NULL;
IF @UsuarioHashAcademico IS NULL OR DATALENGTH(@UsuarioHashAcademico)<>32
    THROW 52207,N'Indica el hash de la cuenta académica autorizada antes de aplicar la carga.',1;
DECLARE @Json nvarchar(max)=(SELECT Contenido FROM #CargaAcademica);
IF ISNULL(JSON_VALUE(@Json,'$.origen'),N'')<>N'BurdaBite-Demo-2026-12'
    THROW 52203,N'La carga no corresponde al escenario esperado.',1;

BEGIN TRANSACTION;
DECLARE @Bloqueo int;
EXEC @Bloqueo=sys.sp_getapplock @Resource=N'BurdaBite.CargaAcademica.2026.12', @LockMode='Exclusive',
    @LockOwner='Transaction', @LockTimeout=5000;
IF @Bloqueo<0 THROW 52204,N'Hay otra carga académica en curso.',1;

DECLARE @IdUsuarioAcademico int=(SELECT IdUsuario FROM dbo.Usuario WHERE Activo=1 AND UsuarioHash=@UsuarioHashAcademico);
IF @IdUsuarioAcademico IS NULL THROW 52205,N'Aprovisiona la cuenta interna autorizada antes de asociar las metas.',1;
IF OBJECT_ID(N'dbo.PedidoOrigenAcademico',N'U') IS NULL
    CREATE TABLE dbo.PedidoOrigenAcademico(
        IdPedidoOrigen int PRIMARY KEY, IdPedido int NOT NULL UNIQUE REFERENCES dbo.Pedido(IdPedido),
        FechaImportacion datetime2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

DECLARE @Clientes table (IdOrigen int PRIMARY KEY, Alias nvarchar(100) NOT NULL UNIQUE);
INSERT @Clientes
SELECT id,CONCAT(N'BB Académico ',id) FROM OPENJSON(@Json,'$.clientes') WITH (id int '$.id');
IF EXISTS (SELECT c.Alias FROM @Clientes c JOIN dbo.Cliente d ON d.Nombre=c.Alias
    GROUP BY c.Alias HAVING COUNT(*)>1 OR COUNT(d.Telefono)>0 OR COUNT(d.Correo)>0)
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
SELECT Id,@IdUsuarioAcademico,N'Entrada',0,Existencia,N'Existencia inicial importada para demostración académica'
FROM @InsumosNuevos WHERE Existencia>0;
INSERT dbo.RecetaInsumo(IdProducto,IdInsumo,Cantidad,EstimacionAcademica)
SELECT p.IdProducto,i.IdInsumo,r.cantidad,1
FROM OPENJSON(@Json,'$.recetas') WITH (codigo nvarchar(20),insumo nvarchar(100),cantidad decimal(12,3)) r
JOIN dbo.Producto p ON p.Codigo=r.codigo JOIN dbo.Insumo i ON i.Nombre=r.insumo
WHERE NOT EXISTS (SELECT 1 FROM dbo.RecetaInsumo d WHERE d.IdProducto=p.IdProducto AND d.IdInsumo=i.IdInsumo);
DECLARE @AltasRecetas int=@@ROWCOUNT;

IF N'$(ExistenciasAcademicas)'=N'SI'
BEGIN
    -- Registra una entrada única solo al catálogo nuevo y sin historial de inventario.
    DECLARE @Existencias table (Id int, Stock int);
    UPDATE p SET Stock=s.stock OUTPUT inserted.IdProducto,inserted.Stock INTO @Existencias
    FROM dbo.Producto p JOIN OPENJSON(@Json,'$.productos') WITH (codigo nvarchar(20),stock int) s ON s.codigo=p.Codigo
    WHERE p.Stock=0 AND s.stock>0 AND NOT EXISTS (SELECT 1 FROM dbo.MovimientoInventario m WHERE m.IdProducto=p.IdProducto);
    INSERT dbo.MovimientoInventario(IdProducto,IdUsuario,TipoMovimiento,Cantidad,StockAnterior,StockNuevo,Motivo)
    SELECT Id,@IdUsuarioAcademico,N'Entrada',Stock,0,Stock,N'Existencia inicial de demostración desde LocalDB' FROM @Existencias;
END;

INSERT dbo.Promocion(IdProducto,Nombre,PorcentajeDescuento,FechaInicio,FechaFin,Activo)
SELECT p.IdProducto,s.nombre,s.porcentaje,s.inicio,s.fin,s.activo
FROM OPENJSON(@Json,'$.promociones') WITH (codigo nvarchar(20),nombre nvarchar(100),porcentaje decimal(5,2),inicio datetime2,fin datetime2,activo bit) s
JOIN dbo.Producto p ON p.Codigo=s.codigo
WHERE NOT EXISTS (SELECT 1 FROM dbo.Promocion d WHERE d.IdProducto=p.IdProducto AND d.Nombre=s.nombre AND d.FechaInicio=s.inicio);
INSERT dbo.MetaVenta(IdUsuario,Nombre,TipoMeta,MontoObjetivo,FechaInicio,FechaFin,Activo)
SELECT @IdUsuarioAcademico,s.nombre,s.tipo,s.monto,s.inicio,s.fin,s.activo
FROM OPENJSON(@Json,'$.metas') WITH (nombre nvarchar(100),tipo nvarchar(20),monto decimal(12,2),inicio date,fin date,activo bit) s
WHERE NOT EXISTS (SELECT 1 FROM dbo.MetaVenta d WHERE d.Nombre=s.nombre AND d.FechaInicio=s.inicio AND d.FechaFin=s.fin);

DECLARE @Antes int=(SELECT COUNT(*) FROM dbo.Pedido WITH (UPDLOCK,HOLDLOCK));
DECLARE @Cupo int=CASE WHEN @Antes<200 THEN 200-@Antes ELSE 0 END;
DECLARE @Omitidos int=0,@Altas int=0,@Id int,@Cliente int,@Fecha datetime2,@Modalidad nvarchar(20),
    @Estado nvarchar(20),@Subtotal decimal(12,2),@Descuento decimal(12,2),@Archivado bit,@Metodo nvarchar(20),
    @Detalle nvarchar(max),@Pagos nvarchar(max),@Historial nvarchar(max),@IdPedido int;
DECLARE pedidos CURSOR LOCAL FAST_FORWARD FOR
SELECT id,cliente,fecha,modalidad,estado,subtotal,descuento,archivado,metodo,detalles,pagos,historial
FROM OPENJSON(@Json,'$.pedidos') WITH (
    id int,cliente int,fecha datetime2,modalidad nvarchar(20),estado nvarchar(20),subtotal decimal(12,2),descuento decimal(12,2),
    archivado bit,metodo nvarchar(20),detalles nvarchar(max) AS JSON,pagos nvarchar(max) AS JSON,historial nvarchar(max) AS JSON
) p WHERE estado IN (N'Entregado',N'Cancelado') AND NOT EXISTS
    (SELECT 1 FROM dbo.PedidoOrigenAcademico m WHERE m.IdPedidoOrigen=p.id)
ORDER BY COALESCE(archivado,0) DESC,fecha,id;
OPEN pedidos;
FETCH NEXT FROM pedidos INTO @Id,@Cliente,@Fecha,@Modalidad,@Estado,@Subtotal,@Descuento,@Archivado,@Metodo,@Detalle,@Pagos,@Historial;
WHILE @@FETCH_STATUS=0 AND @Altas<@Cupo
BEGIN
    -- La coincidencia de cabecera se trata como posible conflicto. Se preserva el pedido remoto.
    IF EXISTS (SELECT 1 FROM dbo.Pedido WHERE FechaPedido=@Fecha AND Modalidad=@Modalidad AND Subtotal=@Subtotal AND Descuento=@Descuento)
        SET @Omitidos+=1;
    ELSE
    BEGIN
        IF NOT EXISTS (SELECT 1 FROM OPENJSON(@Detalle))
           OR EXISTS (SELECT 1 FROM OPENJSON(@Detalle) WITH (codigo nvarchar(20),cantidad int,precio decimal(10,2)) d
                      LEFT JOIN dbo.Producto p ON p.Codigo=d.codigo WHERE p.IdProducto IS NULL OR d.cantidad<=0 OR d.precio<0)
           OR (SELECT SUM(cantidad*precio) FROM OPENJSON(@Detalle) WITH(cantidad int,precio decimal(10,2)))<>@Subtotal
           OR (SELECT SUM(COALESCE(descuento,0)) FROM OPENJSON(@Detalle) WITH(descuento decimal(12,2)))<>@Descuento
           OR COALESCE((SELECT SUM(monto) FROM OPENJSON(@Pagos) WITH(monto decimal(12,2),estado nvarchar(20))
                        WHERE estado<>N'Anulado'),0)>@Subtotal-@Descuento
            THROW 52207,N'No cuadran los detalles del histórico o no está instalado el catálogo.',1;
        INSERT dbo.Pedido(IdCliente,FechaPedido,Modalidad,Estado,Subtotal,Descuento,Observaciones,Archivado,MetodoPagoElegido)
        VALUES ((SELECT d.IdCliente FROM @Clientes c JOIN dbo.Cliente d ON d.Nombre=c.Alias WHERE c.IdOrigen=@Cliente),
            @Fecha,@Modalidad,@Estado,@Subtotal,@Descuento,N'Pedido de simulación académica importado',COALESCE(@Archivado,0),@Metodo);
        SET @IdPedido=CONVERT(int,SCOPE_IDENTITY());
        INSERT dbo.PedidoOrigenAcademico(IdPedidoOrigen,IdPedido) VALUES (@Id,@IdPedido);
        INSERT dbo.DetallePedido(IdPedido,IdProducto,Cantidad,PrecioUnitario,Descuento)
        SELECT @IdPedido,p.IdProducto,d.cantidad,d.precio,d.descuento
        FROM OPENJSON(@Detalle) WITH(codigo nvarchar(20),cantidad int,precio decimal(10,2),descuento decimal(12,2)) d
        JOIN dbo.Producto p ON p.Codigo=d.codigo;
        INSERT dbo.Pago(IdPedido,FechaPago,MetodoPago,Monto,Estado,FechaConfirmacion)
        SELECT @IdPedido,fecha,metodo,monto,estado,confirmacion
        FROM OPENJSON(@Pagos) WITH(fecha datetime2,metodo nvarchar(20),monto decimal(12,2),estado nvarchar(20),confirmacion datetime2);
        INSERT dbo.HistorialPedido(IdPedido,EstadoAnterior,EstadoNuevo,FechaCambio)
        SELECT @IdPedido,anterior,nuevo,fecha
        FROM OPENJSON(@Historial) WITH(anterior nvarchar(20),nuevo nvarchar(20),fecha datetime2);
        SET @Altas+=1;
    END;
    FETCH NEXT FROM pedidos INTO @Id,@Cliente,@Fecha,@Modalidad,@Estado,@Subtotal,@Descuento,@Archivado,@Metodo,@Detalle,@Pagos,@Historial;
END;
CLOSE pedidos;
DEALLOCATE pedidos;

COMMIT TRANSACTION;
SELECT @Antes PedidosPrevios,@Altas PedidosImportados,@Omitidos CoincidenciasOmitidas,@AltasClientes ClientesAgregados,
    (SELECT COUNT(*) FROM @InsumosNuevos) InsumosAgregados,@AltasRecetas RecetasAgregadas;
SELECT COUNT(*) Pedidos,SUM(Total) NetoPedidos,SUM(CONVERT(int,Archivado)) Archivados FROM dbo.Pedido;
SELECT Estado,COUNT(*) Pagos,SUM(Monto) Importe FROM dbo.Pago GROUP BY Estado;
GO
