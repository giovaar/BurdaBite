# Manuales de BurdaBite

## Cliente

1. Abre **Menú** o presiona **Ctrl+M**. Usa el campo de búsqueda y el selector de categorías. El catálogo solo muestra productos disponibles con existencias y sus precios promocionales vigentes. Los agotados se consultan aparte en Administración → Productos → Agotados.
2. Agrega productos. En **Carrito** (**Ctrl+K**) ajusta cantidades, elimina líneas, elige Local, Para llevar o Delivery e indica observaciones. Puedes seleccionar un cliente local, escribir un nombre nuevo o dejar Consumidor final. El total y Confirmar pedido permanecen visibles mientras desplazas los campos.
3. Presiona **Confirmar pedido**. Revisa el número y el total definitivo. Conserva el código privado de seguimiento.
4. Abre **Seguimiento** (**Ctrl+S**) y consulta con el código privado. El pedido avanza por Pendiente, Confirmado, En preparación, Listo y Entregado. Cancelado es un estado final alternativo.
5. Si el sistema informa un error de Azure, usa **Reconectar**. Si la confirmación quedó incierta, usa el botón **Reintentar confirmación** antes de realizar otro pedido.

Delivery solicita teléfono y dirección obligatorios, que se guardan en el pedido y se muestran en su detalle y factura. La coordinación del reparto queda a cargo del restaurante. Los clientes nuevos con nombre se registran en demostración local; el modo conectado conserva los datos escritos en las observaciones sin cambiar el contrato SQL.

## Administración local

| Pantalla | Uso |
|---|---|
| Acceso | Elige un usuario y una contraseña larga en la primera ejecución. La casilla permite mostrar la contraseña. Tras tres fallos hay una espera de 30 segundos en la sesión. |
| Dashboard | Revisa ventas netas, pedidos, clientes, stock, evolución semanal y productos destacados. |
| Productos | Abre mostrando Disponibles. Consulta aparte Agotados o Deshabilitados, o elige Todos los productos, combinando categoría y búsqueda. Selecciona una fila y usa Retirar del catálogo (requiere confirmación), Reactivar producto o Reponer existencias. La retirada conserva el registro y los pedidos históricos. Reactivar requiere stock y categoría activa para permitir su compra. |
| Categorías y clientes | Usa Nuevo y Editar. Selecciona una fila para cambiar su estado y confirma la baja. Marca Mostrar desactivados para reactivar. |
| Inventario | Desde Existencias selecciona un producto, registra una entrada o salida y anota el motivo. Consulta el historial en su pestaña. |
| Pedidos | Consulta el cliente de los pedidos de demostración y abre el detalle para ver productos, pagos e historial. Avanza al siguiente estado o cancela con motivo. La cancelación repone existencias. Imprimir factura abre una vista previa con detalle, descuentos y total; Elegir impresora e imprimir permite seleccionar impresora o PDF. |
| Cocina | Consulta las columnas por estado. Las tarjetas demoradas se distinguen por su fondo y el tiempo transcurrido. |
| Pagos | Selecciona el pedido. Registra Efectivo, Tarjeta, Yappy o Transferencia y luego confirma o anula el pago pendiente. |
| Promociones | Define producto, porcentaje y vigencia en hora de Panamá. Entre promociones concurrentes se aplica la de mayor porcentaje. |
| Metas | Crea metas diarias, semanales de siete días desde el inicio, mensuales de calendario o personalizadas. El logro usa cobros confirmados. |
| Estadísticas e informes | Filtra fechas, agrupa por producto, categoría o modalidad y exporta CSV. Estadísticas abre Unidades vendidas, un gráfico de barras por producto; Ventas netas muestra los montos. Sin ventas se muestra un mensaje. Se excluyen pedidos cancelados. |
| Alertas | Revisa agotados, stock bajo y pedidos que superan el umbral de demora configurado (30 minutos inicialmente). |
| Configuración | Edita contacto, intervalo de cocina de 5–300 segundos y umbral de demora de 5–240 minutos; Guarda configuración aplica los tiempos y persiste los ajustes de esta estación. El contacto aparece en Inicio y facturas. Cargar 10 clientes y 20 pedidos sigue siendo una carga ficticia única e independiente del escenario académico. |
| Cerrar sesión | Cierra la gestión y revoca la sesión administrativa de la aplicación. |

Los pagos se registran administrativamente. Para devoluciones de pagos confirmados, el restaurante debe seguir su proceso externo. El comprobante de demostración es comercial y carece de validez fiscal.
