-- BurdaBite | Simulación académica incremental sobre la base Azure existente.
-- SSMS: ejecutar todo en BurgerBite_Dev con @Aplicar=0. Revisar resultados.
-- Con autorización y usando una identidad de mantenimiento, cambiar a 1 y ejecutar todo.
SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET ARITHABORT ON;
SET NUMERIC_ROUNDABORT OFF;
DECLARE @Aplicar bit=0;

IF @@TRANCOUNT<>0 THROW 52700,N'Usa una sesión sin transacciones abiertas.',1;
IF DB_NAME()<>N'BurgerBite_Dev' OR CONVERT(int,SERVERPROPERTY('EngineEdition'))<>5
    OR ISNULL(CONVERT(nvarchar(128),SERVERPROPERTY('ServerName')),N'')
       NOT IN (N'sql-hpa3-grupo1',N'sql-hpa3-grupo1.database.windows.net')
    THROW 52701,N'Destino incorrecto: usa BurgerBite_Dev en sql-hpa3-grupo1 (Azure SQL).',1;
IF TYPE_ID(N'dbo.TipoDetallePedido') IS NULL OR OBJECT_ID(N'dbo.PedidoSeguimiento',N'U') IS NULL
    OR COL_LENGTH(N'dbo.Pedido',N'MetodoPagoElegido') IS NULL
    OR COL_LENGTH(N'dbo.DetallePedido',N'Descuento') IS NULL
    OR COL_LENGTH(N'dbo.Pago',N'FechaConfirmacion') IS NULL
    OR COL_LENGTH(N'dbo.HistorialPedido',N'FechaCambio') IS NULL
    OR COL_LENGTH(N'dbo.Insumo',N'Existencia') IS NULL
    OR COL_LENGTH(N'dbo.MetaVenta',N'TipoMeta') IS NULL
    OR NOT EXISTS (SELECT 1 FROM sys.parameters WHERE object_id=OBJECT_ID(N'dbo.sp_Pedido_Registrar')
        AND name=N'@PedidoCreado' AND is_output=1)
    OR NOT EXISTS (SELECT 1 FROM sys.parameters WHERE object_id=OBJECT_ID(N'dbo.sp_Pedido_Registrar')
        AND name=N'@EmitirResultado')
    OR OBJECT_ID(N'dbo.sp_Pedido_Cancelar',N'P') IS NULL
    OR OBJECT_ID(N'dbo.sp_Inventario_Movimiento',N'P') IS NULL
    THROW 52702,N'Faltan contratos comerciales o visibilidad de metadatos. Revisa con el responsable.',1;

DECLARE @Ahora datetime2=SYSUTCDATETIME(), @Prefijo nvarchar(40)=N'BB27 | Simulación académica | ';
DECLARE @Hoy date=CONVERT(date,DATEADD(hour,-5,@Ahora));
DECLARE @Semana date=DATEADD(day,-(DATEDIFF(day,CONVERT(date,'19000101'),@Hoy)%7),@Hoy);
DECLARE @Mes date=DATEFROMPARTS(YEAR(@Hoy),MONTH(@Hoy),1);
DECLARE @DiaUtc datetime2=DATEADD(hour,5,CAST(@Hoy AS datetime2));
DECLARE @Usuario int=(SELECT MIN(IdUsuario) FROM dbo.Usuario WHERE Activo=1);

DECLARE @Nombres table(Nombre nvarchar(100) PRIMARY KEY);
INSERT @Nombres VALUES
(N'Cliente de simulación 01'),
(N'Cliente de simulación 02'),
(N'Cliente de simulación 03'),
(N'Cliente de simulación 04'),
(N'Cliente de simulación 05'),
(N'Cliente de simulación 06'),
(N'Cliente de simulación 07'),
(N'Cliente de simulación 08'),
(N'Cliente de simulación 09'),
(N'Cliente de simulación 10'),
(N'Cliente de simulación 11');

