# Progreso de BurdaBite

## Confirmación de horario nocturno — 3 de diciembre de 2026

El propietario confirmó **todos los días de 6:30 p. m. a 11:30 p. m.** (18:30–23:30, America/Panama). Se sincronizaron el perfil incluido, la información compartida y el archivo privado del negocio. El inicio local corrige únicamente el horario anterior del contacto guardado, sin recargar el catálogo ni cambiar las existencias o los demás ajustes.

## Identidad y catálogo autorizados de BURDABITES — 3 de diciembre de 2026

- Aprobados por el propietario los cuatro bloques de identidad, catálogo, fotografías y ubicación/redes, con stock ficticio de 20 unidades por producto. Se incluyeron 40 productos y sus precios/descripciones del A3, diez fotos originales, logo original y QR. Las fotos conservan sus bytes originales. La interfaz comercial usa BURDABITES, «Sabor que se queda» y la paleta del menú aprobado; el nombre técnico de la solución se conserva.
- La carga local es atómica e idempotente: crea un respaldo del JSON anterior, conserva credenciales, pedidos y productos anteriores, deshabilita únicamente los genéricos DEMO/ACA y agrega las existencias ficticias mediante movimientos identificados. Reiniciar no repone unidades ni sobrescribe ajustes posteriores. No se ejecutan migraciones ni cambios de Azure.
- El propietario confirmó 67971179 y «todos los días de 6:30 a 11:30». Se guardaron literalmente en `../informacion-local/burda-negocio.json`, en el recurso incluido del programa y en `C:/Users/nj2ju/OneDrive/Documentos/BURDABITES/docs/private/datos-negocio-confirmados-2026-12-03.json`, sin modificar BURDA HUB. El perfil de Google no se pudo contrastar mediante la consulta disponible; falta aclarar la franja a. m./p. m.
- La aplicación ejecutada mostró teléfono, horario, ubicación, logo y catálogo/fotos reales. El QR se presenta sobre blanco para conservar el contraste de su PNG transparente. El pie distingue catálogo comercial de stock y ventas de demostración. La factura incorpora marca, eslogan y logo original; impresión física continúa pendiente.
- Verificación: Debug y Release sin errores ni advertencias; 26 pruebas de negocio aprobadas en ambas configuraciones, incluidas conservación del respaldo e historial, carga única y existencias después de reiniciar. La verificación de interfaz conserva 6 Forms, 20 UserControls, 156 escenarios y cuatro contrastes correctos. No se hicieron commits ni push.

## Cinco mejoras aprobadas y propuesta de datos reales — 3 de diciembre de 2026

- El carrito separa los campos desplazables del cierre fijo con total y Confirmar pedido. Se conservan ambos visibles en los seis tamaños lógicos de la prueba de interfaz. Se revisó visualmente en una ventana de 1122 × 650.
- Tarjetas del menú más compactas, con precio destacado y tres columnas en la ventana probada. Se priorizan platos principales y combos antes de bebidas y adicionales. Las fotografías comerciales siguen pendientes de autorización; se conserva el soporte de imágenes y el recurso de sustitución.
- Configuración permite editar contacto, intervalo de cocina (5–300 segundos) y demora (5–240 minutos). Los ajustes de estación se guardan en `configuracion.local.json`, se aplican al temporizador y alertas y se reflejan en Inicio y facturas. Leer/guardar desde administración exige sesión. El Designer no lee ni escribe archivos.
- Pedidos normales admiten selección de cliente local o nombre nuevo y Consumidor final. Delivery exige teléfono y dirección. La asociación, teléfono y dirección se conservan en pedido, detalle y factura. Reintentar el mismo GUID no duplica cliente, pedido ni stock.
- En modo conectado los datos escritos del cliente viajan en las observaciones existentes y se recuperan al leer el pedido. Se conserva el contrato SQL y su límite de 500 caracteres, con validación sin truncamiento. No se enumeran clientes administrativos remotos desde el menú público. No se probó conectividad real ni se modificó Azure.
- Se localizaron fuentes comerciales previas del mismo espacio de trabajo: catálogo A3 de 40 productos, descripciones, diez fotos, logo, eslogan «Sabor que se queda», Vía Porras, @burdabites y QR de redes. La propuesta `Documentacion/14_Propuesta_Datos_Reales.md` contiene precios y cuatro bloques de autorización. Esos datos todavía no se aplicaron al programa. Stock, teléfono, horario y datos fiscales requieren información adicional.
- Verificación: compilaciones Debug y Release sin errores ni advertencias; 24 pruebas de negocio, filtros, reposición, reactivación, gráfico, ajustes y cierre fijo del carrito. Se mantienen 6 Forms, 20 UserControls, 156 escenarios geométricos y cuatro contrastes. La revisión gráfica no confirmó ventas ni modificó datos comerciales.

