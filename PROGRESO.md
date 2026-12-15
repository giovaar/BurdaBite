# Cierre académico y respaldo de BurdaBite

## Verificación de la edición académica pública

- Debug y Release compilaron con 0 errores y 0 advertencias. En ambas configuraciones pasaron las 33 pruebas, incluida la integración con LocalDB.
- En una base LocalDB nueva se comprobaron los cuatro alias de la semilla base, las pruebas SQL integrales y el pedido con pago y reversión. La semilla comercial conservó 30 clientes ficticios y 200 pedidos tras dos ejecuciones.
- El comprobante público conserva la estructura comercial de la demostración y usa un alias ficticio. El informe y la presentación públicos están en Markdown. Los originales académicos y el respaldo Git están guardados localmente.
- Las verificaciones se ejecutaron en Windows y en instancias desechables de LocalDB. La versión conserva el historial publicado de GitHub.

El equipo confirmó que el proyecto semestral fue entregado y defendido. El desarrollo académico queda cerrado.

- **Fuente definitiva:** `Entrega/BurdaBite.slnx` en el workspace original y `BurdaBite.slnx` en la raíz del repositorio. La rama de trabajo es `feature/finalizacion-entrega`. Se conservó el estado de ese worktree y la copia de trabajo anterior quedó independiente.
- La entrega académica original, su paquete y sus evidencias permanecen en el archivo local.
- **Verificación de cierre en Windows:** restauración NuGet correcta con SDK .NET 10.0.405. Debug y Release compilaron con 0 errores y 0 advertencias. Las 32 pruebas base pasaron en cada configuración. El arnés Release comprobó 6 formularios, 20 controles, 312 escenarios geométricos y 4 combinaciones de contraste.
- **Configuración y SQL:** se excluyeron credenciales y configuraciones de estación. El script 25 recibe el identificador de cuenta académica fuera de Git y el 27 abre en modo de consulta. No se ejecutaron scripts, pruebas de integración con bases de datos ni cambios en Azure en este cierre.
- **Publicación.** El destino oficial es giovaar/BurdaBite, con main para la versión estable. GitHub confirmó la visibilidad pública del repositorio.

# Cierre final verificado — 8 de diciembre de 2026

- Se corrigió el error de Promociones sin cambiar SQL: la entidad conserva DateTime y la tabla enlaza ProductoNombre, InicioPanama y FinPanama como textos de solo lectura. El arnés sembró una promoción temporal y comprobó nombre, ambas fechas y tipos formateados. DataError queda registrado con contexto.
- Pedidos indica el siguiente estado y bloquea acciones finales. Seguimiento incorpora detalle, productos, actualización manual/cada 60 segundos y acciones habilitadas solo tras consulta válida. Carrito y resumen muestran precios/descuentos/subtotales. Informes identifica Evolución por producto y totales; no reparte descuentos históricos sin detalle, sino que presenta bruto/unidades y deja el neto por producto identificado como no disponible.
- Debug y Release: 0 errores/0 advertencias y 32/32 pruebas en cada configuración. Interfaz: 6 Forms, 20 controles, 312 escenarios y 4 contrastes. La distribución limpia restauró NuGet y repitió Release, 32/32 y el arnés con los mismos resultados.
- Se generó Documentacion_BurdaBite.docx/pdf definitivo de 23 páginas, con portada institucional, índices automáticos, 12 ilustraciones, manuales, pruebas y anexos; el PDF fue revisado visualmente en contacto de páginas. Se añadió una presentación nueva de 9 diapositivas.
- El paquete original de evaluación se conserva en el archivo local de la entrega.
- Azure no fue modificado ni recargado. No se repitió la integración LocalDB en este cierre. Impresión física y segunda computadora siguen sin afirmarse. NN y cédulas no se inventaron. No hubo commits ni push.

# Cierre de entrega del 8 de diciembre de 2026

