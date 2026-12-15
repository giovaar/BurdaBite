# Manuales de BurdaBite

## Cliente

1. Abre **Menú** o presiona **Ctrl+M**. Usa el campo de búsqueda y el selector de categorías. El menú inicia con los productos disponibles y sus promociones vigentes. Usa la opción de incluir productos no disponibles para consultar agotados.
2. Agrega productos. En **Carrito** (**Ctrl+K**) ajusta cantidades, elimina líneas y elige Local, Para llevar o Delivery. Selecciona el método de pago y agrega observaciones si las necesitas. Desde el carrito vacío, **Explorar el menú** vuelve al catálogo.
3. Presiona **Confirmar pedido**. Revisa el número y el total definitivo. Conserva el código privado de seguimiento.
4. Abre **Seguimiento** (**Ctrl+S**) y consulta con el código privado. El pedido avanza por Pendiente, Confirmado, En preparación, Listo y Entregado. Cancelado es un estado final alternativo.
5. Si el sistema informa un error de Azure, pulsa el estado inferior o actualiza la cuenta desde **Conexión SQL…**. Si la confirmación quedó incierta, usa el botón **Reintentar confirmación** antes de realizar otro pedido.

Delivery solicita teléfono y dirección obligatorios. Corrige el campo resaltado y vuelve a confirmar. El carrito conserva los productos. Si ya se envió una solicitud y falta la confirmación, reintenta desde el carrito para conservar su identificador. El restaurante coordina el reparto. Los datos de entrega aparecen en el detalle y en el comprobante no fiscal.

## Administración

Entra desde el menú superior. Si falta la conexión administrativa, introduce tu cuenta SQL de aplicación y pulsa Probar y guardar. Después autentícate con tu usuario interno de BurdaBite. El enlace del diálogo permite cambiar la conexión SQL. Tras tres intentos fallidos, espera 30 segundos. Usa Cerrar sesión al terminar.

| Pantalla | Uso |
|---|---|
| Acceso | Introduce el usuario interno que te asignó el responsable. La casilla permite mostrar la contraseña. Tras tres fallos hay una espera de 30 segundos en la sesión. |
| Dashboard | Revisa ventas netas, entregados hoy, pedidos activos, productos e insumos por debajo del mínimo, agotados, metas vigentes y la gráfica de siete días. Un período sin ventas y un fallo de consulta tienen mensajes distintos. |
| Productos | Abre mostrando Disponibles. Consulta aparte Agotados o Deshabilitados, o elige Todos los productos, combinando categoría y búsqueda. Selecciona una fila y usa Retirar del catálogo (requiere confirmación), Reactivar producto o Reponer existencias. La retirada conserva el registro y los pedidos históricos. Reactivar requiere stock y categoría activa para permitir su compra. |
| Categorías y clientes | Usa Nuevo y Editar. Selecciona una fila para cambiar su estado y confirma la baja. Marca Mostrar desactivados para reactivar. |
| Inventario | Desde Existencias selecciona un producto, registra una entrada o salida y anota el motivo. Consulta el historial en su pestaña. |
| Pedidos | Consulta el cliente asociado al pedido y abre el detalle para ver productos, pagos e historial. Avanza al siguiente estado o cancela con motivo. La cancelación repone existencias. Imprimir factura abre una vista previa con detalle, descuentos y total; Elegir impresora e imprimir permite seleccionar impresora o PDF. |
| Cocina | Consulta las columnas por estado. Las tarjetas demoradas se distinguen por su fondo y el tiempo transcurrido. |
| Pagos | Selecciona el pedido. Registra Efectivo, Tarjeta, Yappy o Transferencia y luego confirma o anula el pago pendiente. |
| Promociones | Define producto, porcentaje y vigencia en hora de Panamá. Entre promociones concurrentes se aplica la de mayor porcentaje. |
| Metas | Crea metas diarias, semanales de siete días desde el inicio, mensuales de calendario o personalizadas. El logro usa cobros confirmados. |
| Estadísticas e informes | Filtra fechas, agrupa por producto, categoría o modalidad y exporta CSV. Si falta el descuento histórico por línea, muestra ventas brutas y unidades sin repartirlo; el neto por producto queda identificado como no disponible. Los totales por fecha y modalidad incluyen los importes originales de pedidos vigentes. Los cobros confirmados se consultan por su propia fecha. |
| Alertas | Revisa agotados, stock bajo y pedidos que superan el umbral de demora configurado (30 minutos inicialmente). |
| Configuración | Edita contacto, intervalo de cocina de 5–300 segundos y umbral de demora de 5–240 minutos; Guarda configuración aplica los tiempos y persiste los ajustes de Azure. El contacto aparece en Inicio y comprobantes. |
| Cerrar sesión | Cierra la gestión y revoca la sesión administrativa de la aplicación. |

Los pagos se registran administrativamente. Para devoluciones de pagos confirmados, el restaurante sigue su proceso externo. El comprobante es comercial y carece de validez fiscal. Los productos tienen entradas, salidas, ajustes y devoluciones. Los insumos tienen entradas y ajustes con historial propio. Una disminución de insumo se registra con un ajuste de saldo. Las recetas son estimaciones académicas y su consumo se ajusta manualmente.
