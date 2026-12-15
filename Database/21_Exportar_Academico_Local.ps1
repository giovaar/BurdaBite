param(
    [Parameter(Mandatory)][string]$Destino,
    [ValidatePattern('^[\w-]+$')][string]$Instancia = 'MSSQLLocalDB'
)
$ErrorActionPreference = 'Stop'
if (Test-Path -LiteralPath $Destino) { throw 'Elige un archivo nuevo para la carga privada.' }
$conexion = New-Object System.Data.SqlClient.SqlConnection "Server=(localdb)\$Instancia;Database=BurgerBite_Demo;Integrated Security=True;Connect Timeout=8;"
try {
    $conexion.Open()
    $comando = $conexion.CreateCommand()
    $comando.CommandText = @'
SET NOCOUNT ON;
IF CONVERT(int,SERVERPROPERTY('IsLocalDB'))<>1 OR DB_NAME()<>N'BurgerBite_Demo'
    THROW 52100,N'La exportación requiere el origen académico local.',1;
SELECT CONVERT(nvarchar(max),(
 SELECT
  N'BurdaBite-Demo-2026-12' origen,
  JSON_QUERY((SELECT IdCliente id FROM dbo.Cliente WHERE Activo=1 AND
      EXISTS(SELECT 1 FROM dbo.Pedido p WHERE p.IdCliente=Cliente.IdCliente AND p.Observaciones=N'Pedido ficticio de demostración')
      FOR JSON PATH)) clientes,
  JSON_QUERY((SELECT p.Codigo codigo,p.Stock stock FROM dbo.Producto p WHERE p.Activo=1 AND p.Codigo LIKE N'BURDA-%' FOR JSON PATH)) productos,
  JSON_QUERY((SELECT Nombre nombre, Unidad unidad, Existencia existencia, Minimo minimo, Activo activo
      FROM dbo.Insumo FOR JSON PATH)) insumos,
  JSON_QUERY((SELECT p.Codigo codigo,i.Nombre insumo,r.Cantidad cantidad
      FROM dbo.RecetaInsumo r JOIN dbo.Insumo i ON i.IdInsumo=r.IdInsumo
      JOIN dbo.Producto p ON p.IdProducto=r.IdProducto WHERE p.Codigo LIKE N'BURDA-%' FOR JSON PATH)) recetas,
  JSON_QUERY((SELECT p.IdPedido id, p.IdCliente cliente, p.FechaPedido fecha,p.Modalidad modalidad,p.Estado estado,
      p.Subtotal subtotal,p.Descuento descuento,p.Archivado archivado,p.MetodoPagoElegido metodo,
      JSON_QUERY((SELECT pr.Codigo codigo,d.Cantidad cantidad,d.PrecioUnitario precio,d.Descuento descuento
        FROM dbo.DetallePedido d JOIN dbo.Producto pr ON pr.IdProducto=d.IdProducto
        WHERE d.IdPedido=p.IdPedido ORDER BY pr.Codigo FOR JSON PATH)) detalles,
      JSON_QUERY((SELECT FechaPago fecha,MetodoPago metodo,Monto monto,Estado estado,FechaConfirmacion confirmacion
        FROM dbo.Pago WHERE IdPedido=p.IdPedido ORDER BY IdPago FOR JSON PATH)) pagos,
      JSON_QUERY((SELECT FechaCambio fecha,EstadoAnterior anterior,EstadoNuevo nuevo
        FROM dbo.HistorialPedido WHERE IdPedido=p.IdPedido ORDER BY IdHistorial FOR JSON PATH)) historial
      FROM dbo.Pedido p WHERE p.Observaciones=N'Pedido ficticio de demostración'
        AND p.Estado IN (N'Entregado',N'Cancelado')
        AND EXISTS (SELECT 1 FROM dbo.DetallePedido WHERE IdPedido=p.IdPedido)
        AND NOT EXISTS (SELECT 1 FROM dbo.DetallePedido d JOIN dbo.Producto pr ON pr.IdProducto=d.IdProducto
                        WHERE d.IdPedido=p.IdPedido AND pr.Codigo NOT LIKE N'BURDA-%')
      FOR JSON PATH)) pedidos,
  JSON_QUERY((SELECT p.Codigo codigo,a.Nombre nombre,a.PorcentajeDescuento porcentaje,a.FechaInicio inicio,a.FechaFin fin,a.Activo activo
      FROM dbo.Promocion a JOIN dbo.Producto p ON p.IdProducto=a.IdProducto
      WHERE a.Nombre=N'Promoción ficticia' AND p.Codigo LIKE N'BURDA-%' FOR JSON PATH)) promociones,
  JSON_QUERY((SELECT Nombre nombre,TipoMeta tipo,MontoObjetivo monto,FechaInicio inicio,FechaFin fin,Activo activo
      FROM dbo.MetaVenta WHERE Nombre=N'Ventas de la semana' FOR JSON PATH)) metas
 FOR JSON PATH, WITHOUT_ARRAY_WRAPPER));
'@
    $json = [string]$comando.ExecuteScalar()
    if ([string]::IsNullOrWhiteSpace($json)) { throw 'La consulta local no produjo datos.' }
    # El lote generado solo rellena una tabla temporal de la sesión. No contiene nombres ni contactos.
    $sentencia = "INSERT #CargaAcademica (Contenido) VALUES (N'" + $json.Replace("'", "''") + "');"
    [IO.File]::WriteAllText($ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Destino),
        $sentencia, [Text.UTF8Encoding]::new($true))
    Write-Output 'Carga académica anonimizada generada para SSMS.'
}
finally {
    $conexion.Dispose()
}
