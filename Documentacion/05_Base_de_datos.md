# Base de datos

Los scripts 01–03 definen las doce tablas que se conocen localmente. PK indica llave primaria y FK indica llave foránea. Los tiempos de SQL se guardan en UTC.

| Tabla | Campos principales y reglas |
|---|---|
| Usuario | PK IdUsuario. NombreCompleto NVARCHAR(100), UsuarioHash BINARY(32) único, ContrasenaHash VARBINARY(64), Sal VARBINARY(32), Activo y FechaRegistro. |
| Categoria | PK IdCategoria. Nombre NVARCHAR(80) único, Descripcion NVARCHAR(250) y Activo. |
| Producto | PK IdProducto y FK IdCategoria. Codigo NVARCHAR(20) único, Nombre NVARCHAR(100), Descripcion NVARCHAR(500), Precio DECIMAL(10,2) positivo, Stock y StockMinimo no negativos, Imagen, Activo y FechaRegistro. |
| Cliente | PK IdCliente. Nombre, Telefono, Correo, Activo y FechaRegistro. |
| Pedido | PK IdPedido y FK opcionales a Cliente y Usuario. FechaPedido, Modalidad, Estado, Subtotal y Descuento DECIMAL(12,2), Total calculado y Observaciones. |
| DetallePedido | PK IdDetalle y FK a Pedido y Producto. Cantidad positiva, PrecioUnitario DECIMAL(10,2), Subtotal calculado, descuento de línea nullable incorporado por 05 y Observaciones. |
| Pago | PK IdPago y FK IdPedido. FechaPago, FechaConfirmacion nullable incorporada por 05, MetodoPago, Monto DECIMAL(12,2) positivo, Referencia y Estado. |
| MovimientoInventario | PK IdMovimiento y FK a Producto, Usuario y Pedido. TipoMovimiento, Cantidad positiva, StockAnterior, StockNuevo, Motivo y FechaMovimiento. |
| HistorialPedido | PK IdHistorial y FK a Pedido y Usuario. EstadoAnterior, EstadoNuevo, Observaciones y FechaCambio. |
| MetaVenta | PK IdMeta y FK IdUsuario. Nombre, TipoMeta, MontoObjetivo DECIMAL(12,2), fechas DATE, Activo y FechaRegistro. |
| Promocion | PK IdPromocion y FK IdProducto. Nombre, Descripcion, PorcentajeDescuento DECIMAL(5,2), vigencia y Activo. |
| PedidoSeguimiento | Solicitud UNIQUEIDENTIFIER como PK, IdPedido único como FK y Token BINARY(32) único. Propuesta 10. |
| Auditoria | PK IdAuditoria BIGINT y FK IdUsuario. Accion, TablaAfectada, IdRegistro, Descripcion, ValorAnterior, ValorNuevo y FechaAccion. |

```mermaid
erDiagram
    CATEGORIA ||--o{ PRODUCTO : agrupa
    PRODUCTO ||--o{ DETALLEPEDIDO : integra
    CLIENTE o|--o{ PEDIDO : solicita
    USUARIO o|--o{ PEDIDO : registra
    PEDIDO ||--o{ DETALLEPEDIDO : contiene
    PEDIDO ||--o| PEDIDOSEGUIMIENTO : identifica
    PEDIDO ||--o{ PAGO : recibe
    PEDIDO ||--o{ HISTORIALPEDIDO : registra
    USUARIO o|--o{ HISTORIALPEDIDO : modifica
    PRODUCTO ||--o{ MOVIMIENTOINVENTARIO : cambia
    USUARIO o|--o{ MOVIMIENTOINVENTARIO : registra
    PEDIDO o|--o{ MOVIMIENTOINVENTARIO : motiva
    USUARIO ||--o{ METAVENTA : crea
    PRODUCTO ||--o{ PROMOCION : recibe
    USUARIO o|--o{ AUDITORIA : genera
```

## Procedimientos identificados

| Operación | Referencia visible |
|---|---|
| Pedido público | `sp_BurgerBite_Menu`, `sp_BurgerBite_PedidoPublico` y `sp_BurgerBite_Seguimiento`. El registro usa `TipoDetallePedido` y delega en `sp_Pedido_Registrar`. |
| Pedido administrativo | `sp_Pedido_Listar`, `sp_Pedido_Detalle`, `sp_Pedido_Historial`, `sp_Pedido_CambiarEstado` y `sp_Pedido_Cancelar`. |
| Catálogos | Familias `sp_Categoria_*`, `sp_Producto_*` y `sp_Cliente_*` con Registrar, Listar, Modificar y Estado. |
| Inventario y pagos | `sp_Inventario_Movimiento`, `sp_Inventario_Listar`, `sp_Pago_Registrar` y `sp_Pago_Estado`. |
| Metas y reportes | `sp_MetaVenta_*`, `sp_EvolucionVentas`, `sp_InformeVentas`, `sp_EstadisticasProductos`, `sp_EstadisticasCategorias`, `sp_EstadisticasModalidad`, `sp_Alertas_Listar`, `sp_Dashboard` y `sp_ComprobantePedido`. |
| Importación | `sp_Producto_ImportarCSV` y tipo `dbo.TipoImportacionProducto`. El contrato propuesto define código, nombre, categoría, precio, descripción y mínimo. |

Las definiciones 04–06 son nuevas. Sus firmas se derivaron de las llamadas, pruebas y permisos guardados en 08–10. El 07 carga datos ficticios. Sigue pendiente compararlas con los metadatos autorizados de Azure.

## Cambios revisables

- 08 configura los roles y permisos sobre los contratos propuestos. La asignación de identidades se realiza por separado.
- 09 separa lotes que redeclaraban variables y detiene la ejecución al primer error bajo SQLCMD. Es una suite con escrituras y cambios de usuarios de prueba. Usar en una copia autorizada.
- 10 agrega `PedidoSeguimiento` y tres procedimientos de alcance público. Vincula pedidos nuevos a una solicitud y un token privado. Usa los parámetros de retorno del procedimiento 05 y deriva el catálogo de Producto, Categoria y Promocion. La confirmación pública devuelve ocho columnas: se agregaron `Modalidad` y `Observaciones` después de `Token` para conservar el contenido original cuando se reintenta una solicitud ya registrada.
- 11 solo consulta definiciones y metadatos. Permite recuperar contratos con una identidad autorizada y constituye el primer paso de inspección en SSMS.
- 12 propone procedimientos de promociones y de aprovisionamiento y lectura de verificadores de Usuario. Preserva `Descripcion` cuando C# omite ese parámetro y utiliza el error 50522 para indicar que ya existe un administrador inicial.
- 13 propone la lectura de conjuntos administrativos y auditoría. Concede la lectura del verificador y el estado de la cuenta a la identidad interna. Su lote quedó envuelto en una transacción con `XACT_ABORT`.
- 14 es un script estrictamente de solo lectura para ejecutar en SSMS después de 11 con las identidades pública, administrativa y de aprovisionamiento. Resume visibilidad y permiso `EXECUTE` de 21 procedimientos, permisos de dos TVP y los parámetros `@PedidoCreado` y `@EmitirResultado`.

La sintaxis se revisó localmente, sin afirmar ejecución de los scripts en una base local ni en Azure. Aplicar las propuestas 10, 12 o 13 sigue requiriendo contraste con los objetos reales, verificación en una copia aislada y autorización expresa. La compatibilidad con el servidor, los conjuntos de resultados, las transacciones y los permisos deben comprobarse antes de preparar una migración.