## Agotados fuera del menú y revisión de uso — 3 de diciembre de 2026

- El catálogo público filtra productos con stock cero tanto en demostración como en los resultados del modo conectado, sin cambiar SQL remoto. El menú y sus categorías se construyen únicamente con los productos disponibles; si no queda ninguno se muestra un mensaje explícito. Al reponer existencias reaparecen los productos activos con categoría activa.
- Administración → Productos abre en Disponibles. Agotados y Deshabilitados se consultan por separado; Todos los productos continúa disponible. Se conservan los registros y pedidos.
- Al ejecutar la aplicación se detectó Inicio vacío: el Designer agregaba `portada` antes de crearla. Se adelantó su inicialización y se añadió una comprobación de que pertenece al formulario. Se verificó visualmente la portada corregida.
- Verificación: Debug y Release sin errores ni advertencias; 20 pruebas de negocio aprobadas en ambas configuraciones; comprobación de filtros, reposición, reactivación, gráfico, 6 Forms, 20 UserControls, 156 escenarios y cuatro contrastes en ambas configuraciones. El caso de reposición también verifica desaparición al agotar la última unidad, conservación administrativa y catálogo completamente vacío.
- Revisión manual mediante la aplicación ejecutada: Inicio, menú, resumen del pedido y carrito con una limonada añadida temporalmente. No se confirmó ninguna venta. La aplicación actualizada quedó abierta en Inicio; sin cambios remotos, commits ni push.
- Sugerencias pendientes de implementación: mantener Confirmar pedido y total visibles sin desplazar el panel del carrito; destacar el precio y compactar tarjetas; dar prioridad a platos principales y combos sobre adicionales y bebidas; permitir editar contacto y parámetros operativos desde Configuración; asociar un cliente opcional a los pedidos normales y solicitar dirección cuando se use Delivery.

## Productos, ventas, factura y clientes de demostración — 3 de diciembre de 2026

- Productos permite filtrar Todos, Disponibles, Agotados y Deshabilitados junto con categoría y búsqueda. Retirar del catálogo solicita confirmación, conserva el registro y los pedidos; Reactivar producto recupera su estado. Reponer existencias reutiliza el formulario de movimientos de inventario. El menú se actualiza al volver de administración.
- Estadísticas abre un gráfico de unidades vendidas por producto, con cantidades enteras, filtro de fechas y mensaje sin ventas. Se mantienen el gráfico de ventas netas y las agrupaciones existentes; los cancelados se excluyen.
- Pedidos → Imprimir factura conserva la vista previa nativa y agrega selección de impresora. Incluye marca, número, fecha, cliente si está asociado, detalle, descuentos, total, estado y pagos, identificado como comprobante no fiscal.
- Configuración → Cargar 10 clientes y 20 pedidos incorpora a Nestor Martinez, Giovanny Arpaia, David Delgado, Luis Chung y seis clientes ficticios adicionales. Cada cliente tiene dos pedidos, con varios productos, fechas, cantidades, descuentos y estados de pago. Usa movimientos de inventario y un indicador persistente para evitar recargas. Es independiente del escenario académico anterior.
- La asociación cliente/pedido se conserva en JSON local con valores opcionales compatibles con registros anteriores. No se cambiaron los contratos SQL ni se abrieron conexiones remotas. Sin commits ni push.

### Verificación de esta entrega

| Comprobación | Resultado |
|---|---|
| Compilación Debug y Release | 0 errores y 0 advertencias, SDK 10.0.401. |
| Pruebas de negocio | 20/20 en Debug y Release: conservación de pedidos al retirar/reactivar, reposición, carga única y persistencia de clientes/pedidos, cálculo de unidades sin cancelados y contenido de factura compatible con registros anteriores. |
| Interfaz programática | En Debug y Release: filtros combinados, reposición, reactivación y carga del gráfico comprobados; 6 Forms, 20 UserControls, 156 escenarios geométricos y cuatro combinaciones de contraste correctos. |
| Impresión | Contenido de la factura comprobado automáticamente. La comprobación gráfica de impresión no terminó y se interrumpió; vista previa y salida a impresora/PDF requieren verificación manual en Windows. |

