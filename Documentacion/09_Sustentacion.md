# Guía de sustentación

Copia pública. Autoría del equipo BurdaBite, Universidad Tecnológica de Panamá.

La cátedra asigna **diez minutos en total para presentación y demostración**, seguidos de cinco minutos de preguntas. Todos los integrantes presentan brevemente, explican su parte declarada y pueden recibir una pregunta al azar sobre otra parte. La evaluación de explicación y respuesta es individual.

El guion de diapositivas está en `12_Borrador_Presentacion.md`. Antes de exponer, confirmar el origen de datos, resolver las diferencias estructurales señaladas en la matriz y ensayar con el equipo completo. Una captura sirve de apoyo en las diapositivas, pero **no sustituye la demostración en vivo**.

## 1. Preparación obligatoria

- [ ] Resolver con el docente la organización de un proyecto/carpetas y clases por tabla frente a los proyectos actuales y la composición de cinco integrantes. El script SQL único con administrador precalculado ya existe y fue ejecutado en LocalDB.
- [ ] Completar el Anexo A con contribuciones reales y seleccionar las tres herramientas. Confirmar cuál no fue desarrollada en el Parcial por ningún integrante.
- [ ] Usar una copia de demostración con datos ficticios; no operar sobre información real ni modificar Azure durante la exposición.
- [ ] Verificar que el administrador de prueba funciona y entregar sus credenciales en la sección Seguridad del documento final, como exige la cátedra, sin publicarlas en el repositorio.
- [ ] Cargar el escenario académico una sola vez en el almacén elegido y revisar catálogo, stock, pedido demorado, metas e informes.
- [ ] Preparar un registro nuevo de prueba para el CRUD y anotar sus valores. Comprobar que pueda desactivarse y reactivarse sin afectar otros datos.
- [ ] Ensayar impresión con un destino disponible si se mostrará el comprobante. No prometer una impresión que no haya sido probada.
- [ ] Abrir la solución y la aplicación antes de iniciar, revisar red/fuentes de datos y dejar visibles los archivos que cada persona explicará.
- [ ] [PENDIENTE DE EVIDENCIA REAL: registrar fecha, duración y resultado del ensayo completo.]

## 2. Recorrido cronometrado sugerido

El siguiente orden busca terminar las diapositivas alrededor del minuto 4:20 y reservar el resto para el sistema. Es una guía ajustable, no un resultado de ensayo.

| Tiempo orientativo | Acción y explicación |
|---|---|
| 0:00–1:35 | Portada, negocio, problema, objetivo y alcance. Explicar qué hace y qué no hace. |
| 1:35–3:20 | Arquitectura, base de datos y seguridad. Mostrar dependencias, una relación y el esquema hash/sal. |
| 3:20–4:20 | Tres herramientas y conclusiones individuales breves. Anunciar el paso a la aplicación. |
| 4:20–5:00 | **Login:** contraseña oculta, acceso correcto y sesión administrativa. El bloqueo puede explicarse sin consumir la espera. |
| 5:00–6:45 | **CRUD:** agregar un registro válido; consultar/filtrar y seleccionarlo; actualizarlo; desactivarlo con confirmación; mostrar desactivados y reactivarlo. Señalar mensajes y refresco de lista. |
| 6:45–8:45 | **Tres herramientas seleccionadas:** mostrar una entrada, regla y resultado en cada una. Usar datos que ya activen alertas, meta e informe si esas son las confirmadas. |
| 8:45–9:35 | Mostrar pedido/cocina/seguimiento o una herramienta adicional solo si el tiempo lo permite; no sacrificar los elementos obligatorios. |
| 9:35–10:00 | Cierre, estado real de validaciones pendientes y paso a preguntas. |
| 10:00–15:00 | Preguntas grupales e individuales. |