SELECT CONVERT(nvarchar(128),SERVERPROPERTY('ServerName')) AS Servidor, DB_NAME() AS Base,
       @Aplicar AS Aplicar, @Hoy AS FechaPanama,
       (SELECT COUNT(*) FROM dbo.Pedido) AS PedidosAntes,
       (SELECT MIN(FechaPedido) FROM dbo.Pedido) AS PrimerPedidoUTC,
       (SELECT MAX(FechaPedido) FROM dbo.Pedido) AS UltimoPedidoUTC,
       (SELECT COUNT(*) FROM dbo.Pedido WHERE Observaciones LIKE @Prefijo+N'%') AS PedidosBB27,
       (SELECT COUNT(*) FROM dbo.Producto WHERE Activo=1) AS ProductosActivos,
       (SELECT COUNT(*) FROM dbo.Insumo WHERE Activo=1 AND Existencia<=Minimo) AS AlertasInsumos,
       (SELECT COUNT(*) FROM dbo.RecetaInsumo) AS Recetas,
       (SELECT COUNT(*) FROM dbo.Usuario WHERE Activo=1) AS UsuariosActivos,
       (SELECT COUNT(*) FROM dbo.Promocion) AS PromocionesAntes,
       (SELECT COUNT(*) FROM dbo.MetaVenta) AS MetasAntes;
SELECT n.Nombre AS NombreAutorizado,
       CASE WHEN EXISTS (SELECT 1 FROM dbo.Cliente c WHERE c.Nombre=n.Nombre AND c.Activo=1
                         AND NULLIF(TRIM(c.Telefono),N'') IS NULL AND NULLIF(TRIM(c.Correo),N'') IS NULL)
            THEN N'Reutilizar registro académico sin datos de contacto'
            ELSE N'Reutilizar o agregar alias con sufijo (académico)' END AS Accion