Para probar: carga los clientes desde Configuración; usa Productos para retirar/reactivar y reponer; consulta Estadísticas → Unidades vendidas y Pedidos → Imprimir factura. Los datos de muestra solo se cargan cuando se pulsa su botón en demostración local.

## Renombrado oficial y publicación — 29 de noviembre de 2026

- El nombre comercial y técnico oficial es **BurdaBite**. Se renombraron la solución, el archivo de inicio, los cinco proyectos y sus carpetas, los namespaces, las referencias, los textos de la interfaz, las pruebas, los comandos y la documentación.
- Se conservaron los seis Forms, los veinte UserControls, sus parciales Designer y el recurso RESX. La restauración NuGet se repitió correctamente con las nuevas rutas.
- Se mantienen por compatibilidad las variables `BURGERBITE_*`, la base `BurgerBite_Dev`, los nombres de bases locales desechables y los procedimientos, triggers, usuarios y roles SQL existentes. No se abrieron conexiones ni se modificó Azure.
- La copia local no tenía metadatos Git. El repositorio remoto existente `giovaar/BurgerBite` es privado y contenía un único commit inicial con README y .gitignore; sus dos blobs fueron inspeccionados sin coincidencias de credenciales. El destino autorizado es `giovaar/BurdaBite`, con `main` estable y `develop` para integración.
- Se amplió `.gitignore` para salidas, estado de IDE, temporales, configuraciones privadas, datos demo y respaldos. Se inspeccionaron 112 archivos de texto candidatos sin contraseñas, tokens, claves ni cadenas con credenciales; no se detectaron archivos `.env` privados, bases, respaldos ni datos demo en el contenido publicable.

### Verificación del renombrado

| Comprobación | Resultado |
|---|---|
| Restauración | Los cinco proyectos restaurados con las rutas BurdaBite. |
| Compilación Debug | 0 errores y 0 advertencias. |
| Compilación Release | 0 errores y 0 advertencias. |
| Pruebas automatizadas | 16/16 aprobadas en Debug y 16/16 en Release. |
| Interfaz programática | En ambas configuraciones: 6 Forms, 20 UserControls, 156 escenarios geométricos y cuatro combinaciones de contraste correctos. |
| Estructura | SLNX, slnLaunch JSON, cinco CSProj, RESX, rutas y referencias válidos; sin namespaces ni textos comerciales C# con el nombre anterior. |
| Compatibilidad SQL | Sin sustituciones de los identificadores heredados de Azure ni de las variables de conexión. |

GitHub confirmó el renombrado a `giovaar/BurdaBite`, la visibilidad privada y la publicación de `main` y `develop` sin `force push`. El historial remoto inicial quedó integrado como padre del merge `db34402`. La revisión visual manual en Visual Studio y las validaciones reales de Azure continúan pendientes.

## Sprint de finalización — 28 de noviembre de 2026

### Interfaz y entrega visual

- Se reforzó el tema comercial de `Recursos/Tema.cs`: jerarquía de botones y campos, pestañas, tablas con encabezados y filas más legibles, selección consistente y estados por color.
- La portada, navegación activa y tarjetas del menú ahora se ajustan al ancho; los filtros y el resumen lateral tienen mayor jerarquía. El carrito reorganiza líneas, totales, opciones y acciones según el espacio disponible.
- El acceso administrativo incorpora cabecera de marca, instrucciones y acciones completas; la navegación administrativa y el dashboard tienen mejor espaciado, indicadores fluidos, accesos descriptivos y tarjetas, alertas y gráficos adaptables.
- Los formularios de gestión, cocina y herramientas comparten las mejoras transversales del tema. Se conservaron los parciales, `InitializeComponent`, los seis Forms y los veinte UserControls; no se agregó inicialización de servicios al diseñador.
- Se añadió la metodología Gio Chambeador a `AGENTS.md` y se corrigieron los comandos de compilación, pruebas e interfaz en `README.md`.

### Correcciones funcionales

