# Evidencias y alcance de la validación

La edición pública incluye un [comprobante con datos ficticios](Evidencias/Comprobante.pdf). Las capturas y los documentos originales de evaluación se conservan en el archivo local de la entrega.

Este documento resume el último estado verificable registrado en `PROGRESO.md`. Las pruebas automatizadas y compilaciones indicadas se ejecutaron en esta copia; las validaciones visuales, SQL y remotas que no tienen evidencia permanecen marcadas como pendientes.

## Resultados registrados

| Comprobación | Resultado verificado el 7 de diciembre de 2026 | Alcance que sí demuestra |
|---|---|---|
| Compilación | Debug y Release compilaron con cero errores y cero advertencias, SDK .NET 10.0.404. | Compilación de esta copia; no sustituye otra PC. |
| Pruebas base | 30/30 en Debug y Release antes de ampliar el caso SQL. | Reglas, persistencia JSON, validaciones, seguridad, herramientas y archivado. |
| Integración LocalDB | **31/31 en Debug y 31/31 en Release**, incluido el caso integral ampliado. | Aprovisionamiento/acceso/bloqueo, CRUD/reactivación, inventario, siete herramientas, pedido/pago/comprobante y archivado contra procedimientos SQL reales. |
| Interfaz programática | En Debug y Release: 6 Forms, 20 UserControls, 156 escenarios geométricos y cuatro contrastes. | Estructura y dimensiones lógicas; no sustituye revisión visual real. |
| Instalador autocontenido | Ejecutado correctamente en una instancia nueva. | 13 tablas, 15 FK, 25 CHECK, 48 procedimientos, 6 vistas y administrador con hashes/sal. |
| Datos SQL | 10 categorías, 40 productos, 30 clientes, 200 pedidos en 109 fechas (~3,5 meses), 200 detalles, 199 pagos, 200 historiales y 214 movimientos. | Cumplimiento del volumen/período y disponibilidad de casos para herramientas. |
| Integridad SQL | `DBCC CHECKCONSTRAINTS` sin infracciones; prueba pedido/pago con ROLLBACK y stock restaurado. | Restricciones y comportamiento transaccional local. |
| Factura | Contenido comprobado por las pruebas y PDF generado programáticamente. | No certifica impresión física ni revisión visual manual. |
| Operaciones remotas | Ninguna modificación ni acceso a Azure. | Azure continúa pendiente de validación autorizada. |

## Casos automatizados registrados

La salida íntegra de los nombres y resultados se conserva en la sección «Cierre nocturno verificado en Windows» de `PROGRESO.md`. El caso 31 lleva el nombre **«LocalDB: acceso, CRUD, siete herramientas, pedido y archivado»**. La prueba opcional se activa únicamente con `BURDABITE_QA_LOCAL=1` y exige credenciales de una instancia desechable; no imprime ni guarda la contraseña en el proyecto. Las salidas finales se guardaron en `Evidencias/Pruebas_Integracion_Debug.txt` y `Pruebas_Integracion_Release.txt`.

## Evidencias académicas que aún deben obtenerse

| Evidencia exigida o necesaria | Campo que debe completar el equipo |
|---|---|
| Identidad del negocio | [PENDIENTE: capturas reales del login y formulario principal con el logotipo definitivo.] |
| Cuatro operaciones | [PENDIENTE: capturas y resultado de agregar, consultar/seleccionar, actualizar y baja lógica en dos tablas; incluir reactivación y confirmación.] |
| Seguridad | [PENDIENTE: captura autorizada y redactada de la tabla Usuario, mostrando hashes y sal sin contraseña ni usuario en texto plano.] |
| Tres herramientas | [PENDIENTE: una captura real por cada herramienta seleccionada, con datos que activen su funcionamiento y responsable confirmado.] |
| Datos académicos | SQL: 200 pedidos/109 fechas en ~3,5 meses y JSON: 200 pedidos/90 días. Los resultados reales están en `Evidencias/Verificacion_Instalacion_SQL.txt`; faltan capturas del paquete final en otra PC. |
| Script y diagrama | Script único ejecutado en LocalDB; diagramas PNG/PDF generados. Falta revisión visual final por el equipo. |
| Segunda computadora | [PENDIENTE: equipo utilizado, fecha, pasos, restauración, compilación, ejecución y resultado real.] |
| Azure | [PENDIENTE: contraste de metadatos y resultados de contratos públicos/internos en el entorno autorizado, sin publicar secretos.] |
| Revisión visual | [PENDIENTE: DPI 100 %/125 %/150 %, 1366 × 768 y 1920 × 1080, tabulación, teclas, textos largos y desbordamientos.] |
| Impresión | [PENDIENTE: vista previa e impresión/PDF de un comprobante extenso, con totales, descuentos y paginación legibles.] |
| Presentación y defensa | [PENDIENTE: PPTX final, registro de ensayo de diez minutos, asistencia y conclusiones/aportes individuales reales.] |

## Validaciones técnicas pendientes

- Abrir y editar los seis formularios y veinte controles en Visual Studio Designer y repetir la revisión visual interactiva.
- Repetir `00_Instalacion_Local.sql` y `09_Pruebas_Integrales.sql` al probar el ZIP en otra computadora; ambos ya terminaron correctamente en esta estación.
- Contrastar los objetos remotos antes de preparar una migración y validar los contratos completos, TVP, permisos, concurrencia y reintentos en una copia autorizada.
- Repetir la restauración y compilación en una segunda computadora; la restauración local actual sí finalizó correctamente, pero no prueba la portabilidad por sí sola.
- Restaurar, compilar y ejecutar el paquete extraído en una segunda computadora.

## Limitaciones y mejoras futuras

- Para una distribución pública se recomienda una API intermedia que mantenga las credenciales SQL en el servidor, autorización por operación, límites de solicitudes y control de intentos centralizado.
- El bloqueo por tres intentos de la demostración vive en la instancia de acceso; no equivale a un control de seguridad distribuido.
- Delivery exige y conserva teléfono y dirección. La coordinación efectiva del reparto y la devolución de dinero de pagos confirmados continúan como procesos externos.
- El comprobante es comercial y no fiscal. Las imágenes deben copiarse a cada estación y el restablecimiento de credenciales aún requiere un procedimiento administrativo.
- Los datos anteriores sin descuento por línea limitan algunas agrupaciones de informes; la interfaz solicita otro rango o agrupación cuando corresponde.
- Ya existen borradores DOCX/PDF/PPTX y diagramas exportados. Antes de entregar deben completarse datos institucionales, responsables, conclusiones individuales y capturas aún pendientes; los archivos conservan avisos `[PENDIENTE]` para impedir una entrega accidental como versión final.
