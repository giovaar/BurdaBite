# Informe académico editable de BURDABITES

Copia pública. Autoría del equipo BurdaBite, Universidad Tecnológica de Panamá.

> **Nota de edición — retirar antes de entregar.** Trasladar el contenido a Word, sustituir todos los campos `[PENDIENTE...]` y eliminar las instrucciones editoriales. Configurar hoja carta (8.5 × 11), Arial 11, interlineado sencillo, espacio anterior de 6 puntos y texto justificado. Aplicar Título 1 y Título 2, insertar índices automáticos de contenido e ilustraciones y colocar el título debajo de cada captura. El enunciado exige un mínimo de diez páginas sin contar anexos; comprobar la extensión solamente después de insertar tablas, diagramas y capturas definitivas. Exportar el PDF desde el Word revisado.

# Hoja de presentación

**UNIVERSIDAD TECNOLÓGICA DE PANAMÁ**  
**FACULTAD DE INGENIERÍA DE SISTEMAS COMPUTACIONALES**  
**DEPARTAMENTO DE PROGRAMACIÓN DE COMPUTADORAS**

[PENDIENTE: insertar logotipos autorizados de la UTP y de la FISC.]

**PROYECTO FINAL**  
**Herramientas de Programación Aplicada III**

## BURDABITES

**Sistema de gestión para un restaurante venezolano de comida rápida**

El negocio utiliza el logotipo original autorizado en `Recursos/Marca/logo-original.jpg`, la marca comercial **BURDABITES** y el eslogan **«Sabor que se queda»**. BurdaBite se conserva como nombre técnico de la solución.

| Campo | Información |
|---|---|
| Integrantes | Integrante B [apellido y cédula pendientes]; Integrante A [apellido y cédula pendientes]; Integrante C [apellido y cédula pendientes]; Integrante D [apellido y cédula pendientes]; [PENDIENTE: resolver el quinto integrante exigido con el docente]. |
| Grupo | [PENDIENTE: número de grupo]. |
| Facilitador | Docente del curso |
| Fecha | [PENDIENTE: fecha de entrega]. |
| Nombre del archivo | [PENDIENTE: aplicar `PF_GNN – (Inicial Apellido, Nombre – Inicial Apellido, Nombre – …)` con los datos reales]. |

# Índice general

[PENDIENTE EN WORD: insertar índice automático y actualizarlo antes de exportar.]

# Índice de ilustraciones

[PENDIENTE EN WORD: insertar índice automático de ilustraciones y comprobar que todas las capturas tengan título inferior.]

# 1. Introducción

Los restaurantes de comida rápida gestionan operaciones que dependen entre sí: el menú ofrecido al cliente debe reflejar la disponibilidad de los productos, cada pedido necesita un seguimiento ordenado y los cobros deben poder distinguirse de las ventas registradas. Cuando esa información se mantiene en medios separados, el administrador puede tardar en detectar un producto agotado, un pedido demorado o una diferencia entre el monto vendido y el cobrado.

BurdaBite se plantea como una aplicación de escritorio para un restaurante venezolano de comida rápida. Su propósito es reunir el catálogo, los pedidos, las existencias, las etapas de cocina, los pagos y las herramientas de análisis en un mismo flujo de información. El acceso público permite preparar un pedido sin crear una cuenta y consultarlo mediante un código privado; el acceso administrativo queda protegido por credenciales derivadas.

El sistema se desarrolla en C# con Windows Forms. La lógica de negocio concentra validaciones, cálculos, autenticación y transiciones de estado. La persistencia de demostración utiliza un archivo JSON local, mientras que el modo conectado emplea SQL Server mediante ADO.NET y `Microsoft.Data.SqlClient`, con llamadas a procedimientos almacenados y parámetros. También se utilizan controles gráficos de Windows Forms, `TextFieldParser` para archivos CSV y `PrintDocument` para la vista previa de comprobantes.

[PENDIENTE DEL EQUIPO: añadir un párrafo breve con la motivación real para elegir este negocio y la procedencia de la propuesta. No atribuir entrevistas, clientes o necesidades observadas si no ocurrieron.]

# 2. Nombre e identidad del negocio

El nombre comercial del negocio es **BURDABITES** y el nombre técnico de la solución es **BurdaBite**. La interfaz incluye el logotipo original autorizado, el eslogan «Sabor que se queda», fotografías propias del catálogo y una paleta coherente en la bienvenida y la administración.

