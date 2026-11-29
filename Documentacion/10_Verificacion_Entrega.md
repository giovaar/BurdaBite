# Verificación de entrega

Referencia obligatoria: enunciado de Proyecto Final, páginas 7–11. Marcar una casilla solo cuando exista evidencia real y revisable.

## 1. Brechas que deben resolverse antes de cerrar

- [ ] Obtener decisión del docente sobre la diferencia entre el requisito de **un proyecto con carpetas por capa y clases por tabla** y la solución actual de proyectos separados con servicios agrupados. Si no se autoriza, adaptar el código y actualizar toda la documentación.
- [ ] Cumplir o acordar explícitamente el requisito de **un solo script SQL** que cree base, tablas, procedimientos, datos y administrador inicial con hashes ya generados. Ejecutarlo completo en una base local desechable.
- [ ] Resolver la composición de **cinco integrantes** con el docente. README contiene cuatro nombres; no agregar una persona ficticia.
- [ ] Seleccionar tres herramientas adaptadas y confirmar que al menos una no fue desarrollada en el Parcial por ningún integrante.
- [ ] Completar el Anexo A con nombre, cédula, parte realmente desarrollada y herramienta que explicará cada integrante.

## 2. Comprobación programática de la versión final

Con Release compilado, ejecutar desde la raíz:

```powershell
powershell -NoProfile -File .\Documentacion\Verificar_Interfaz.ps1 -Configuracion Release
```

La prueba crea los 26 componentes, revisa dimensiones lógicas, Enter y Escape en el acceso y cuatro combinaciones de contraste. La simulación geométrica complementa, pero no reemplaza, el escalado real de Windows.

- [ ] Restaurar dependencias y compilar Debug y Release sin errores; registrar versión del SDK, fecha y salida.
- [ ] Ejecutar los dieciséis casos de `BurdaBite.Tests` en la versión final y conservar la salida sin modificar.
- [ ] Ejecutar la verificación de interfaz y guardar su resultado.
- [ ] Revisar que no haya secretos, cadenas de conexión, datos privados ni archivos de demostración en el paquete.

## 3. Pruebas manuales en Visual Studio 2026

### Diseñador, navegación y accesibilidad

- [ ] Abrir los seis formularios y veinte controles con **View Designer**. Seleccionar y editar un control estático, guardar y recompilar.
- [ ] Recorrer bienvenida, menú, categorías, búsqueda, estados vacíos, carrito, confirmación y seguimiento con Ctrl+M, Ctrl+K y Ctrl+S.
- [ ] Repetir en 1366 × 768 y 1920 × 1080, con escalas de Windows 100 %, 125 % y 150 %. Revisar maximizar/restaurar, foco, orden de tabulación, Enter en la acción principal, Escape/Cancelar, desbordamientos y nombres extensos.
- [ ] Mostrar una imagen local autorizada y una tarjeta sin fotografía. Verificar archivo ausente, modo oscuro del sistema, texto largo y producto agotado.
- [ ] Confirmar que nombre y logo del negocio aparecen en el login y en el formulario principal.

### Acceso, CRUD y operación

- [ ] Configurar el administrador local, alternar visibilidad de contraseña, comprobar mensaje genérico y espera tras tres fallos, entrar y cerrar sesión.
- [ ] En **dos tablas como mínimo**, agregar con validación y mensaje, consultar con búsqueda/filtro, seleccionar una fila para llevar datos al editor, actualizar el registro seleccionado y desactivar con confirmación.
- [ ] Mostrar desactivados, reactivar y comprobar mismo código, historial, reaparición en listas activas y actualización automática después de cada operación.
- [ ] Ajustar a cero y devolver stock. Abrir historial y auditoría desde Configuración.
- [ ] Confirmar un pedido, recorrer las etapas de cocina, entregar uno y cancelar otro. Comprobar seguimiento privado, filtro por fecha/estado, reposición de existencias y marca de demora.
- [ ] Probar pagos parciales, referencia repetida, monto superior al saldo, confirmación y anulación de un pago pendiente.

### Herramientas, datos e impresión

- [ ] Cargar el escenario académico y comprobar diez registros en **cada tabla de catálogo** y 40 movimientos distribuidos en un período de dos a cinco meses.
- [ ] Ejecutar las tres herramientas elegidas con datos que produzcan un resultado visible. Guardar una captura titulada de cada una y anotar responsable y aporte.
- [ ] Revisar evolución, informe por fechas, exportación CSV, metas, estadísticas y alertas; importar primero un CSV inválido y después uno válido.
- [ ] Abrir el comprobante no fiscal, comprobar descuentos y totales y validar impresión y paginación con un pedido extenso, también a 150 % de escala.

