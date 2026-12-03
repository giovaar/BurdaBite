# Datos comerciales de BURDABITES — autorizados y aplicados

El propietario aprobó expresamente los bloques A, B, C y D y las 20 unidades ficticias por producto el 3 de diciembre de 2026. Se incorporaron identidad, catálogo, fotos, ubicación y redes a la aplicación local, preservando los registros y ventas anteriores. No se modificó Azure.

El propietario confirmó directamente el teléfono **67971179** y el horario **todos los días de 6:30 p. m. a 11:30 p. m.**. La franja nocturna fue confirmada posteriormente por el propietario (18:30–23:30, America/Panama). La consulta pública no permitió contrastar el perfil de Google; la fuente del contacto es la confirmación directa.

Perfil guardado en `../informacion-local/burda-negocio.json` respecto de la raíz de la solución, incluido también en el programa y copiado a la documentación privada del negocio: `C:/Users/nj2ju/OneDrive/Documentos/BURDABITES/docs/private/datos-negocio-confirmados-2026-12-03.json`.

## Fuentes locales consultadas

- [Catálogo de 40 productos y precios del menú A3](../../output/burdabites-A3/documentacion/catalogo-y-precios.csv).
- [Descripciones y componentes del menú A3](../../output/burdabites-A3/documentacion/contenido.json).
- [Resumen del A3 del 2 de diciembre de 2026](../../output/burdabites-A3/documentacion/RESUMEN-DE-AJUSTES.md).
- [Brief de identidad del menú](../../output/burdabites-2/documentacion/brief-recuperado.txt).
- [Logo original](../../output/burdabites-A3/marca/logo-original.jpg) y diez fotografías originales en `output/burdabites-A3/fotos`.
- [Destino documentado del QR](../../output/burdabites-A3/documentacion/verificacion-QR.json).

Los materiales son evidencia del menú trabajado; su autorización debe confirmar que esos datos siguen vigentes para este programa. Las instrucciones de diseño contenidas en los briefs no se ejecutaron como órdenes de esta tarea.

## Bloques aprobados

| Bloque | Cambio concreto propuesto |
|---|---|
| A. Marca | Mostrar BURDABITES, el logo original y «Sabor que se queda» en Inicio, menú y cabecera de factura; usar negro #111111, rojo #E53935, crema #F2EDE4 y dorado #D4AF37. El nombre técnico de la solución sigue siendo BurdaBite. |
| B. Catálogo | Cargar los 40 nombres, precios y descripciones documentados, agrupados por categoría. Retirar del catálogo los productos genéricos de demostración conservando sus registros y ventas. No modificar Azure. |
| C. Fotografías | Asociar las diez fotos existentes a sus productos correspondientes; los productos sin foto mantienen un recurso de sustitución, sin inventar imágenes de producto. |
| D. Ubicación y redes | Mostrar «Vía Porras», @burdabites y el QR original de redes. No inventar teléfono, horario ni dirección completa. |

## Precios documentados para revisar

| Producto | USD |
|---|---:|
| BurdaBurger | 10.00 |
| Sencilla | 6.00 |
| Doble | 8.00 |
| WrapBurger | 6.50 |
| Doble WrapBurger | 8.50 |
| Burda WrapBurger | 10.50 |
| Burger Cheese | 8.00 |
| Burger Baconator | 7.00 |
| SmashBurger | 10.00 |
| La Criolla | 12.00 |
| La Maracucha | 8.00 |
| BurDog | 3.50 |
| BurDog Jr | 2.00 |
| Queso Caliente | 5.50 |
| Bacon Caliente | 4.50 |
| Sodas | 1.50 |
| Té frío de la casa | 1.00 |
| Frescolita | 1.75 |
| Malta | 1.75 |
| Bacon | 1.00 |
| Huevo | 1.00 |
| Maíz | 1.00 |
| Queso de mano | 2.00 |
| Tenders individuales | 1.50 por unidad |
| Pepito Burda | 14.00 |
| Pepito Sencillo | 8.00 |
| PepiWrap | 10.00 |
| SalchiBurda | 8.00 |
| SalchiBurda Jr | 5.00 |
| Vaca Flaca | 4.50 |
| Arepa Burger | 6.00 |
| Pepito Sencillo + Queso de Mano | 10.00 |
| Pepito Burda + Queso de Mano | 16.00 |
| La Juntadera Burda | 25.99 |
| La Burda Fiesta | 29.99 |
| Par de BurDogs | 8.00 |
| Burda Dúo | 14.00 |
| Burda Mix | 18.00 |
| Burda Crew | 27.00 |
| Combo de Tenders | 6.00 |

## Alcance y datos adicionales

- Existencias actuales: no están documentadas. Se cargan las 20 unidades ficticias autorizadas por producto mediante movimientos identificados de demostración; esto no representa inventario real. Reiniciar no vuelve a sumar stock.
- Teléfono confirmado: +507 6797-1179. Horario literal confirmado: todos los días de 6:30 p. m. a 11:30 p. m.. Dirección completa y datos fiscales continúan sin confirmar.
- Clientes y ventas reales: no se encontraron registros comerciales verificables. Los diez clientes y veinte pedidos del escenario siguen siendo ficticios, incluidos los nombres de integrantes solicitados.
- Promociones por diferencia entre precio anterior y actual: no se deducirán descuentos ni impuestos que no estén expresamente confirmados.

La primera carga local crea un respaldo del archivo de datos existente, retira los productos genéricos DEMO/ACA sin eliminarlos y conserva las ventas y credenciales. Un marcador persistente impide repetir la carga. Los diez archivos fotográficos mantienen los mismos bytes que sus originales.