[PENDIENTE DEL EQUIPO: explicar con palabras propias el significado del nombre, la intención del logotipo, los colores elegidos y su relación con el restaurante. Confirmar que el logotipo definitivo aparezca tanto en el login como en el formulario principal.]

[PENDIENTE DE EVIDENCIA REAL: insertar captura de la pantalla principal con la identidad definitiva.]  
**Ilustración 1. Identidad de BURDABITES en el formulario principal.**

# 3. Objetivos

## 3.1 Objetivo general

Desarrollar un sistema de escritorio que facilite la toma y el seguimiento de pedidos, el mantenimiento de la información operativa y el análisis comercial de un restaurante de comida rápida, mediante una arquitectura en capas, una base de datos relacional y un acceso administrativo protegido.

## 3.2 Objetivos específicos

1. Validar los datos del catálogo, las cantidades y las existencias antes de confirmar un pedido.
2. Permitir agregar, consultar, actualizar, desactivar y reactivar registros sin eliminar el historial comercial.
3. Registrar los cambios de cocina, los movimientos de inventario y los pagos asociados a cada pedido.
4. Proteger el acceso administrativo mediante hashes, sal aleatoria, comparación segura y un límite de intentos.
5. Presentar informes, metas, estadísticas y alertas calculados a partir de los datos del negocio.
6. Facilitar la importación y exportación de información y la generación de un comprobante comercial no fiscal.

# 4. Alcance

## 4.1 Funciones comprendidas

- Presentación del negocio, consulta del menú, búsqueda y filtrado por categoría.
- Carrito con cantidades, modalidad Local, Para llevar o Delivery, observaciones, descuentos vigentes y confirmación del pedido.
- Seguimiento del estado mediante un código privado, sin exigir una cuenta al cliente.
- Configuración e inicio de sesión del administrador, cierre de sesión y espera temporal después de tres intentos fallidos.
- Mantenimiento de productos, categorías y clientes con baja lógica y reactivación.
- Registro de existencias, historial de movimientos y auditoría de acciones administrativas.
- Gestión de pedidos, detalle, historial, etapas de cocina, cancelación y registro administrativo de pagos.
- Administración de promociones y metas comerciales.
- Evolución de ventas, informes por período y agrupación, estadísticas, alertas, exportación e importación CSV y vista previa del comprobante.
- Escenario comercial ficticio e idempotente para demostrar catálogos, 200 pedidos en 90 días y casos que activan las herramientas.

## 4.2 Funciones no comprendidas

- El sistema no coordina direcciones, repartidores ni rutas de Delivery; la modalidad únicamente clasifica el pedido.
- Los pagos se registran administrativamente. La devolución de dinero de un pago confirmado requiere un proceso externo.
- El comprobante es comercial y no posee validez fiscal.
- La demostración local no equivale a una instalación validada de Azure SQL. Los contratos conectados requieren contraste y pruebas autorizadas.
- No existe todavía una pantalla de restablecimiento de contraseña ni una API intermedia para distribuir el sistema públicamente con las credenciales SQL confinadas en un servidor.
- Las fotografías locales deben copiarse a cada estación; el sistema no implementa un repositorio central de imágenes.

# 5. Metodología y organización

El trabajo se organizó por componentes de presentación, reglas de negocio, persistencia, base de datos, herramientas y documentación. La verificación distingue las pruebas automatizadas de servicios, la instanciación programática de la interfaz, la revisión visual y las pruebas pendientes contra SQL. Los datos empleados para la demostración son ficticios y las operaciones remotas requieren autorización.

[PENDIENTE DEL EQUIPO: describir cómo se distribuyeron realmente las tareas, las reuniones o revisiones efectivamente realizadas y la forma de integrar los aportes. No presentar la distribución sugerida como trabajo ya ejecutado.]

La siguiente tabla es únicamente una **propuesta de revisión**. Debe sustituirse por el Anexo A confirmado antes de entregar:

| Integrante | Parte propuesta para revisión | Confirmación pendiente |
|---|---|---|
| Integrante B | Solución, dependencias, acceso SQL y conexión. | [PENDIENTE: parte realmente desarrollada y herramienta que explica]. |
| Integrante A | Sesiones, pedidos, stock y pagos. | [PENDIENTE: parte realmente desarrollada y herramienta que explica]. |
| Integrante C | Interfaz pública, gestión y cocina. | [PENDIENTE: parte realmente desarrollada y herramienta que explica]. |
| Integrante D | CSV, informes, metas, alertas y comprobantes. | [PENDIENTE: parte realmente desarrollada y herramienta que explica]. |
| [Quinto integrante por resolver] | [PENDIENTE]. | [PENDIENTE: composición de cinco con el docente]. |

El Anexo A del documento final debe contener una fila por estudiante con integrante, cédula, parte desarrollada y herramienta que explica. Todos deben comprender también las partes de sus compañeros para la pregunta individual al azar.

# 6. Arquitectura en capas

## 6.1 Dirección de dependencias

La presentación captura entradas y muestra resultados; no contiene sentencias SQL ni utiliza directamente las clases de acceso a datos. Negocio aplica validaciones, reglas, autenticación y cálculos, y solicita la persistencia a Datos. Entidades contiene los contratos intercambiados. El proyecto de pruebas ejercita las entradas de Negocio y no forma parte del flujo operativo del cliente.

[PENDIENTE: insertar diagrama exportado de `04_Arquitectura.md`.]  
**Ilustración 2. Dirección de dependencias entre Presentación, Negocio, Datos y Entidades.**

**Diferencia estructural que debe resolverse:** el enunciado solicita un solo proyecto Windows Forms con carpetas `Presentacion`, `Negocio`, `Datos` y `Entidades`, además de una clase de lógica y una de datos por tabla. La versión actual conserva proyectos separados para esas capas, un proyecto Tests y servicios agrupados. [PENDIENTE: incorporar decisión expresa del docente o describir la adaptación realizada. No afirmar cumplimiento literal mientras exista esta diferencia.]

## 6.2 Clases y métodos principales de la versión actual

| Capa o proyecto | Clase o componente | Responsabilidad y métodos principales |
|---|---|---|
| Presentación | `FormularioPrincipal` | Presenta bienvenida, catálogo, carrito y seguimiento. Invoca `Tienda.Catalogo`, `Tienda.Pedir` y `Tienda.Seguir` mediante los flujos correspondientes. |
| Presentación | `FormularioAcceso` | Captura las credenciales, oculta la contraseña y permite su visualización. Delega el inicio a `Administracion.Iniciar`. |
| Presentación | `FormularioAdministracion` | Organiza el acceso a catálogos, inventario, pedidos, cocina, pagos, informes, configuración y cierre de sesión. |
| Presentación | Vistas y editores | Muestran tablas, tarjetas, gráficos y formularios; capturan cambios y llaman a los servicios de Negocio sin escribir SQL. |
| Negocio | `Tienda` | Selecciona el origen de datos y concentra catálogo, confirmación de pedido, reintento por solicitud y seguimiento privado. |
| Negocio | `Administracion` | Protege la sesión y coordina `Guardar`, consultas de catálogos, `Inventario`, `EstadoPedido`, `RegistrarPago`, `EstadoPago`, metas, informes, CSV y auditoría. |
| Negocio | Reglas y apoyo de fechas | Validan entradas, transiciones, montos y periodos; las fechas comerciales se interpretan según Panamá (UTC−05:00). |
| Datos | `AlmacenDemo` | Lee y escribe el almacén JSON, serializa los datos y ejecuta los cambios locales como una unidad persistida. |
| Datos | `AzurePedidos` | Configura conexiones, envía parámetros y el tipo de tabla del detalle, y materializa los resultados públicos. |
| Datos | `AzureAdministracion` | Obtiene el verificador y estado del usuario, ejecuta procedimientos internos y materializa datos comerciales para las reglas compartidas. |
| Entidades | Contratos de catálogo y operación | Representan productos, categorías, clientes, usuarios, pedidos, líneas, pagos, movimientos, historial, metas, promociones y resultados de informes. |
| Tests | Ejecutable de pruebas | Comprueba reglas y persistencia local en una carpeta temporal propia. |

[PENDIENTE ANTES DE ENTREGAR: si se adopta literalmente la estructura del enunciado, sustituir esta tabla por las clases de lógica y datos de cada tabla y describir sus métodos reales.]

## 6.3 Flujo de confirmación de un pedido