- El escenario académico guarda correctamente en UTC las horas de Panamá y genera 40 referencias de pago únicas (`ACA-01` a `ACA-40`).
- Informes rechaza agrupaciones desconocidas y traduce encabezados CSV mal formados a errores de negocio.
- Cocina valida motivos de hasta 250 caracteres antes de modificar estado o auditoría.
- Se añadieron cinco casos automatizados para esas correcciones. No se reconstruyeron los servicios existentes.

### Contratos Azure SQL preparados, sin ejecución remota

- Se contrastaron estáticamente 21 llamadas C# con las propuestas: nombres, parámetros, TVP y conjuntos administrativos coinciden. Esto no certifica los objetos reales de Azure.
- `10_Contrato_Publico.sql` valida también `@EmitirResultado` y devuelve ocho columnas, agregando `Modalidad` y `Observaciones`; `AzurePedidos` conserva así el contenido original en reintentos con el mismo GUID y contenido distinto.
- `12_Propuesta_Promociones_Usuario.sql` conserva la descripción cuando C# no la envía y usa el error 50522 para el administrador inicial duplicado. Se completaron los mensajes C# para todos los códigos de negocio 50401–50601 utilizados por los contratos.
- `13_Propuesta_Administracion.sql` quedó protegido por `XACT_ABORT` y una transacción global. Se verificó el esquema `dbo` del trigger de promociones.
- `09_Pruebas_Integrales.sql` corrigió `En preparación` y ahora comprueba que un reintento conserve pedido, token, modalidad y observaciones originales. Sigue siendo exclusivo de una base local desechable y no fue ejecutado.
- Se creó `14_Verificacion_Accesos.sql`, solo lectura, para revisar en SSMS visibilidad y permisos de 21 procedimientos, dos TVP y los parámetros de salida/control. `Documentacion/02_Azure.md` y `05_Base_de_datos.md` contienen la secuencia y los límites de aplicación.
- Las variables de conexión pública y administrativa no estaban configuradas. No se abrieron conexiones ni se ejecutaron cambios en Azure.

### Preparación académica

- Se contrastaron los borradores con las once páginas del enunciado y se ampliaron matriz, evidencias, entrega, informe, presentación y sustentación sin inventar integrantes, capturas ni resultados.
- Quedaron señaladas las decisiones reales pendientes: arquitectura literal, script único con administrador precalculado, composición de cinco integrantes y herramienta inédita. Los documentos Word, PDF y PPTX requieren evidencias y datos finales del equipo.

### Verificación de esta ronda

| Comprobación | Resultado |
|---|---|
| Compilación completa Debug | 0 errores y 0 advertencias. |
| Compilación completa Release | 0 errores y 0 advertencias. |
| Pruebas de servicios | 16/16 aprobadas en Debug y 16/16 en Release. |
| Interfaz programática | En ambas configuraciones: 6 Forms, 20 UserControls, 156 escenarios geométricos y cuatro combinaciones de contraste correctos. |
| Estructura | Designer/parciales, RESX, XML, `slnLaunch`, referencias y rutas SLNX válidos; Designer sin conexiones, archivos ni autenticación. |
| Revisión estática SQL | Los códigos de negocio utilizados tienen traducción C# y el script 14 no contiene escrituras ni ejecución de procedimientos. No se repitió ScriptDom ni se ejecutó SQL local. |
| Documentación y seguridad | Enlaces locales válidos en 17 documentos; sin contraseñas literales evidentes en los archivos fuente revisados. |
| Revisión visual manual | Pendiente en Visual Studio: DPI real, tabulación, textos largos, desbordamientos e impresión. |

### Intervención necesaria para cerrar

1. En SSMS, ejecutar `Database/11_Inspeccion_Contratos.sql` con el responsable y después `Database/14_Verificacion_Accesos.sql` por separado con las identidades pública, administrativa y de aprovisionamiento. Custodiar y compartir sus salidas por un canal restringido. **No aplicar todavía 10, 12 ni 13:** primero se deben contrastar esos resultados, ensayar una copia y autorizar la migración.
2. Abrir los 26 componentes en Visual Studio Designer y seguir la lista breve de `Documentacion/10_Verificacion_Entrega.md`: navegación pública y atajos; acceso y CRUD/reactivación en dos tablas; pedido/cocina/pagos; tres herramientas y escenario académico; impresión; escalas 100/125/150 % en 1366 × 768 y 1920 × 1080.
3. Resolver con la profesora las brechas literales de arquitectura, script único y grupo de cinco; confirmar responsables y herramienta inédita.
4. Reunir capturas y conclusiones individuales reales, generar Word/PDF/PPTX y diagrama exportado, probar SQL local desechable y validar el ZIP en una segunda computadora.