Si el equipo selecciona otras herramientas, sustituir el bloque correspondiente y volver a cronometrar. La rúbrica menciona las cuatro operaciones y tres herramientas: consultar/seleccionar debe mostrarse, aunque el enunciado resumido nombre agregar, actualizar y eliminar.

## 3. Explicación breve de cada bloque

### Negocio y alcance

BurdaBite coordina menú, pedidos, existencias, cocina y cobros para un restaurante venezolano de comida rápida. El cliente compra sin crear una cuenta y utiliza un token privado para seguir su pedido. El administrador mantiene catálogos y consulta indicadores. Delivery solo clasifica el pedido; el comprobante no es fiscal y la devolución de dinero confirmada sigue un proceso externo.

[PENDIENTE DEL EQUIPO: incorporar la razón real por la que eligió el negocio y el significado del nombre/logotipo.]

### Arquitectura

Explicar el recorrido de un dato: un formulario captura la entrada, Negocio valida y Datos guarda o consulta. Los formularios no contienen SQL. Entidades comparte contratos y Tests ejercita servicios.

No ocultar la diferencia con el enunciado: la versión actual usa proyectos separados y servicios agrupados, mientras la cátedra solicita un proyecto con carpetas y clases por tabla. [PENDIENTE: exponer la decisión del docente o la adaptación final; no improvisar una justificación de cumplimiento literal.]

### Base de datos

Elegir una relación y explicarla con un ejemplo: un pedido contiene varias líneas y cada línea señala un producto; los pagos y el historial pertenecen al pedido. La baja lógica cambia `Activo` y conserva las líneas históricas. Los procedimientos de consulta y acción se llaman desde Datos con parámetros.

No afirmar que el script completo o Azure ya funcionan si al momento de exponer siguen pendientes. Distinguir la demostración JSON de la instalación SQL.

### Seguridad

En el alta, el usuario normalizado se convierte a UTF-8 y se procesa con SHA-256. La contraseña se deriva con PBKDF2-HMAC-SHA256, una sal aleatoria de 32 bytes y 600 000 iteraciones. En el inicio se repite la derivación con la sal guardada y se comparan bytes en tiempo constante. Tras tres fallos hay espera temporal y el mensaje no revela cuál dato fue incorrecto.

Las identidades SQL públicas e internas separan permisos de infraestructura; no equivalen a roles de usuarios del restaurante. El acceso conectado todavía requiere evidencia de sus contratos.

## 4. Preguntas de defensa que debe comprender todo el equipo

Las respuestas son una base técnica para estudiar, no un texto para recitar sin comprender. Cada persona debe poder señalar el código o procedimiento correspondiente.

### Arquitectura, datos y validaciones