La interfaz envía la modalidad, las observaciones y las líneas seleccionadas a Negocio. Allí se rechazan carritos vacíos, cantidades no válidas y líneas duplicadas. En demostración, Negocio y el almacén local recalculan precios y descuentos, verifican existencias y guardan el cambio como una unidad. En el contrato SQL propuesto, Datos envía un tipo de tabla a un procedimiento que valida productos y stock dentro de la operación. El identificador de solicitud permite reconocer un reintento de la misma confirmación y evitar crear otro pedido.

[PENDIENTE DE EVIDENCIA REAL: captura del pedido confirmado y del movimiento de stock asociado; validación del mismo flujo en SQL autorizado.]

# 7. Base de datos

El modelo instalado contiene trece tablas: `Usuario`, `Categoria`, `Producto`, `Cliente`, `Pedido`, `DetallePedido`, `Pago`, `MovimientoInventario`, `HistorialPedido`, `MetaVenta`, `Promocion`, `Auditoria` y `PedidoSeguimiento`. Las claves primarias identifican los registros y las claves foráneas relacionan los movimientos con sus catálogos y responsables.

`Categoria` agrupa a `Producto`. `Pedido` contiene líneas de `DetallePedido`, recibe pagos y conserva su historial. Los movimientos de inventario indican producto, cantidad, existencias anterior y nueva, motivo y fecha. `PedidoSeguimiento` vincula una solicitud y un token privado con un pedido. Las ventas y los pagos proporcionan fecha y monto para los informes y metas.

Las definiciones incluyen restricciones `NOT NULL`, valores únicos para códigos y otros identificadores, y reglas `CHECK` para precios, cantidades y existencias no negativas. La baja lógica conserva las filas históricas: un producto desactivado deja de ofrecerse, pero sus líneas anteriores mantienen cantidad y precio.

[PENDIENTE: insertar el diagrama exportado del script SQL definitivo, no una versión distinta del modelo.]  
**Ilustración 3. Diagrama de tablas y relaciones de BurdaBite.**

Los procedimientos se agrupan en operaciones públicas de menú, pedido y seguimiento; mantenimiento de catálogos; pedidos administrativos; inventario; pagos; metas; reportes; alertas; comprobante e importación. Las llamadas se realizan desde Datos con parámetros.

**Estado de validación:** el script único autocontenido se ejecutó correctamente en una instancia LocalDB desechable. Creó 13 tablas, 15 relaciones, 25 restricciones CHECK y 48 procedimientos; `DBCC CHECKCONSTRAINTS` no reportó infracciones y la prueba pedido/pago terminó con ROLLBACK. Azure permanece pendiente de contraste y autorización.

# 8. Seguridad del inicio de sesión

## 8.1 Hash, cifrado y sal

Un hash produce una huella de longitud determinada a partir de una entrada. No es una operación de cifrado: no existe una clave destinada a recuperar el texto original a partir de esa huella. Para comprobar una credencial se calcula nuevamente el valor derivado y se compara con el almacenado. El cifrado, en cambio, está diseñado para permitir la recuperación del original con la clave correspondiente.

Una sal es un valor aleatorio que se incorpora a la derivación de la contraseña. Dos cuentas con la misma contraseña no obtienen el mismo verificador cuando utilizan sales diferentes. La sal no es secreta y se almacena junto al hash para poder repetir la derivación; su finalidad es impedir que una misma contraseña produzca sistemáticamente el mismo resultado y encarecer los ataques reutilizables.

## 8.2 Implementación en C#

El nombre de usuario se recorta, normaliza y convierte a mayúsculas invariantes antes de codificarse en UTF-8. `SHA256.HashData` calcula una huella de 32 bytes que permite localizar la cuenta sin guardar el nombre de acceso en texto plano.

Para la contraseña, `RandomNumberGenerator.GetBytes(32)` genera una sal aleatoria de 32 bytes. `Rfc2898DeriveBytes.Pbkdf2` aplica PBKDF2-HMAC-SHA256 con 600 000 iteraciones y produce un verificador de 32 bytes. La comparación utiliza `CryptographicOperations.FixedTimeEquals`. La contraseña se escribe oculta en el formulario y el mensaje de error no identifica cuál dato falló. Después de tres intentos incorrectos se aplica una espera temporal en la instancia de acceso.

La conversión de texto a bytes es necesaria porque las funciones criptográficas procesan bytes; UTF-8 define una codificación determinista para esa conversión. En JSON, los bytes se representan como Base64. En SQL Server se proponen `UsuarioHash BINARY(32)`, `ContrasenaHash VARBINARY(64)` y `Sal VARBINARY(32)`, por lo que no es necesario convertir los hashes a texto para almacenarlos.