- Worktree Entrega en `feature/finalizacion-entrega`. Se conservaron las modificaciones anteriores y no se hicieron commits ni push.
- El carrito valida los datos antes de enviar. Indica el campo por corregir y conserva los productos. Solo un envío de resultado incierto activa el reintento con el mismo identificador. Explorar el menú funciona desde el carrito vacío.
- Clientes usa IDs reales, campos opcionales y columnas nativas WinForms. El informe reparte descuentos de origen histórico por centavos, señala estimaciones y mantiene los totales de las cabeceras y pagos.
- Inicio incluye alertas de productos e insumos, metas vigentes y las ventas de los últimos siete días. Las consultas vacías y fallidas tienen mensajes distintos.
- BB27 incluye vista previa por defecto y hasta 80 pedidos nuevos. En LocalDB la primera aplicación agregó 80 y la segunda agregó cero. El usuario confirmó 120 pedidos, acceso administrativo y script 25 en Azure. BB27 y el recorrido corregido quedan por confirmar en Azure.
- Debug y Release compilaron sin advertencias. LocalDB completó 33 pruebas en Debug. Release completó 32 casos base. La revisión WinForms cubrió navegación, formato de tablas y 312 combinaciones geométricas.
- Informe y presentación se actualizan con los archivos base. Se conserva NN para el número oficial de equipo. Quedan por completar grupo de clase, cédulas, contribuciones, conclusiones individuales y confirmaciones docentes de la matriz.

# Sprint Azure y rediseño · 8 de diciembre

- La solución canónica abre un solo perfil operativo. Azure centraliza catálogo, pedidos, cobros, administración y configuración comercial. LocalDB y JSON quedan para infraestructura de prueba y respaldo.
- Azure responde en TCP 1433. Esta estación carece de identidad autenticada en CLI y variables de conexión. El destino permanece pendiente de la inspección autenticada y del respaldo lógico previo.
- La ruta de SSMS reutiliza contratos incrementales. Incluye catálogo autorizado y transferencia anonimizada y trazable. El ensayo local con rollback probó el maestro y una transferencia de tres pedidos, 15 alias y sus relaciones en un destino que ya contenía datos. Se preservaron los datos del destino del ensayo.
- Se rediseñaron navegación, portada, menú, carrito, seguimiento, login y administración. Se incorporó ajuste por ancho, panel lateral contraíble, cierre de sesión fijo y escalado DPI por monitor.
- El aprovisionamiento remoto pide la contraseña temporal en el formulario. Las claves emitidas para pruebas locales fueron efímeras. Las cantidades de recetas siguen siendo estimaciones académicas y sus movimientos se gestionan manualmente.

# Sprint final del 8 de diciembre

- **Origen y pedidos.** La entrega usa LocalDB por defecto y ofrece selección explícita de Azure y JSON. La barra de estado identifica la conexión pública y administrativa. El método elegido se guarda con el pedido y se conserva al reintentar. El cobro mantiene su flujo administrativo separado.
- **Datos e insumos.** La instancia existente conservó 40 productos, 30 fichas de clientes y 200 pedidos. Quedaron 15 clientes activos y cuatro pedidos archivados. Se agregaron 16 insumos, recetas de ejemplo y movimientos de existencias. La gestión es manual y las cantidades de recetas son estimaciones. La instalación limpia contiene 15 clientes anónimos y 200 pedidos.
- **Seguridad.** Se validó alta y acceso con cuentas SQL temporales en una instancia desechable. El formulario local permite crear una cuenta de prueba con una contraseña introducida por el propietario. Las cuentas existentes se conservaron. Azure tiene un aprovisionamiento separado.
- **Verificación de software.** Debug y Release compilaron con cero errores y advertencias. Las dos corridas aprobaron 31/31 casos, incluida la integración LocalDB. También finalizaron la instalación autónoma en una instancia nueva, la prueba SQL integral y el pedido/pago con rollback. Consulta `Documentacion/Evidencias/Sprint_1208_Debug.txt` y `Sprint_1208_Release.txt`.
- **Interfaz y comprobante.** El arnés Release terminó con 6 formularios, 20 controles, 156 escenarios geométricos y cuatro contrastes. Incluyó 1366 × 768 y 1920 × 1080. Microsoft Print to PDF generó un comprobante de una página con total y marca no fiscal verificables. Está pendiente el recorrido interactivo desde F5.
- **Azure.** Se conserva la base informada por el propietario. La guía Azure detalla la inspección de metadatos, el orden de las propuestas y sus prerrequisitos. El nuevo catálogo autorizado tiene una migración independiente.

# Cierre nocturno verificado en Windows — 7 de diciembre de 2026

