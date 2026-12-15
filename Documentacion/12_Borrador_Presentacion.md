# Presentación de sustentación

Copia pública. Autoría del equipo BurdaBite, Universidad Tecnológica de Panamá.

Guion editable de **nueve diapositivas**, conforme a las páginas 8–9 del enunciado. La presentación y la demostración comparten diez minutos; después hay cinco minutos de preguntas. Mantener hasta seis líneas visibles por diapositiva, no leer el texto y sustituir todos los campos pendientes antes de exportar el PPTX.

## Contenido listo para trasladar a PowerPoint

### Diapositiva 1. BURDABITES

**Texto en pantalla**

```text
BURDABITES
Sabor que se queda
Sistema de gestión para comida rápida venezolana
Proyecto final de Herramientas de Programación Aplicada III
Grupo [N.°] · [Integrantes reales]
Facilitador: Docente del curso
```

**Apoyo visual:** [PENDIENTE: logos autorizados UTP/FISC y logotipo definitivo del negocio.]

**Nota del expositor:** presentar el negocio y al equipo sin leer nombres uno por uno si el tiempo lo exige. Completar cédulas en el informe, no necesariamente en esta diapositiva.

### Diapositiva 2. El negocio y el problema

**Texto en pantalla**

```text
Menú, existencias, cocina y cobros deben trabajar coordinados.
Los registros dispersos dificultan conocer disponibilidad y estados.
El administrador necesita historial para controlar y decidir.
BURDABITES centraliza pedidos, gestión y análisis.
```

**Apoyo visual:** [PENDIENTE: captura real de la bienvenida.]

**Nota del expositor:** explicar quién usa el sistema: el cliente realiza y sigue pedidos; el administrador mantiene la operación. Agregar la motivación real del equipo para elegir este negocio: [PENDIENTE DEL EQUIPO].

### Diapositiva 3. Objetivo y alcance

**Texto en pantalla**

```text
Objetivo: gestionar pedidos y apoyar el control comercial.
Catálogo, carrito y seguimiento privado para el cliente.
CRUD, inventario, cocina y pagos para la administración.
Informes, metas, estadísticas, alertas, comprobante y CSV.
No coordina reparto ni emite comprobantes fiscales.
```

**Apoyo visual:** [PENDIENTE: capturas reales de Menú y Carrito o una composición legible de ambas.]

**Nota del expositor:** señalar que Delivery clasifica el pedido y que la dirección/reparto se coordinan fuera del sistema. No afirmar que Azure ya fue validado.

### Diapositiva 4. Arquitectura en tres capas

**Texto en pantalla**

```text
Presentación: formularios, navegación y captura de datos.
Negocio: validaciones, reglas, cálculos y seguridad.
Datos: persistencia JSON local o SQL mediante ADO.NET.
Entidades: contratos compartidos; pruebas en proyecto separado.
```

**Apoyo visual:** diagrama `Presentación → Negocio → Datos`, con Entidades compartidas y sin flecha directa de formularios a Datos.

**Nota del expositor:** explicar que los formularios no contienen SQL. **Pendiente de resolver antes de exponer:** el enunciado pide un proyecto con carpetas y clases por tabla; la versión actual usa proyectos separados y servicios agrupados. No describir esa diferencia como cumplimiento literal sin autorización documentada del docente.

### Diapositiva 5. Base de datos

**Texto en pantalla**

```text
Pedido reúne detalles, pagos, historial y seguimiento.
Producto se relaciona con categoría, detalles e inventario.
PK, FK, UNIQUE y CHECK protegen la integridad.
Procedimientos parametrizados ejecutan consultas y acciones.
```

**Apoyo visual:** [PENDIENTE: diagrama de tablas exportado del SQL final, legible y con las relaciones principales resaltadas.]

**Nota del expositor:** explicar una relación, por ejemplo Pedido–DetallePedido–Producto, y por qué la baja lógica conserva las ventas históricas. La ejecución completa del script único final fue satisfactoria en LocalDB; se conservan conteos y prueba transaccional.

### Diapositiva 6. Seguridad del inicio de sesión

**Texto en pantalla**

```text
Usuario normalizado → UTF-8 → SHA-256.
Contraseña + sal aleatoria → PBKDF2-HMAC-SHA256.
La base guarda hashes y sal, no credenciales en texto plano.
Comparación en tiempo constante y espera tras tres fallos.
```