[PENDIENTE DE EVIDENCIA REAL: captura redactada de la tabla Usuario de la instalación final, donde se distingan hash de usuario, hash de contraseña y sal, sin datos en texto plano.]  
**Ilustración 4. Tabla Usuario con credenciales derivadas y sal.**

## 8.3 Acceso conectado y contraseña olvidada

En Azure se separan una identidad para el flujo público, otra para estaciones administrativas y una identidad temporal de aprovisionamiento. Estas identidades SQL limitan permisos de infraestructura y no constituyen perfiles de usuario dentro del negocio. La autenticación de la aplicación se calcula en Negocio y Datos solo guarda o busca los valores necesarios. La validación de este contrato conectado está pendiente.

Una contraseña olvidada no se recupera descifrando el hash. El procedimiento correcto consiste en verificar la identidad del administrador y generar una contraseña nueva con una sal y un verificador nuevos. La versión actual no incluye una pantalla de restablecimiento; por ello, esta tarea requiere un procedimiento administrativo autorizado.

**Credenciales académicas para el docente:** [PENDIENTE: crear una cuenta dedicada en la instalación final y escribir aquí su usuario y contraseña de prueba, tal como exige el enunciado. No incluir esos valores en el repositorio Markdown ni reutilizar credenciales de Azure.]

# 9. Restricciones y validaciones del programa

| Entrada o regla | Validación aplicada |
|---|---|
| Credenciales | Contraseña inicial de al menos 5 caracteres en demostración local (12 en Azure); acceso genérico ante error, contraseña oculta y espera después de tres fallos. |
| Productos y catálogos | Campos requeridos, código único, categoría válida y precio positivo. La desactivación no elimina el historial. |
| Existencias | Cantidades coherentes con el movimiento, ausencia de stock negativo y motivo registrado. Los ajustes fijan un nuevo valor y las entradas/salidas actualizan el disponible. |
| Carrito | Al menos una línea, producto disponible, cantidad positiva, líneas no duplicadas y stock suficiente al confirmar. |
| Promociones | Porcentaje y vigencia válidos; si existen promociones concurrentes, se selecciona la de mayor porcentaje elegible. |
| Estados del pedido | Pendiente, Confirmado, En preparación, Listo y Entregado siguen el orden definido. Cancelado es un estado final alternativo sujeto a reglas. |
| Pagos | Método admitido, monto positivo que no exceda el saldo y referencia única cuando corresponde. Un pago pendiente puede confirmarse o anularse según las reglas. |
| Metas e informes | Fechas de inicio y fin coherentes; importes no negativos. Las metas usan cobros confirmados del período de Panamá. |
| Importación CSV | Encabezado exacto, número de campos, categorías activas, códigos únicos, precio y stock mínimo válidos. La vista previa antecede a una carga atómica. |
| Imágenes | JPG o PNG autorizado, nombre sin rutas de escape, tamaño máximo de 5 MB y dimensiones máximas de 4096 × 4096 píxeles. |
| Archivos y base | Las operaciones se ejecutan con manejo de errores para informar el problema sin cerrar abruptamente la aplicación. |
| SQL | Consultas y procedimientos parametrizados desde Datos; no se concatenan entradas para construir comandos SQL. |

[PENDIENTE DE EVIDENCIA REAL: capturas de al menos un campo vacío, un monto inválido, un código repetido, stock insuficiente y un error de archivo/base, con sus mensajes reales.]

# 10. Funcionalidades desarrolladas

> Insertar las capturas de la versión final y numerar correlativamente las ilustraciones en Word. Las descripciones siguientes explican el comportamiento implementado, pero los resultados visuales y conectados señalados como pendientes no deben darse por comprobados.

## 10.1 Bienvenida, menú y carrito

La bienvenida identifica el negocio y conduce al menú. El cliente puede buscar por texto, filtrar categorías, reconocer productos agotados y agregar unidades. El carrito permite cambiar cantidades, eliminar líneas, seleccionar modalidad y escribir observaciones. Los importes del carrito son una estimación hasta que el proveedor de datos confirma precios, promociones y existencias.

