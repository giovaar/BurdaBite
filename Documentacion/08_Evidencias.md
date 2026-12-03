# Evidencias y alcance de la validación

Este documento resume el último estado verificable registrado en `PROGRESO.md`. Las pruebas automatizadas y compilaciones indicadas se ejecutaron en esta copia; las validaciones visuales, SQL y remotas que no tienen evidencia permanecen marcadas como pendientes.

## Resultados registrados

| Comprobación | Resultado registrado | Alcance que sí demuestra |
|---|---|---|
| Compilación Debug y Release | Cero errores y cero advertencias el 3 de diciembre de 2026, con SDK .NET 10.0.401, restauración NuGet y `TargetPlatformDisplayName=Windows`. | Que la solución compiló en este entorno y configuración; no sustituye la restauración en otra PC. |
| Pruebas de servicios | 26/26 aprobadas en Debug y Release. | Incluye catálogo comercial autorizado, respaldo exacto del historial anterior, carga única, existencias conservadas tras reiniciar, perfil confirmado y precios documentados, además de las reglas anteriores. |
| Interfaz programática | En Debug y Release: filtros combinados de productos, reposición, reactivación y carga del gráfico correctos; 6 Forms, 20 UserControls, 156 escenarios geométricos, cuatro pares de contraste y atajos del acceso. | Estructura, comportamiento de esos controles y dimensiones lógicas; no sustituye la revisión visual real. |
| Factura | Contenido comprobado por las pruebas. La comprobación gráfica se interrumpió porque no finalizó. | Vista previa y salida a impresora/PDF pendientes de comprobación manual; no se certifica impresión física. |
| Diagnóstico CLI | Los modos público y administrativo informaron por separado que la conexión no estaba configurada. | Separación del diagnóstico por identidad; no demuestra conectividad ni permisos de Azure. |
| Sintaxis SQL | Registro anterior: ScriptDom analizó 14 archivos SQL y el instalador con sus archivos incluidos, sin errores sintácticos. Los cambios SQL de esta ronda aún requieren repetir el análisis. | Lectura sintáctica local; no demuestra ejecución, transacciones ni permisos. |
| Operaciones remotas | Ninguna modificación remota y ningún acceso a credenciales. | El estado de Azure continúa pendiente de validación autorizada. |

## Casos automatizados registrados

El ejecutable `BurdaBite.Tests` contiene y reporta los dieciséis casos siguientes:

```text
OK  Catálogo y separación de permisos
OK  Configuración de cuenta, hash y bloqueo
OK  Promociones, stock, idempotencia y seguimiento
OK  Pagos, cocina, informes y metas
OK  Cancelación, devolución y alertas
OK  Importación transaccional y exportación segura
OK  Persistencia y cierre de sesión
OK  Ajustes de inventario y auditoría persistente
OK  Pedidos simultáneos y referencia de pago única
OK  Escenario académico y alertas de demora
OK  Escenario académico conserva la hora de Panamá
OK  Escenario académico genera referencias de pago únicas
OK  Informes rechazan agrupaciones desconocidas
OK  CSV con encabezado mal formado devuelve error de negocio
OK  Transiciones de cocina validan el motivo sin persistir cambios
OK  Diagnóstico y separación de conexiones
16 pruebas aprobadas.
```

La salida se reprodujo en Debug y Release durante esta ronda. Para usarla como anexo de entrega, **[PENDIENTE: guardar la salida fechada de la versión final empaquetada, sin alterarla]**.

## Evidencias académicas que aún deben obtenerse

| Evidencia exigida o necesaria | Campo que debe completar el equipo |
|---|---|
| Identidad del negocio | [PENDIENTE: capturas reales del login y formulario principal con el logotipo definitivo.] |
| Cuatro operaciones | [PENDIENTE: capturas y resultado de agregar, consultar/seleccionar, actualizar y baja lógica en dos tablas; incluir reactivación y confirmación.] |
| Seguridad | [PENDIENTE: captura autorizada y redactada de la tabla Usuario, mostrando hashes y sal sin contraseña ni usuario en texto plano.] |
| Tres herramientas | [PENDIENTE: una captura real por cada herramienta seleccionada, con datos que activen su funcionamiento y responsable confirmado.] |
| Datos académicos | [PENDIENTE: evidencia de diez registros por cada catálogo y 40 movimientos en un intervalo de dos a cinco meses.] |
| Script y diagrama | [PENDIENTE: ejecución completa del script único final en una base local desechable y diagrama exportado que coincida con ese script.] |
| Segunda computadora | [PENDIENTE: equipo utilizado, fecha, pasos, restauración, compilación, ejecución y resultado real.] |
| Azure | [PENDIENTE: contraste de metadatos y resultados de contratos públicos/internos en el entorno autorizado, sin publicar secretos.] |
| Revisión visual | [PENDIENTE: DPI 100 %/125 %/150 %, 1366 × 768 y 1920 × 1080, tabulación, teclas, textos largos y desbordamientos.] |
| Impresión | [PENDIENTE: vista previa e impresión/PDF de un comprobante extenso, con totales, descuentos y paginación legibles.] |
| Presentación y defensa | [PENDIENTE: PPTX final, registro de ensayo de diez minutos, asistencia y conclusiones/aportes individuales reales.] |

## Validaciones técnicas pendientes

- Abrir y editar los seis formularios y veinte controles en Visual Studio Designer y repetir la revisión visual interactiva.
- Ejecutar `00_Instalacion_Local.sql` y `09_Pruebas_Integrales.sql` únicamente en una base local desechable; esos resultados todavía no están registrados como aprobados.
- Contrastar los objetos remotos antes de preparar una migración y validar los contratos completos, TVP, permisos, concurrencia y reintentos en una copia autorizada.
- Ejecutar la auditoría de dependencias en un entorno con acceso a NuGet; la compilación registrada reutilizó activos existentes.
- Restaurar, compilar y ejecutar el paquete extraído en una segunda computadora.

## Limitaciones y mejoras futuras

- Para una distribución pública se recomienda una API intermedia que mantenga las credenciales SQL en el servidor, autorización por operación, límites de solicitudes y control de intentos centralizado.
- El bloqueo por tres intentos de la demostración vive en la instancia de acceso; no equivale a un control de seguridad distribuido.
- Delivery exige y conserva teléfono y dirección. La coordinación efectiva del reparto y la devolución de dinero de pagos confirmados continúan como procesos externos.
- El comprobante es comercial y no fiscal. Las imágenes deben copiarse a cada estación y el restablecimiento de credenciales aún requiere un procedimiento administrativo.
- Los datos anteriores sin descuento por línea limitan algunas agrupaciones de informes; la interfaz solicita otro rango o agrupación cuando corresponde.
- Los documentos Word, PDF y PowerPoint, los diagramas exportados, las capturas y las conclusiones individuales siguen pendientes de material real.