- **Versión definitiva:** `Entrega/BurdaBite.slnx`. Se conservaron todos los cambios existentes; no se repitió la integración del ZIP/GitHub, no se reconstruyó la solución y no se modificó Azure.
- Se revisó nuevamente el PDF original de once páginas. Persisten las brechas literales que requieren decisión/docencia o datos del equipo: un proyecto con carpetas y clases por tabla, cinco integrantes, responsables/herramienta inédita, datos institucionales y conclusiones individuales.
- Compilación Debug más reciente: **0 errores/0 advertencias**, SDK .NET 10.0.404. La ampliación de pruebas ejecutada en **Debug y Release** terminó con **31/31 en cada configuración**: 30 casos locales y un caso integral LocalDB que además comprueba acceso/bloqueo, CRUD y reactivación en categorías y clientes, productos/inventario/promociones, evolución con filtros, informes/CSV, metas, estadísticas, alertas, importación CSV, pedido/seguimiento/comprobante, pagos inválidos y archivado/restauración.
- Las compilaciones finales Debug y Release terminaron con **0 errores/0 advertencias**. Las salidas íntegras de las 31 pruebas de cada configuración se guardaron en `Documentacion/Evidencias/Pruebas_Integracion_Debug.txt` y `Pruebas_Integracion_Release.txt`. La verificación estructural terminó correctamente en ambas: **6 Forms, 20 UserControls, 156 escenarios geométricos y 4 contrastes**.
- Se creó la instancia desechable `BurdaBiteQAFinal` y se ejecutó con éxito el instalador autocontenido de SSMS. Resultado real: **13 tablas, 15 FK, 25 CHECK, 48 procedimientos (48 con QUOTED_IDENTIFIER/ANSI_NULLS correctos), 6 vistas, 10 categorías, 40 productos, 30 clientes, 200 pedidos, 200 detalles, 199 pagos y 200 historiales**. Los pedidos cubren 109 fechas dentro de un período de aproximadamente 3,5 meses; hay stock bajo/agotado, pedidos activos y cancelados. `DBCC CHECKCONSTRAINTS` no reportó infracciones y la prueba pedido/pago terminó con `ROLLBACK` y stock restaurado.
- Se reprodujo y corrigió un fallo real de instalación: varias instancias LocalDB intentaban crear `C:\Users\giova\BurgerBite_Demo.mdf`. Los tres instaladores ahora asignan nombres físicos separados por instancia, sin borrar ni sobrescribir archivos ajenos. Después del cambio, la instalación autocontenida y la modular terminaron correctamente.
- La suite `Database/09_Pruebas_Integrales.sql` también terminó satisfactoriamente en otra instancia desechable nueva, después del instalador modular.
- Se generaron materiales académicos **claramente marcados como borrador**: `Documentacion/PF_GNN_BORRADOR_BURDABITES.docx` (25 páginas al exportar con Word), PDF equivalente de 25 páginas y PPTX de 9 diapositivas. Conservan campos pendientes reales; no inventan integrantes, conclusiones, logos institucionales ni acreditaciones. También se exportaron diagramas de arquitectura y base de datos en PNG/PDF.
- Se investigó el código 1 de la verificación con capturas. La causa real era `ArgumentException: Controls created on one thread cannot be parented...` al actualizar Informes después de `Task.Run` sin contexto de interfaz en el arnés. `FormularioAdministracion.Informes.cs` ahora calcula fuera del hilo y marshaliza la actualización mediante `Invoke` cuando es necesario; el diagnóstico conserva detalle/pila para errores no SQL sin exponer mensajes SQL en pantalla. La prueba completa vuelve a pasar con capturas habilitadas.
- Las PNG antiguas estaban vacías y fueron sustituidas por capturas reales de la aplicación. Se inspeccionaron Productos, Dashboard, Metas, Informes y Alertas; la identidad visible se uniformó a **BURDABITES**. La ejecución final de interfaz en Release terminó correctamente y los PDF/PNG/resultados quedan en `Documentacion/Evidencias`.
- Se dejó instalada la base de demostración en la ruta predeterminada **`(localdb)\MSSQLLocalDB` → `BurgerBite_Demo`**: 40 productos, 30 clientes, 200 pedidos y un Usuario académico con hashes. Los diagnósticos público y administrativo respondieron «Contratos inspeccionados compatibles».
- Se creó `PF_GrupoNN_BURDABITES_BORRADOR.zip` con **183 archivos**. El empaquetador comprueba exclusiones y presencia de solución, script único, Word/PDF/PPTX y diagrama. En una carpeta limpia se restauró desde NuGet, se compilaron Debug/Release sin errores ni advertencias, pasaron **30/30 pruebas base en cada configuración** y la verificación estructural Release volvió a pasar. Esto prueba portabilidad a una carpeta limpia en esta PC, **no una segunda computadora**.
- No se hicieron commits, push, operaciones Git destructivas, cambios remotos ni eliminación de respaldos.