## Perfeccionamiento de la interfaz

- Bienvenida en dos paneles, ilustraciones vectoriales locales, navegación pública, menú con resumen del pedido, carrito en dos áreas, código de seguimiento y acceso con validación en línea.
- Inicio administrativo con indicadores reales, navegación lateral agrupada, tablas con formatos y estados, cocina por etapas y gráficos con etiquetas ajustadas. Las consultas de Inicio e Informes y el avance de cocina esperan los servicios en segundo plano.
- Informes con totales del período, metas con tarjetas y progreso, alertas con estados visibles, comprobante con encabezado por página e importación CSV con vista previa y confirmación.
- Diagnóstico de Azure de solo lectura por identidad. Pendiente probar los contratos con el servidor autorizado. Se conservaron los scripts 04–07 de la fase anterior.
- Se prepararon borradores académicos editables en Markdown y una guía de colaboración. Faltan evidencias reales y exportaciones a Word, PDF y PowerPoint.

### Verificación de esta fase

| Comprobación | Resultado |
|---|---|
| Debug y Release | Compilados con cero errores y advertencias. Se usaron los activos NuGet existentes, `DOTNET_CLI_HOME` local y `TargetPlatformDisplayName=Windows`. |
| Pruebas de servicios | 11 de 11 en cada configuración. Se conservaron las diez anteriores y se añadió diagnóstico y separación de identidades Azure. |
| Interfaz programática | 6 Forms y 20 UserControls instanciados. 156 escenarios geométricos, cuatro pares de contraste y atajos del acceso verificados. Rutas SLNX y recursos XML válidos. |
| Diagnóstico CLI | Los modos público y admin indicaron por separado que la conexión estaba sin configurar. Azure real y sus permisos quedan pendientes. |
| Revisión visual | Pendiente abrir en Visual Studio, verificar DPI real, teclas, desbordamientos e impresión. |

Cero modificaciones remotas. La copia local continúa sin metadatos Git. Los borradores académicos y la prueba de interfaz están en `Documentacion`.

## Mejoras visuales y correcciones funcionales (última ronda)

- Se centralizó la aplicación del tema en `Recursos/Tema.cs` con `Tema.Aplicar`, protegido para el diseñador de Visual Studio (`Site.DesignMode`). Ahora estiliza botones, cajas de texto, combos, tablas, casillas, grupos, calendarios y numéricos de forma recursiva.
- Se aplicó el tema en el `Load` de los formularios principales (`FormularioPrincipal`, `FormularioAdministracion`, `FormularioAcceso`, `FormularioEditor`, `FormularioDetallePedido`, `FormularioImportacion`) y en `VistaDashboard`.
- Se corrigió el bloqueo del carrito si `tienda.Pedir` fallaba: `intentoPendiente` se resetea en el `catch` de `AlConfirmar`.
- Se envolvió `AlVerificarConexion` en `Ejecutar` para evitar excepciones no manejadas desde el temporizador.
- Se agregó botón **Cancelar** en `FormularioEditor` y se asignó `CancelButton`.
- Se corrigieron tamaños contradictorios de `TextBox` en `VistaCarrito` (`notas`), `VistaRegistros` (`entrada`) y `VistaSeguimiento` (`codigo`).
- Se hizo que el panel de ventas de `VistaDashboard` se ajuste al ancho disponible mediante `SizeChanged`.
- Se limpian los indicadores de `VistaDashboard` antes de recargarlos.
- Se restaura `exportar.Enabled` en `Informes` tras un error de consulta.
- `Seleccionado()` en pedidos ahora usa `FirstOrDefault` y lanza `ReglaException` si el pedido ya no existe.
- Se mantiene el color oscuro del botón lateral **Cerrar sesión** y se recalcula el color de hover al cambiar de sección.

### Verificación de esta ronda

| Comprobación | Resultado |
|---|---|
| Compilación Debug | 0 errores, 0 advertencias. |
| Compilación Release | 0 errores, 0 advertencias. |
| Pruebas de servicios | 11/11 aprobadas en Debug y Release. |
| Cambios en Azure SQL | Ninguno. No se accedió a credenciales. |
| Revisión visual manual | Pendiente en Visual Studio (DPI, alineación, impresión, teclas). |