FROM @Nombres n ORDER BY n.Nombre;
IF @Aplicar=0 RETURN;

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @Bloqueo int;
    EXEC @Bloqueo=sys.sp_getapplock @Resource=N'BurdaBite.CargaAcademica.27',
         @LockMode=N'Exclusive',@LockOwner=N'Transaction',@LockTimeout=5000;
    IF @Bloqueo<0 THROW 52703,N'Hay otra carga BB27 en curso.',1;
    IF @Usuario IS NULL THROW 52704,N'Se requiere un usuario interno activo para las metas.',1;

    DECLARE @Antes int=(SELECT COUNT(*) FROM dbo.Pedido);
    DECLARE @Agregados int=0;
    INSERT dbo.Cliente(Nombre)
    SELECT n.Nombre+N' (académico)' FROM @Nombres n
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Cliente c WITH (UPDLOCK,HOLDLOCK)
        WHERE c.Nombre=n.Nombre AND c.Activo=1
          AND NULLIF(TRIM(c.Telefono),N'') IS NULL AND NULLIF(TRIM(c.Correo),N'') IS NULL)
      AND NOT EXISTS (SELECT 1 FROM dbo.Cliente c WITH (UPDLOCK,HOLDLOCK) WHERE c.Nombre=n.Nombre+N' (académico)');
    DECLARE @ClientesNuevos int=@@ROWCOUNT;

    DECLARE @Clientes table(N int PRIMARY KEY, Id int NOT NULL);
    INSERT @Clientes
    SELECT ROW_NUMBER() OVER(ORDER BY n.Nombre), x.IdCliente FROM @Nombres n
    CROSS APPLY (SELECT TOP(1) c.IdCliente FROM dbo.Cliente c
        WHERE c.Nombre IN (n.Nombre,n.Nombre+N' (académico)') AND c.Activo=1
          AND NULLIF(TRIM(c.Telefono),N'') IS NULL AND NULLIF(TRIM(c.Correo),N'') IS NULL
        ORDER BY CASE WHEN c.Nombre=n.Nombre THEN 0 ELSE 1 END,c.IdCliente) x;
    DECLARE @TotalClientes int=@@ROWCOUNT;
    IF @TotalClientes<>(SELECT COUNT(*) FROM @Nombres)
        THROW 52705,N'Hay un alias académico desactivado o con datos de contacto. Revisa la colisión.',1;

    DECLARE @Catalogo table(N int PRIMARY KEY, Id int UNIQUE);
    INSERT @Catalogo
    SELECT ROW_NUMBER() OVER(ORDER BY p.Codigo,p.IdProducto),p.IdProducto
    FROM dbo.Producto p JOIN dbo.Categoria c ON c.IdCategoria=p.IdCategoria
    WHERE p.Activo=1 AND c.Activo=1 AND p.Precio>0 AND p.Codigo LIKE N'BURDA-%';
    DECLARE @Productos int=@@ROWCOUNT;
    IF @Productos<10 THROW 52706,N'El catálogo activo es insuficiente para la demostración BB27.',1;

    DECLARE @IdPromocionProducto int=(SELECT Id FROM @Catalogo WHERE N=1);
    DECLARE @PromoVigente nvarchar(100)=CONCAT(N'BB27 | Promo académica semanal ',CONVERT(char(10),@Semana,23));
    INSERT dbo.Promocion(IdProducto,Nombre,PorcentajeDescuento,FechaInicio,FechaFin,Activo)
    SELECT @IdPromocionProducto,s.Nombre,s.Porcentaje,s.Inicio,s.Fin,1
    FROM (VALUES
        (@PromoVigente,10,DATEADD(hour,5,CAST(@Semana AS datetime2)),DATEADD(hour,5,CAST(DATEADD(day,7,@Semana) AS datetime2))),
        (N'BB27 | Promo académica histórica',15,DATEADD(day,-20,@DiaUtc),DATEADD(day,-13,@DiaUtc))
    ) s(Nombre,Porcentaje,Inicio,Fin)
    WHERE NOT EXISTS(SELECT 1 FROM dbo.Promocion d WHERE d.Nombre=s.Nombre);
    DECLARE @PromosNuevas int=@@ROWCOUNT;

    DECLARE @Etapas table(N int PRIMARY KEY, Estado nvarchar(20), Anterior nvarchar(20));
    INSERT @Etapas VALUES (0,N'Pendiente',NULL),(1,N'Confirmado',N'Pendiente'),
        (2,N'En preparación',N'Confirmado'),(3,N'Listo',N'En preparación'),(4,N'Entregado',N'Listo');
    DECLARE @Lote table(Id int PRIMARY KEY);
    DECLARE @Lineas dbo.TipoDetallePedido;
    DECLARE @N int=1,@Id int,@Cliente int,@Producto int,@Stock int,@Reposicion int,
        @Fecha datetime2,@FechaPago datetime2,@Metodo nvarchar(20),@Modalidad nvarchar(20),
        @Marca nvarchar(500),@Referencia nvarchar(100),@Estado nvarchar(20),@Etapa int;
    WHILE @N<=80
    BEGIN
        SET @Referencia=CONCAT(N'BB27-',RIGHT(CONCAT(N'000',@N),3));
        SET @Marca=CONCAT(@Prefijo,@Referencia);
        IF NOT EXISTS(SELECT 1 FROM dbo.Pedido WHERE Observaciones=@Marca)
            AND NOT EXISTS(SELECT 1 FROM dbo.Pago WHERE Referencia=@Referencia)
        BEGIN
            SET @Etapa=CASE WHEN @N BETWEEN 75 AND 79 THEN @N-75 WHEN @N IN (28,48,80) THEN 5 ELSE 4 END;
            SELECT @Estado=CASE WHEN @Etapa=5 THEN N'Cancelado' ELSE (SELECT Estado FROM @Etapas WHERE N=@Etapa) END;
            SET @Fecha=CASE WHEN @N>=73 THEN @DiaUtc
                WHEN @N>=57 THEN DATEADD(hour,12,DATEADD(day,-1-(@N-57)%6,@DiaUtc))
                ELSE DATEADD(hour,12,DATEADD(day,-7-(@N*13)%42,@DiaUtc)) END;
            -- A medianoche se acortan los intervalos del día actual para evitar fechas futuras.
            DECLARE @Paso int=CASE WHEN @N>=73 AND DATEDIFF(second,@DiaUtc,@Ahora)<1200 THEN 0 ELSE 60 END;
            IF @N>=73 AND @Paso>0 SET @Fecha=DATEADD(minute,-(90-@N),@Ahora);
            SET @FechaPago=DATEADD(second,4*@Paso,@Fecha);
            SET @Metodo=CASE @N%4 WHEN 0 THEN N'Efectivo' WHEN 1 THEN N'Tarjeta' WHEN 2 THEN N'Yappy' ELSE N'Transferencia' END;
            SET @Modalidad=CASE (@N/4+@N)%3 WHEN 0 THEN N'Local' WHEN 1 THEN N'Para llevar' ELSE N'Delivery' END;
            SELECT @Cliente=Id FROM @Clientes WHERE N=1+(@N-1)%@TotalClientes;
            SELECT @Producto=Id FROM @Catalogo WHERE N=CASE WHEN @N IN (73,74) THEN 1 ELSE 1+(@N-1)%@Productos END;
            SELECT @Stock=Stock FROM dbo.Producto WITH (UPDLOCK,HOLDLOCK) WHERE IdProducto=@Producto;
            IF @Stock<15
            BEGIN
                SET @Reposicion=30-@Stock;
                EXEC dbo.sp_Inventario_Movimiento @Producto,N'Entrada',@Reposicion,N'BB27 | Reposición académica',@Usuario;
            END;
            DELETE @Lineas;
            INSERT @Lineas VALUES(@Producto,1+@N%3,NULL);
            EXEC dbo.sp_Pedido_Registrar @Modalidad,@Lineas,@Cliente,@Usuario,@Marca,@Id OUTPUT,0;
            INSERT @Lote VALUES(@Id);
            UPDATE dbo.Pedido SET FechaPedido=@Fecha,MetodoPagoElegido=@Metodo WHERE IdPedido=@Id;
            -- Recalcula SOLO este pedido nuevo con las promociones vigentes en su fecha simulada.
            UPDATE d SET Descuento=ROUND(d.PrecioUnitario*ISNULL(x.Porcentaje,0)/100,2)*d.Cantidad
            FROM dbo.DetallePedido d
            OUTER APPLY (SELECT MAX(PorcentajeDescuento) AS Porcentaje FROM dbo.Promocion p
                WHERE p.IdProducto=d.IdProducto AND p.Activo=1 AND p.FechaInicio<=@Fecha AND @Fecha<p.FechaFin) x
            WHERE d.IdPedido=@Id;
            UPDATE dbo.Pedido SET Descuento=(SELECT SUM(d.Descuento) FROM dbo.DetallePedido d WHERE d.IdPedido=@Id)
            WHERE IdPedido=@Id;
            INSERT dbo.PedidoSeguimiento(Solicitud,IdPedido,Token) VALUES(NEWID(),@Id,CRYPT_GEN_RANDOM(32));
            INSERT dbo.Pago(IdPedido,FechaPago,FechaConfirmacion,MetodoPago,Monto,Referencia,Estado)
            SELECT @Id,@FechaPago,CASE WHEN @Etapa=4 THEN @FechaPago END,@Metodo,Total,@Referencia,
                   CASE WHEN @Etapa=4 THEN N'Confirmado' ELSE N'Pendiente' END
            FROM dbo.Pedido WHERE IdPedido=@Id AND Total>0;
            IF @Etapa=5 EXEC dbo.sp_Pedido_Cancelar @Id,N'BB27 | Cancelación académica',@Usuario;
            ELSE
            BEGIN
                UPDATE dbo.Pedido SET Estado=@Estado WHERE IdPedido=@Id;
                INSERT dbo.HistorialPedido(IdPedido,IdUsuario,EstadoAnterior,EstadoNuevo,Observaciones,FechaCambio)
                SELECT @Id,@Usuario,Anterior,Estado,N'BB27 | Simulación académica',DATEADD(second,N*@Paso,@Fecha)
                FROM @Etapas WHERE N BETWEEN 1 AND @Etapa ORDER BY N;
            END;
            UPDATE dbo.HistorialPedido SET FechaCambio=DATEADD(second,CASE WHEN EstadoNuevo=N'Cancelado' THEN 5*@Paso ELSE 0 END,@Fecha),
                Observaciones=COALESCE(Observaciones,N'BB27 | Simulación académica')
            WHERE IdPedido=@Id AND EstadoNuevo IN (N'Pendiente',N'Cancelado');
            SET @Agregados+=1;
        END
        ELSE IF NOT EXISTS(SELECT 1 FROM dbo.Pedido WHERE Observaciones=@Marca)
            THROW 52707,N'Un pago ya utiliza una referencia BB27 sin su pedido académico.',1;
        SET @N+=1;
    END;

    DECLARE @MesAnterior date=DATEADD(month,-1,@Mes);
    DECLARE @MetaCumplida decimal(12,2);
    SELECT @MetaCumplida=SUM(g.Monto) FROM dbo.Pago g JOIN dbo.Pedido p ON p.IdPedido=g.IdPedido
    WHERE g.Estado=N'Confirmado' AND p.Estado<>N'Cancelado'
      AND g.FechaConfirmacion>=DATEADD(hour,5,CAST(@MesAnterior AS datetime2))
      AND g.FechaConfirmacion<DATEADD(hour,5,CAST(@Mes AS datetime2));
    INSERT dbo.MetaVenta(IdUsuario,Nombre,TipoMeta,MontoObjetivo,FechaInicio,FechaFin,Activo)
    SELECT @Usuario,m.Nombre,m.Tipo,m.Monto,m.Inicio,m.Fin,1
    FROM (VALUES
        (CONCAT(N'BB27 | Semana académica ',CONVERT(char(10),@Semana,23)),N'Semanal',150.00,@Semana,DATEADD(day,6,@Semana)),
        (CONCAT(N'BB27 | Mes académico ',CONVERT(char(7),@Mes,23)),N'Mensual',550.00,@Mes,EOMONTH(@Mes)),
        (N'BB27 | Meta histórica de referencia',N'Mensual',ISNULL(@MetaCumplida,0),@MesAnterior,EOMONTH(@MesAnterior)),
        (N'BB27 | Meta histórica aspiracional',N'Mensual',ISNULL(@MetaCumplida,0)+500,@MesAnterior,EOMONTH(@MesAnterior))
    ) m(Nombre,Tipo,Monto,Inicio,Fin)
    WHERE m.Monto>0 AND NOT EXISTS(SELECT 1 FROM dbo.MetaVenta d WHERE d.Nombre=m.Nombre);
    DECLARE @MetasNuevas int=@@ROWCOUNT;

    IF EXISTS (
        SELECT 1 FROM @Lote lote JOIN dbo.Pedido p ON p.IdPedido=lote.Id
        OUTER APPLY (SELECT SUM(d.Subtotal) Bruto,SUM(d.Descuento) Descuento,SUM(d.Cantidad) Unidades
                     FROM dbo.DetallePedido d WHERE d.IdPedido=p.IdPedido) d
        OUTER APPLY (SELECT SUM(m.Cantidad) Unidades FROM dbo.MovimientoInventario m
                     WHERE m.IdPedido=p.IdPedido AND m.TipoMovimiento=N'Salida') s
        OUTER APPLY (SELECT SUM(m.Cantidad) Unidades FROM dbo.MovimientoInventario m
                     WHERE m.IdPedido=p.IdPedido AND m.TipoMovimiento=N'Devolucion') r
        OUTER APPLY (SELECT COUNT(*) N, SUM(g.Monto) Total, MIN(g.Estado) Estado, MIN(g.MetodoPago) Metodo
                     FROM dbo.Pago g WHERE g.IdPedido=p.IdPedido) g
        WHERE p.IdCliente IS NULL OR d.Bruto IS NULL OR d.Bruto<>p.Subtotal OR d.Descuento<>p.Descuento
           OR ISNULL(s.Unidades,0)<>d.Unidades
           OR ISNULL(r.Unidades,0)<>CASE WHEN p.Estado=N'Cancelado' THEN d.Unidades ELSE 0 END
           OR g.N<>CASE WHEN p.Total=0 THEN 0 ELSE 1 END
           OR (g.N>0 AND (g.Total<>p.Total OR g.Metodo<>p.MetodoPagoElegido OR g.Estado<>
                CASE p.Estado WHEN N'Entregado' THEN N'Confirmado' WHEN N'Cancelado' THEN N'Anulado' ELSE N'Pendiente' END))
           OR NOT EXISTS(SELECT 1 FROM dbo.HistorialPedido h WHERE h.IdPedido=p.IdPedido AND h.EstadoNuevo=p.Estado)
    ) THROW 52708,N'Falló la verificación comercial; se revierte el lote BB27.',1;
    COMMIT TRANSACTION;

    SELECT @Antes AS PedidosAntes,@Agregados AS PedidosAgregados,(SELECT COUNT(*) FROM dbo.Pedido) AS PedidosDespues,
        @ClientesNuevos AS ClientesAgregados,@PromosNuevas AS PromocionesAgregadas,@MetasNuevas AS MetasAgregadas;
    SELECT p.Estado,COUNT(*) AS Pedidos,SUM(p.Total) AS TotalPedidos,
        SUM(CASE WHEN p.FechaPedido>=@DiaUtc THEN 1 ELSE 0 END) AS Hoy,
        SUM(CASE WHEN p.FechaPedido>=DATEADD(day,-6,@DiaUtc) THEN 1 ELSE 0 END) AS UltimosSieteDias
    FROM dbo.Pedido p WHERE p.Observaciones LIKE @Prefijo+N'%' GROUP BY p.Estado ORDER BY p.Estado;
END TRY
BEGIN CATCH
    IF XACT_STATE()<>0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