[PENDIENTE: captura real del menú con filtro aplicado y del carrito.]  
**Ilustración 5. Catálogo y carrito: consulta mediante `Tienda.Catalogo` y preparación del pedido.**

## 10.2 Confirmación y seguimiento

Al confirmar, el sistema recalcula los importes y verifica stock. El identificador de solicitud evita duplicar el pedido si se repite la misma confirmación. El cliente recibe un número y un token privado; para consultar el estado debe proporcionar ese código en Seguimiento.

[PENDIENTE: capturas reales del pedido confirmado y del seguimiento, ocultando cualquier dato privado que no deba divulgarse.]  
**Ilustración 6. Confirmación con `Tienda.Pedir` y consulta con `Tienda.Seguir`.**

## 10.3 Acceso administrativo

En el primer uso local se configuran las credenciales. En los accesos posteriores, Negocio localiza el usuario por su hash, deriva la contraseña con la sal almacenada y compara los bytes. Las operaciones administrativas requieren una sesión activa; Cerrar sesión revoca esa sesión en la aplicación.

[PENDIENTE: captura real del login con contraseña oculta y mensaje genérico de error.]  
**Ilustración 7. Acceso administrativo y validación mediante `Administracion.Iniciar`.**

## 10.4 Agregar, consultar, actualizar y eliminar lógicamente

Productos, categorías y clientes se mantienen desde tablas con búsqueda o filtro. Al seleccionar una fila, sus datos se trasladan al editor. El alta y la modificación se delegan a `Administracion.Guardar`, que aplica las reglas antes de persistir. La eliminación solicita confirmación y cambia el estado activo; no borra la fila. La opción Mostrar desactivados permite localizar el registro y reactivarlo con el mismo código e historial. Después de la operación se actualiza la lista.

[PENDIENTE: secuencia real de agregar, consultar/seleccionar, actualizar, desactivar y reactivar en dos tablas.]  
**Ilustración 8. Mantenimiento de productos: agregar, consultar, actualizar y baja lógica.**  
**Ilustración 9. Reactivación de un registro desactivado y conservación de su código.**

## 10.5 Inventario y auditoría

El administrador registra entradas, salidas, ajustes o devoluciones y anota el motivo. El historial muestra las cantidades y los valores de stock anterior y nuevo. Las operaciones administrativas seleccionadas quedan en auditoría para facilitar la trazabilidad.

[PENDIENTE: captura real del movimiento y del historial asociado.]  
**Ilustración 10. Registro de existencias mediante `Administracion.Inventario`.**

## 10.6 Pedidos, cocina y pagos

El detalle de un pedido reúne líneas, pagos e historial. Cocina organiza los pedidos por etapa y señala los que superan el umbral de demora. Las transiciones se realizan en orden y la cancelación devuelve las existencias reservadas cuando las reglas lo permiten. En Pagos se registran Efectivo, Tarjeta, Yappy o Transferencia, con confirmación o anulación del pago pendiente según corresponda.

[PENDIENTE: capturas reales de cocina, detalle e historial de pagos.]  
**Ilustración 11. Avance de cocina con `Administracion.EstadoPedido`.**  
**Ilustración 12. Registro y confirmación de pagos del pedido.**

## 10.7 Herramienta diferenciadora 1: alertas

Las alertas identifican productos agotados, existencias iguales o inferiores al mínimo y pedidos activos con 30 minutos o más. Su utilidad consiste en priorizar acciones del administrador a partir de los mismos datos operativos, sin mantener una lista paralela.

[PENDIENTE DEL EQUIPO: confirmar que esta herramienta forma parte de las tres seleccionadas y quién la explica. Insertar captura real con alertas activadas.]  
**Ilustración 13. Alertas de inventario y pedidos demorados.**

## 10.8 Herramienta diferenciadora 2: metas comerciales

Una meta define nombre, monto objetivo y período diario, semanal, mensual o personalizado. El sistema suma los cobros confirmados dentro de ese período y presenta monto alcanzado, diferencia, porcentaje y estado. Esta métrica no debe confundirse con la venta neta, que se basa en pedidos vigentes y descuentos.

[PENDIENTE DEL EQUIPO: confirmar selección, condición de herramienta inédita y responsable. Insertar captura real de una meta con datos ficticios.]  
**Ilustración 14. Cumplimiento de una meta calculado con cobros confirmados.**

## 10.9 Herramienta diferenciadora 3: evolución e informes