| Pregunta | Idea que debe explicar |
|---|---|
| ¿Por qué usar capas? | Separa interfaz, reglas y persistencia. Permite cambiar el almacenamiento sin trasladar SQL a los formularios y facilita probar Negocio. |
| ¿Qué recorrido sigue una operación de productos? | La vista captura/selecciona, `Administracion.Guardar` valida y el proveedor de Datos persiste; la vista vuelve a consultar para refrescar. |
| ¿Dónde se calcula el hash? | En Negocio. Datos almacena o recupera los bytes; el formulario solo captura la entrada. |
| ¿Por qué Entidades no debe depender de Windows Forms? | Porque representa datos compartidos entre capas y no necesita conocer controles ni eventos visuales. |
| ¿La estructura actual cumple literalmente el enunciado? | No en su organización: existen proyectos separados y servicios agrupados frente a un proyecto/carpetas y clases por tabla. Debe mostrarse la decisión docente o el ajuste final. |
| ¿Cómo se conecta con SQL Server? | Datos abre una conexión cifrada con `Microsoft.Data.SqlClient` y llama procedimientos mediante parámetros. El detalle del pedido puede enviarse como TVP. |
| ¿Por qué no concatenar las entradas en SQL? | Los parámetros transportan valores con su tipo y evitan convertir una entrada en instrucciones, además de separar datos del comando. |
| ¿Qué ocurre si la base no está disponible? | El acceso se ejecuta con manejo de errores y la interfaz informa el problema. En modo Azure no se cambia silenciosamente a demostración. La prueba real de conectividad queda pendiente hasta ejecutarla. |
| ¿Cómo se comprueba que una actualización afectó al registro? | La operación debe verificar el resultado del procedimiento/comando y refrescar la selección. Explicar el contrato concreto del código final, sin inventar un valor de filas afectadas. |
| ¿Por qué los importes del carrito no son definitivos? | Porque el catálogo pudo cambiar mientras estaba abierto. Al confirmar se vuelven a validar precios, promociones y existencias. |
| ¿Qué sucede si cambia el inventario mientras el carrito está abierto? | El proveedor verifica stock al confirmar y rechaza una cantidad que ya no puede atenderse. |
| ¿Cómo se evita descontar stock dos veces? | El identificador de solicitud reconoce reintentos del mismo pedido. La reserva local se ejecuta dentro del cambio protegido; el contrato SQL propuesto vincula solicitud y pedido transaccionalmente y requiere prueba remota. |
| ¿Qué pasa si se elimina un producto o cliente? | No se borra físicamente: cambia `Activo`. Las ventas y líneas anteriores conservan sus referencias y el registro puede reactivarse. |
| ¿Cómo se evita una carga parcial de CSV? | Se validan todas las filas y códigos antes de publicar el lote. Si una fila falla, se rechaza la operación sin incorporar una parte. |

### Hash, sal y acceso

| Pregunta | Idea que debe explicar |
|---|---|
| ¿Qué diferencia hay entre hash y cifrado? | El hash genera una huella para verificación y no está diseñado para revertirse. El cifrado permite recuperar el original con la clave correspondiente. |
| ¿Por qué no se puede “descifrar” una contraseña con hash? | Porque no se guardó una versión cifrada del original. Para verificar se deriva otra vez la entrada y se comparan los resultados. |
| ¿Qué clases de C# intervienen? | `SHA256` para el usuario, `RandomNumberGenerator` para la sal, `Rfc2898DeriveBytes.Pbkdf2` para la contraseña y `CryptographicOperations.FixedTimeEquals` para comparar. |
| ¿Por qué convertir el usuario a bytes y por qué UTF-8? | Las funciones criptográficas procesan bytes. UTF-8 proporciona una codificación explícita y reproducible después de normalizar el texto. |
| ¿Qué es la sal y por qué cada cuenta tiene una? | Es un valor aleatorio incorporado a la derivación. Evita que contraseñas iguales produzcan el mismo verificador entre cuentas. |
| ¿La sal debe mantenerse secreta? | No; se necesita para repetir la derivación y se guarda junto al hash. La contraseña sí debe permanecer fuera del almacenamiento. |
| ¿Por qué PBKDF2 y no solo SHA-256 para la contraseña? | PBKDF2 repite el trabajo deliberadamente y aumenta el costo de probar muchas contraseñas; un hash rápido solo no ofrece ese costo adicional. |
| ¿Cómo se guardan los bytes? | En JSON se representan como Base64. SQL puede conservarlos directamente en `BINARY` o `VARBINARY`; los tamaños del contrato están documentados. |
| ¿Por qué el usuario también se guarda como hash? | El enunciado exige no conservar el nombre de acceso en texto plano. Una huella determinista permite buscar la cuenta después de normalizarla. |
| ¿Qué sucede tras tres intentos? | Se inicia una espera temporal en la instancia de acceso. No se informa si falló el usuario o la contraseña. |
| ¿Cómo se restablece una contraseña olvidada? | No se recupera la anterior. Tras verificar la identidad, se genera una nueva contraseña, sal y verificador. Falta una pantalla específica para este proceso. |
| ¿Por qué hay identidades SQL distintas si el sistema tiene un administrador? | Son credenciales técnicas de conexión que reducen permisos de los flujos público e interno; no son cuentas ni roles del personal del restaurante. |

