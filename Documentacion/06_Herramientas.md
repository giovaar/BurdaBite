# Siete herramientas académicas

| Herramienta | Funcionamiento |
|---|---|
| Evolución de ventas | Informes y evolución permite elegir fechas y ver ventas netas, pedidos y cobros confirmados por día. Las ventas se agrupan por fecha del pedido y los cobros por fecha de confirmación. |
| Informe y CSV | Presenta filas agrupadas con pedidos, unidades, bruto, descuento, neto y cobros. La exportación usa UTF-8 con BOM, comas, punto decimal y comillas escapadas. Agrega un prefijo de texto a celdas con indicadores de fórmula. |
| Metas comerciales | Calcula monto alcanzado con cobros confirmados del periodo y presenta diferencia, porcentaje y estado de la meta. |
| Estadísticas | Agrupa por producto, categoría o modalidad, con barras y tablas. Abre Unidades vendidas por producto, con cantidades enteras; Ventas netas conserva los montos. Informa cuando no hay ventas. Bruto es el valor antes del descuento. Neto es el valor descontado. Los cobros de pedidos con varios productos carecen de asignación por línea. |
| Alertas | Identifica stock cero, stock igual o inferior al mínimo y pedidos activos a partir de 30 minutos. |
| Factura / comprobante | Pedidos → Imprimir factura usa `PrintDocument`, `PrintPreviewDialog` y `PrintDialog`. Incluye BurdaBite, número, fecha, cliente cuando está asociado, productos, cantidades, precios, descuentos, total, estado y pagos. Permite elegir impresora y vuelve a comenzar en la primera página al imprimir. El texto indica que carece de validez fiscal. |
| Importación CSV | Revisa encabezados, catálogo de categorías activas, códigos únicos, cantidades de campos, precios y stock mínimo. Muestra vista previa. Revalida dentro de una operación atómica. |

## Formato de importación

```csv
Codigo,Nombre,Categoria,Precio,Descripcion,StockMinimo
BEB-001,"Limonada, 12 oz",Bebidas,2.50,"Limón y hielo",4
```

Usa UTF-8, comas y separador decimal de punto. El importador admite comillas, comas y saltos de línea dentro de campos con comillas mediante `TextFieldParser`. El archivo incorpora productos nuevos con stock cero. Registra las existencias iniciales desde Inventario. En ejecución normal las herramientas usan Azure SQL. La integración con estos contratos se comprobó en LocalDB. El responsable debe cotejar los permisos efectivos en Azure. En datos anteriores que solo contienen descuento total, los informes por producto o categoría muestran bruto y unidades, dejan el neto sin informar y explican que no se distribuye el descuento.

## Tecnologías elegidas

- Microsoft.Data.SqlClient para ADO.NET en Windows y Azure SQL.
- TextFieldParser para importar CSV con un lector de campos delimitados de .NET.
- Control WinForms dibujado con GDI+ para barras de ventas y pedidos.
- PrintDocument para renderizar la vista previa de comprobantes.

Cada integrante debe identificar qué herramientas trabajó en el parcial. La confirmación de la herramienta inédita para todo el equipo queda pendiente.