El informe permite elegir fechas y agrupar por producto, categoría o modalidad. Presenta pedidos, unidades, importe bruto, descuento, neto y cobros. La evolución separa las ventas por fecha del pedido y los cobros por fecha de confirmación. La exportación genera CSV en UTF-8 con BOM, escapa comillas y aplica un prefijo protector a celdas que podrían interpretarse como fórmulas.

[PENDIENTE DEL EQUIPO: confirmar selección y responsable. Insertar capturas reales del gráfico e informe con el período visible.]  
**Ilustración 15. Evolución de ventas e informe agrupado del restaurante.**

## 10.10 Herramientas complementarias

**Estadísticas.** Agrupan los datos por producto, categoría o modalidad y muestran tablas y barras. Cuando varios productos comparten un pago, los cobros no se asignan artificialmente a cada línea.

**Comprobante.** `PrintDocument` y `PrintPreviewDialog` presentan fecha, productos, cantidades, precios, descuentos, total y pagos, con una indicación visible de que no tiene validez fiscal. [PENDIENTE: captura y prueba real de impresión/paginación.]

**Importación CSV.** La vista previa revisa encabezado, campos, categorías, códigos, precios y mínimos antes de incorporar productos con stock cero. Las existencias iniciales se registran posteriormente desde Inventario. [PENDIENTE: captura de un lote rechazado y uno válido, sin afirmar que se ejecutó si no existe evidencia.]

# 11. Datos de demostración y verificación

El escenario académico genera datos ficticios para ejercitar las pantallas. La instalación SQL comprobada contiene 10 categorías, 40 productos, 30 clientes, 200 pedidos distribuidos en 109 fechas dentro de aproximadamente 3,5 meses, 200 detalles, 199 pagos, 200 historiales y 214 movimientos de inventario, con stock bajo/agotado y pedidos demorados. El escenario JSON adicional contiene 200 pedidos en 90 días, 5 promociones y 4 metas; su segunda carga produce un archivo idéntico y conserva el trabajo posterior.

[PENDIENTE: anexar las consultas finales de fechas, totales y coherencia de la instalación definitiva empaquetada.]

## 11.1 Resultados ya registrados

| Comprobación | Resultado consignado en `PROGRESO.md` |
|---|---|
| Compilación Debug y Release | Cero errores y cero advertencias con SDK .NET 10.0.404. |
| Pruebas de servicios | 30/30 casos base y **31/31 en Debug y Release** al incluir el caso integral LocalDB. |
| Interfaz programática | En Debug y Release: 6 Forms y 20 UserControls instanciados; 156 escenarios geométricos, cuatro pares de contraste y atajos de acceso por configuración. |
| SQL | Instaladores modular y autocontenido ejecutados en instancias desechables; esquema, datos, restricciones, CRUD, herramientas y ROLLBACK comprobados. Azure sigue pendiente. |
| Diagnóstico de Azure | Separación de modos comprobada sin conexión configurada; no constituye prueba de conectividad ni permisos. |

Los casos cubren catálogo, permisos, hash y bloqueo; promociones, stock, idempotencia y seguimiento; pagos, cocina, informes y metas; cancelación y alertas; importación/exportación; persistencia y auditoría; escenarios históricos; validaciones; archivado y, en la integración LocalDB, CRUD/reactivación y las siete herramientas con datos SQL reales.

## 11.2 Casos que deben acompañarse con evidencia final

| Caso | Resultado esperado | Evidencia de la versión final |
|---|---|---|
| Agregar y consultar | Rechazo de entradas inválidas, alta válida, búsqueda y traslado de la fila al editor. | [PENDIENTE: capturas y resultado real]. |
| Actualizar y baja lógica | Modificación del registro seleccionado, confirmación al desactivar y conservación del historial. | [PENDIENTE: capturas y resultado real]. |
| Reactivación | El mismo código vuelve a las listas activas. | [PENDIENTE: capturas y resultado real]. |
| Acceso | Rechazo genérico, espera al tercer fallo y cierre de sesión. | [PENDIENTE: recorrido manual y captura permitida]. |
| Pedido simultáneo o repetido | Una misma solicitud no duplica pedido ni reserva. | Caso automatizado registrado; [PENDIENTE: validación SQL conectada]. |
| CSV inválido | Ninguna fila del lote se publica. | Caso automatizado registrado; [PENDIENTE: captura manual]. |
| Script completo | Base, objetos, datos y administrador inicial creados sin texto plano. | Ejecución LocalDB satisfactoria; pendiente repetición en otra PC. |
| Otra computadora | Restauración, compilación y ejecución desde el paquete extraído. | [PENDIENTE: equipo, fecha, pasos y resultado]. |
| Azure | Contratos y permisos públicos/internos conforme a los objetos reales. | [PENDIENTE: pruebas autorizadas]. |