## Preparación del paquete final y consultas SSMS — 7 de diciembre de 2026

- El propietario confirmó que ya funcionan la confirmación de compra desde el carrito y el avance de pedido desde Cocina después de corregir el error SQL 1934.
- La lista de Clientes presenta ahora una numeración consecutiva de filas que se recalcula al filtrar. La clave primaria interna no se modifica para preservar las relaciones con pedidos y demás registros.
- Los errores inesperados en la interfaz se registran en `%LOCALAPPDATA%\\BurdaBite\\diagnostico-sql.log`; los mensajes de pantalla ya no exponen el texto SQL completo.
- Se agregó `Create DB Local in SMS` con instalación completa autocontenida para SSMS, verificación de objetos y datos, consultas de exploración, prueba transaccional con `ROLLBACK`, reparación no destructiva y preparación/reposición opcional de un producto agotado.
- Se actualizaron README y guías de LocalDB/entrega para reflejar los 30 casos base actuales y el caso opcional de integración LocalDB y el flujo SSMS.
- El paquete de entrega excluye `.vs`, `bin`, `obj`, archivos `.user`, ejecutables y registros locales.
- **Validación de esta última pasada:** revisión estática de C#, SQL y estructura del paquete. El entorno de preparación es Linux y no dispone de .NET SDK, Windows Forms, SQL Server ni LocalDB; por tanto, la compilación Debug/Release y la ejecución de los 30 casos base deben repetirse en Windows sobre el ZIP final. La evidencia anterior registrada más abajo reporta 30/30 pruebas base y compilaciones correctas antes de esta última pasada.
- No se modificó Azure ni ninguna base remota; no se ejecutaron migraciones, commits ni push. El comprobante continúa identificado como no fiscal hasta disponer de datos y autorización fiscal reales.

# Progreso de BurdaBite

## Correcciones de arranque y recuperación de LocalDB — 7 de diciembre de 2026

- Se corrigió `FormularioPrincipal.Designer.cs`: las vistas `VistaMenu`, `VistaCarrito` y `VistaSeguimiento` estaban declaradas, pero no se instanciaban ni se agregaban al contenedor `contenido`. Ahora se crean en `InitializeComponent`, ocupan el área disponible y empiezan ocultas; `MostrarVista` controla la navegación.
- Se amplió `Documentacion/Verificar_Interfaz.ps1` para comprobar que las tres vistas públicas existen, pertenecen al contenedor y están ocultas al iniciar. La prueba requiere Windows Forms y debe ejecutarse en Windows.
- Se corrigió `Database/05_Procedimientos_Operaciones.sql`: `CK_DetallePedido_Descuento` se crea como restricción de tabla separada del `ALTER TABLE ADD`, porque compara el descuento con otras columnas. La adición de columna y restricción ahora es idempotente para reparar instalaciones parciales.
- Se añadió `Database/16_Reparar_Objetos_Local.sql`, que vuelve a aplicar procedimientos, vistas, permisos y contratos a una base `BurgerBite_Demo` existente sin borrar ni volver a sembrar productos, clientes o pedidos.
- Se añadieron perfiles de inicio de Visual Studio `BurdaBite (JSON)` y `BurdaBite (LocalDB)` para que F5 pueda seleccionar explícitamente el origen de datos. Se actualizaron las instrucciones de LocalDB.
- Auditoría estática: los 26 archivos `*.Designer.cs` se revisaron buscando campos `null!` sin inicialización; el único defecto encontrado correspondía a las tres vistas del formulario principal.
- Limitación de validación: este entorno no dispone de Windows, .NET SDK ni SQL Server/LocalDB. Por tanto, los cambios C# y SQL fueron inspeccionados estáticamente, pero todavía requieren compilación, prueba de interfaz y ejecución del script en el equipo Windows del proyecto. No se modificó Azure ni se eliminaron datos.


## Ajuste visual del catálogo y pantallas públicas — 4 de diciembre de 2026

- Tarjetas del menú dimensionadas según ancho y DPI, con reserva para desplazamiento vertical, hasta cinco columnas y alturas calculadas mediante medición de texto. Se alinean las secciones de las tarjetas y se conserva la lógica de compra.
- Resumen del menú, carrito, seguimiento e indicadores administrativos ajustan dimensiones y márgenes para reducir recortes. Se mantienen los Designer.cs y la identidad comercial.
- Se agregó una comprobación de tarjetas reales a `Documentacion/Verificar_Interfaz.ps1` para cuatro tamaños de ventana. Pendiente ejecutar en Windows, junto con compilación Debug/Release, pruebas de negocio y revisión visual a 100/125/150 % de escala. Este entorno no dispone de .NET ni Windows Forms.
- Sin cambios en Negocio, Datos, Entidades, scripts SQL, Azure o GitHub.