**Apoyo visual:** esquema sencillo de creación y verificación de credenciales; [PENDIENTE: evidencia redactada de la tabla Usuario para el informe, sin revelar secretos en la diapositiva].

**Nota del expositor:** un hash no se descifra; se deriva nuevamente la entrada y se comparan los bytes. La sal se genera con `RandomNumberGenerator`; la derivación actual usa 600 000 iteraciones y produce 32 bytes. Las identidades SQL separadas limitan infraestructura y no son perfiles de usuario del negocio.

### Diapositiva 7. Tres herramientas diferenciadoras

**Selección propuesta, pendiente de confirmación con el historial del Parcial de todos los integrantes.**

**Texto en pantalla**

```text
Alertas: stock crítico y pedidos con demora.
Metas comerciales: cobros confirmados frente al objetivo.
Evolución e informes: período, agrupación y exportación CSV.
[PENDIENTE: identificar cuál es inédita para todo el grupo.]
```

**Apoyo visual:** [PENDIENTE: una captura real por cada una de las tres herramientas seleccionadas, con datos visibles y una sola idea por captura.]

**Nota del expositor:** cada responsable explica entrada, regla, resultado y utilidad para el restaurante. Si la herramienta inédita corresponde a otra de las siete disponibles, sustituir la fila y la captura antes de cerrar el PPTX. No presentar esta selección como confirmada mientras falte ese contraste.

### Diapositiva 8. Conclusiones y mejoras

**Texto en pantalla**

```text
Integrante B: [PENDIENTE: aprendizaje y dificultad superada reales].
Integrante A: [PENDIENTE: aprendizaje y dificultad superada reales].
Integrante C: [PENDIENTE: aprendizaje y dificultad superada reales].
Integrante D: [PENDIENTE: aprendizaje y dificultad superada reales].
Mejoras: API intermedia, recuperación de cuenta y validación conectada.
```

**Apoyo visual:** ninguno obligatorio; priorizar legibilidad. Si se incorpora un quinto integrante conforme al enunciado, reemplazar una línea o reorganizar sin superar seis líneas.

**Nota del expositor:** cada persona redacta y explica su propia conclusión. No usar frases atribuidas por otro integrante. Las 30 pruebas base y la prueba integral LocalDB pueden mencionarse al responder, pero no sustituyen las conclusiones ni las validaciones pendientes.

### Diapositiva 9. Demostración y preguntas

**Texto en pantalla**

```text
Demostración en vivo
Acceso seguro y mantenimiento de registros.
Agregar · consultar · actualizar · desactivar · reactivar.
Tres herramientas con datos del negocio.
Preguntas
```

**Apoyo visual:** logotipo del negocio; evitar una captura que distraiga del cambio a la aplicación.

**Nota del expositor:** dejar preparada la aplicación y seguir el recorrido cronometrado de `09_Sustentacion.md`. La demostración debe ser en vivo; las capturas de las diapositivas no la sustituyen.

## Distribución sugerida del tiempo

El reparto de personas es una propuesta de organización, no una atribución de trabajo. Confirmarlo con los cinco integrantes reales.

| Tiempo acumulado orientativo | Acción |
|---|---|
| 0:00–0:45 | Portada, negocio y problema. |
| 0:45–1:35 | Objetivo y alcance. |
| 1:35–2:35 | Arquitectura y base de datos. |
| 2:35–3:20 | Seguridad. |
| 3:20–4:20 | Tres herramientas, conclusiones breves y transición. |
| 4:20–9:35 | Demostración en vivo de acceso, cuatro operaciones/reactivación y tres herramientas. |
| 9:35–10:00 | Cierre y paso a preguntas. |
| 10:00–15:00 | Preguntas individuales y grupales. |

**[PENDIENTE DE EVIDENCIA REAL: cronometrar el ensayo con el equipo completo y ajustar el guion a su tiempo efectivo.]**

## Revisión antes de exportar

- [ ] Nueve diapositivas, hasta seis líneas visibles cada una y texto legible sin lectura literal.
- [ ] Datos institucionales, grupo e integrantes completos; cinco integrantes resueltos con el docente.
- [ ] Capturas reales y autorizadas; diagrama exportado del SQL definitivo.
- [ ] Tres herramientas y condición de inédita confirmadas; responsables reales asignados.
- [ ] Conclusiones escritas por cada estudiante y ningún campo pendiente visible.
- [ ] Nombre del PPTX conforme a `PF_GNN – (Inicial Apellido, Nombre – …)` y copia incluida en el ZIP de entrega.