### Operación y herramientas

| Pregunta | Idea que debe explicar |
|---|---|
| ¿Cómo se evita ver un pedido ajeno? | El seguimiento exige un token privado aleatorio; conocer solamente el número no basta para consultar el estado. |
| ¿Qué ocurre al cancelar un pedido? | Se valida el estado y las reglas de cobros, se revierten existencias reservadas y se anulan pagos pendientes cuando corresponde. |
| ¿Cómo se previenen cobros dobles o referencias repetidas? | La interfaz limita confirmaciones simultáneas y Negocio rechaza referencias duplicadas y montos superiores al saldo. El comprobante y la confirmación del pago son operaciones separadas. |
| ¿Cuál es la diferencia entre venta neta y cobros? | La venta neta proviene de pedidos vigentes después del descuento. Los cobros son pagos confirmados y pueden pertenecer a otra fecha. |
| ¿Qué fecha utiliza una meta? | La fecha de confirmación de los cobros dentro del período, interpretado con el calendario de Panamá. |
| ¿Por qué no se reparte un pago entre todos los productos en estadísticas? | Porque el modelo no siempre conoce una asignación del cobro por línea; repartirlo inventaría una precisión inexistente. |
| ¿Qué activa una alerta? | Stock cero, stock igual o inferior al mínimo, o un pedido activo que alcanza el umbral de demora. |
| ¿Qué aporta cada herramienta seleccionada? | [PENDIENTE: cada responsable explica entrada, datos utilizados, regla, salida y decisión que facilita en su herramienta real]. |
| ¿Cuál herramienta es inédita para todo el grupo? | [PENDIENTE: respuesta confirmada con el historial del Parcial de los cinco integrantes; no deducirla solo por el nombre de la pantalla]. |
| ¿Qué cubren las pruebas? | Once casos de servicios registrados en Debug y Release, además de instanciación y geometría de interfaz. No sustituyen revisión visual, impresión, script completo, segunda PC ni Azure. |

## 5. Responsabilidades por confirmar

El siguiente reparto sirve para organizar la revisión y **no acredita contribuciones**. Debe reemplazarse por el Anexo A real:

| Integrante | Parte propuesta para revisar |
|---|---|
| Integrante B | Solución, dependencias, acceso SQL y conexión. |
| Integrante A | Sesiones, pedidos, stock y pagos. |
| Integrante C | Interfaz pública, gestión y cocina. |
| Integrante D | CSV, informes, metas, alertas y comprobantes. |
| [Quinto integrante pendiente] | [PENDIENTE: resolver composición y responsabilidad con el docente]. |

Antes de la defensa, cada integrante debe poder abrir su parte, explicar un método sin leerlo literalmente y responder al menos una pregunta de Presentación, Negocio, Datos, base de datos y herramientas.

## 6. Contingencia honesta durante la demostración

- Si Azure no está disponible, identificar la pantalla como **Demostración local** y continuar con datos ficticios si el docente lo permite. No presentar resultados locales como evidencia de procedimientos remotos.
- Si una operación falla, mostrar el mensaje, no ocultarlo ni forzar otra operación. Explicar la validación o el pendiente y continuar por el recorrido ensayado.
- Si la impresora no está disponible, no afirmar que se imprimió. La vista previa puede mostrarse solo si funciona; la prueba de impresión queda identificada como pendiente.
- Mantener las capturas en las diapositivas como apoyo visual, pero realizar las operaciones obligatorias en vivo.
- No improvisar migraciones, altas de usuarios Azure, cambios destructivos ni uso de credenciales durante la exposición.

## 7. Cierre de preparación

[PENDIENTE DEL EQUIPO: completar PPTX, datos institucionales, capturas, Anexo A y conclusiones individuales; realizar la demostración completa y anotar aquí el tiempo real, las dificultades observadas y los ajustes efectuados.]