# 12. Conclusiones individuales

> Cada estudiante debe redactar personalmente su conclusión. Incluir qué aprendió, una dificultad real y cómo la resolvió, vinculándola con la parte declarada en el Anexo A. No sustituir estos campos por una conclusión grupal atribuida a todos.

## Integrante B [apellido pendiente]

[PENDIENTE DE REDACCIÓN INDIVIDUAL REAL: aprendizaje, dificultad y solución.]

## Integrante A [apellido pendiente]

[PENDIENTE DE REDACCIÓN INDIVIDUAL REAL: aprendizaje, dificultad y solución.]

## Integrante C [apellido pendiente]

[PENDIENTE DE REDACCIÓN INDIVIDUAL REAL: aprendizaje, dificultad y solución.]

## Integrante D [apellido pendiente]

[PENDIENTE DE REDACCIÓN INDIVIDUAL REAL: aprendizaje, dificultad y solución.]

## [Quinto integrante pendiente de resolver con el docente]

[PENDIENTE: incorporar identidad y conclusión individual real si corresponde.]

# 13. Recomendaciones

1. Incorporar una API intermedia antes de una distribución pública, de modo que las credenciales SQL permanezcan en el servidor y cada operación tenga autorización y límites de solicitudes.
2. Implantar restablecimiento administrativo de contraseñas, control de intentos centralizado y recuperación de sesiones, sin almacenar contraseñas recuperables.
3. Completar la validación de los contratos de Azure, las pruebas de concurrencia y la estrategia de copia y restauración antes de utilizar datos reales.
4. Incorporar coordinación de Delivery y un procedimiento de devoluciones si el negocio lo requiere, manteniendo su trazabilidad.
5. Centralizar el almacenamiento autorizado de imágenes y facilitar la configuración de contacto, intervalos y datos del restaurante.
6. Mejorar la recuperación ante confirmaciones inciertas después de reinicios y revisar periódicamente la retención y vencimiento de tokens de seguimiento.
7. Mantener las pruebas automatizadas, la revisión visual en distintos DPI y la validación de impresión como parte de cada entrega.

# Anexo A. Tabla de responsabilidades

**Grupo N.°:** [PENDIENTE]  
**Nombre del negocio:** BURDABITES

| Integrante | Cédula | Parte que desarrolló | Herramienta que explica |
|---|---|---|---|
| Integrante B [apellido pendiente] | [PENDIENTE] | [PENDIENTE: contribución real] | [PENDIENTE] |
| Integrante A [apellido pendiente] | [PENDIENTE] | [PENDIENTE: contribución real] | [PENDIENTE] |
| Integrante C [apellido pendiente] | [PENDIENTE] | [PENDIENTE: contribución real] | [PENDIENTE] |
| Integrante D [apellido pendiente] | [PENDIENTE] | [PENDIENTE: contribución real] | [PENDIENTE] |
| [PENDIENTE: quinto integrante por resolver] | [PENDIENTE] | [PENDIENTE] | [PENDIENTE] |

[PENDIENTE DEL EQUIPO: indicar junto a la tabla cuál de las tres herramientas no fue desarrollada en el Parcial por ningún integrante y cómo se verificó esa condición.]

# Anexo B. Manuales y material técnico

Incorporar como anexos, según la organización final del documento:

- Manual de instalación: `01_Instalacion.md`.
- Configuración y diagnóstico de Azure: `02_Azure.md`.
- Manuales de cliente y administración: `03_Manuales.md`.
- Diccionario y procedimientos: `05_Base_de_datos.md`.
- Detalle de herramientas y formato CSV: `06_Herramientas.md`.
- Resultados y alcance de evidencias: `08_Evidencias.md`.
- Guía de sustentación: `09_Sustentacion.md`.

[PENDIENTE: anexar la salida real de compilación y pruebas de la versión final, el diagrama exportado, las capturas seleccionadas y los resultados de segunda computadora/SQL sin incluir credenciales.]