## Estado de la fase anterior

| Área | Estado | Evidencia |
|---|---|---|
| Recuperación de contratos de Azure | Bloqueado | La variable de conexión está ausente. El script 11 inspecciona tablas, columnas, claves, restricciones, índices, objetos, TVP, roles y permisos mediante catálogos de solo lectura. |
| Instalación SQL local | Implementado, pendiente de prueba | 00 coordina el esquema y la semilla aislada. 04–07 son propuestas nuevas. 09 añade comprobaciones del acceso público y reintentos. La instancia SQL local y LocalDB rechazaron las conexiones de esta sesión. |
| Azure público y administrativo | Implementado, pendiente de prueba | SqlClient, roles independientes, verificador interno, aprovisionamiento mediante formulario, repositorio comercial y procedimientos parametrizados. La aplicación conserva el modo configurado si SQL falla. |
| Migraciones remotas | Pendiente de autorización | 04–06, 08, 10, 12 y 13 contienen contratos propuestos para comparación y preparación de la migración. La autorización depende de validar el catálogo real y la copia de prueba. |
| Público local | Completado y probado en servicios | Catálogo, promoción, cálculo de pedido, reserva de stock, reintentos, código privado y seguimiento. Revisión visual pendiente. |
| Administración local | Completado y probado en servicios | Alta y sesión con hash y sal, bloqueo por instancia, productos, inventario, pagos, cambios de estado, auditoría y persistencia. |
| Cocina, informes y herramientas | Completado y probado en servicios | Cálculo y cambios de estado, estadísticas, fechas, CSV, metas y alertas. Comprobante y navegación pendientes de revisión manual. |
| WinForms Designer | Implementado, pendiente de prueba visual | Se instanciaron y liberaron seis Forms y veinte UserControls en un proceso STA. Se conservaron los parciales y `InitializeComponent`. Queda abrirlos y editarlos en Visual Studio. |
| Documentos académicos finales | Pendiente de implementación | Word, PDF, presentación, diagramas exportados, capturas, datos de integrantes y conclusiones individuales. |

## Decisiones

- Presentación conserva Windows Forms, Visual Studio 2026 y .NET 10. Hay una solución y cinco proyectos.
- Azure usa identidades separadas para el flujo público, el acceso interno y el aprovisionamiento temporal. La autenticación de la aplicación se ejecuta en Negocio y la identidad SQL constituye el límite de permisos del cliente conectado.
- El instalador ficticio y las pruebas de escritura de SQL quedan restringidos a una base desechable local. El histórico de Azure requiere revisión antes de aprobar migraciones. El descuento de línea histórico ausente se señala en estadísticas y comprobantes.
- La copia de trabajo carece de metadatos Git. No hay una rama ni un remoto local que se puedan comprobar en esta copia. La verificación del historial se pospone hasta trabajar sobre una copia Git válida.
- La interfaz usa fotografías autorizadas de la carpeta local y sustituciones integradas. Los formatos, el comportamiento a distintas escalas y la impresión se verifican desde Visual Studio y Windows.

## Evidencias

- SDK .NET 10.0.403. `DOTNET_CLI_HOME` local permite iniciar las herramientas. La restauración continúa bloqueada por el acceso a `NuGet.Config` del perfil, incluso con configuración explícita. La compilación reutiliza los activos NuGet existentes.
- Debug y Release compilaron con cero advertencias y cero errores usando `--no-restore -p:TargetPlatformDisplayName=Windows`. Pasaron las diez pruebas de cada configuración. Se ejecutaron mediante el ensamblado, porque `dotnet run --no-build` vuelve a evaluar propiedades del SDK de Windows.
- Las pruebas cubren autenticación, separación de modos, catálogo, descuentos, pedido, seguimiento, existencias, cocina, reportes, metas, pagos, CSV, persistencia y auditoría. Se añadieron casos para ajustes y devolución, imagen local, reintento simultáneo y referencia duplicada.
- ScriptDom analizó 14 archivos SQL y el instalador con los archivos incluidos, sin errores sintácticos. La ejecución de 00 y 09 y las pruebas contra Azure quedan pendientes.

Consulta la [verificación de entrega](Documentacion/10_Verificacion_Entrega.md) y la [guía de Azure](Documentacion/02_Azure.md).