## Confirmación de horario nocturno — 3 de diciembre de 2026

El propietario confirmó **todos los días de 6:30 p. m. a 11:30 p. m.** (18:30–23:30, America/Panama). Se sincronizaron el perfil incluido, la información compartida y el archivo privado del negocio. El inicio local corrige únicamente el horario anterior del contacto guardado, sin recargar el catálogo ni cambiar las existencias o los demás ajustes.

## Identidad y catálogo autorizados de BURDABITES — 3 de diciembre de 2026

- Aprobados por el propietario los cuatro bloques de identidad, catálogo, fotografías y ubicación/redes, con stock ficticio de 20 unidades por producto. Se incluyeron 40 productos y sus precios/descripciones del A3, diez fotos originales, logo original y QR. Las fotos conservan sus bytes originales. La interfaz comercial usa BURDABITES, «Sabor que se queda» y la paleta del menú aprobado; el nombre técnico de la solución se conserva.
- La carga local es atómica e idempotente: crea un respaldo del JSON anterior, conserva credenciales, pedidos y productos anteriores, deshabilita únicamente los genéricos DEMO/ACA y agrega las existencias ficticias mediante movimientos identificados. Reiniciar no repone unidades ni sobrescribe ajustes posteriores. No se ejecutan migraciones ni cambios de Azure.
- El propietario confirmó 67971179 y el horario de todos los días de 6:30 p. m. a 11:30 p. m. Los datos se conservan en el perfil comercial incluido en `BurdaBite.Negocio/Datos/burda-negocio.json`; las copias privadas del negocio quedan fuera del paquete. No se modificó BURDA HUB.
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
- Configuración → Cargar 10 clientes y 20 pedidos incorpora diez clientes ficticios. Cada cliente tiene dos pedidos, con varios productos, fechas, cantidades, descuentos y estados de pago. Usa movimientos de inventario y un indicador persistente para evitar recargas. Es independiente del escenario académico anterior.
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


## 4 de diciembre de 2026 — Acceso administrativo y diagnóstico
- Validación específica de credenciales antes de ejecutar operaciones; manejo de reglas esperadas en el hilo de trabajo.
- Creación local e inicio de sesión separados, con botones explícitos y ajuste de anchuras.
- Botón Probar conexión: verifica configuración activa y contratos públicos/administrativos mediante diagnóstico de solo lectura; distingue JSON de Azure.
- Se añadió un caso de prueba local; compilación, ejecución WinForms y conexión Azure pendientes de verificar en Windows. No se alteraron scripts SQL ni datos existentes.

## 4 de diciembre de 2026 — SQL local y contraseña de demostración

- Mínimo de cinco caracteres para cuentas locales JSON y LocalDB; Azure conserva doce.
- Destino LocalDB restringido a BurgerBite_Demo y autenticación Windows.
- Scripts de instalación y siembra del catálogo comercial, clientes y ventas ficticias; lanzador Iniciar_LocalDB.ps1 y guía Documentacion/16_LocalDB.md.
- Pruebas de límites y destino agregadas; compilación y ejecución SQL pendientes en Windows. Sin cambios remotos.

## Cierre del 8 de diciembre de 2026

- Formulario principal con asignaciones individuales en el diseñador. Conexión Azure con prueba de acceso, DPAPI y respaldo por variables de proceso.
- Gestión manual de insumos y recetas. Carga incremental 25 con vista de consulta y script 26 para una base Azure vacía.
- El equipo confirmó una migración, 60 procedimientos, 40 productos nuevos, 23 desactivados y 120 pedidos preservados. La autenticación remota desde esta sesión sigue pendiente.
- Entrega académica, fuentes y evidencias en Documentacion.

Debug/Release sin advertencias. Pruebas: 31 Debug (una integración LocalDB), 30 Release y 312 escenarios de interfaz. Lotes 26 y 25 verificados en una copia LocalDB con guardia de destino adaptada solo en el archivo temporal. La segunda carga agregó cero filas. Quedan pendientes la apertura de diseño interactiva, prueba física de impresión y validación remota autorizada.