### SQL, Azure y otra computadora

- [ ] En una base **local desechable**, ejecutar el script único final y sus pruebas. Verificar tablas, restricciones, procedimientos, datos, administrador precalculado y diagrama coincidente.
- [ ] En una segunda computadora, extraer el ZIP, restaurar, compilar y ejecutar desde cero con el script entregado. Registrar resultado real.
- [ ] Tras autorización y contraste de metadatos, iniciar Azure con la identidad pública y verificar catálogo, fallo de red, pedido y seguimiento. En una estación interna, validar aprovisionamiento, acceso y módulos administrativos con otra identidad. Probar concurrencia y reintentos solo en una copia de prueba.

## 4. Documento escrito

- [ ] Trasladar `11_Borrador_Informe.md` a Word y completar todos los campos `[PENDIENTE...]` con información o evidencia real.
- [ ] Portada con logos autorizados UTP y FISC, título, nombre/logo del negocio, integrantes con cédula, grupo, facilitador **Ing. Misael A. Reyes A.** y fecha.
- [ ] Configurar carta (8.5 × 11), Arial 11, interlineado sencillo, espacio anterior de 6 puntos y texto justificado.
- [ ] Aplicar estilos de Word; insertar índice general e índice de ilustraciones automáticos y actualizarlos antes de exportar.
- [ ] Incluir introducción con sector, motivación real y tecnologías; identidad; objetivos; alcance de lo que hace y no hace; metodología y Anexo A.
- [ ] Describir clases, función y métodos principales de cada capa; insertar diagrama de tablas explicado y coherente con el SQL final.
- [ ] Explicar con palabras propias hash frente a cifrado, SHA-256, UTF-8, sal aleatoria, almacenamiento de bytes y restablecimiento. Insertar captura redactada de Usuario sin texto plano.
- [ ] En Seguridad del **documento final para el docente**, indicar el usuario y contraseña de prueba dedicados exigidos por el enunciado. No escribirlos en este repositorio ni reutilizar secretos de Azure.
- [ ] Presentar reglas, tipos y rangos; cada pantalla con captura real y título inferior; login, cuatro operaciones, reactivación y tres herramientas.
- [ ] Incorporar una conclusión por estudiante con aprendizaje, dificultad real y solución, además de recomendaciones.
- [ ] Revisar redacción y ortografía; verificar **mínimo diez páginas sin contar anexos** después de insertar el contenido definitivo.
- [ ] Exportar el Word revisado a PDF y comprobar que índices, imágenes, tablas y saltos sean legibles.

## 5. Presentación y defensa

- [ ] Crear el PPTX a partir de `12_Borrador_Presentacion.md`, con nueve diapositivas y un máximo de seis líneas de texto por diapositiva.
- [ ] Usar capturas reales, no imágenes de otra aplicación; incluir diagrama de base y esquema sencillo de hash/sal.
- [ ] Completar una línea de conclusión por integrante y las mejoras futuras.
- [ ] Ensayar **diez minutos en total entre diapositivas y demostración**, reservando después cinco minutos para preguntas. Todos presentan brevemente.
- [ ] Hacer demostración en vivo de login, agregar, consultar/seleccionar, actualizar, eliminar lógicamente y las tres herramientas. La captura no sustituye la demostración.
- [ ] Practicar que cada integrante explique el código declarado en el Anexo A y responda preguntas sobre otras capas y módulos.
- [ ] Confirmar asistencia de todos y preparar el escenario ficticio sin alterar datos reales.

## 6. Nombres, paquete y carga en VIRTUAL UTP

- [ ] Completar el grupo y los nombres/cédulas antes de generar nombres de archivo.
- [ ] Nombrar el comprimido `PF_GrupoNN_BurdaBite.zip`.
- [ ] Aplicar al documento y a la presentación el formato solicitado por la cátedra: `PF_GNN – (Inicial Apellido, Nombre – Inicial Apellido, Nombre – …)`, sustituyendo los campos con los integrantes reales. Mantener el mismo nombre base en Word, PDF y PPTX.
- [ ] Incluir solución y código, script SQL completo, diagrama de tablas en PDF o imagen, informe Word y PDF y presentación PPTX.
- [ ] Excluir `bin`, `obj`, `.vs`, `.dotnet-cli`, configuraciones personales, datos de ejecución, archivos temporales y credenciales.
- [ ] Extraer el ZIP en una carpeta limpia, revisar su contenido y repetir restauración, compilación y arranque.
- [ ] Designar al único integrante que subirá el archivo a VIRTUAL UTP, comprobar fecha/hora límite y conservar la confirmación de carga.

**No afirmar que la entrega está completa mientras permanezca pendiente cualquier requisito literal sin una decisión documentada del docente.**
