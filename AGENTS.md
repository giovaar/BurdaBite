# BurdaBite

Mantener la dirección de dependencias descrita en README.md. Utilizar procedimientos parametrizados para Azure y mantener identificada la demostración. Las migraciones remotas, los cambios destructivos y el push requieren autorización. Nunca registrar secretos.

El nombre técnico de la solución es BurdaBite. Por autorización del propietario del 3 de diciembre de 2026, la identidad comercial mostrada en la aplicación es BURDABITES, con logo original y «Sabor que se queda». El repositorio oficial es `https://github.com/giovaar/BurdaBite`; `main` contiene la versión estable y `develop` la integración colaborativa. Conservar temporalmente las variables `BURGERBITE_*`, la base `BurgerBite_Dev`, los procedimientos, triggers y roles SQL existentes por compatibilidad. No modificar Azure durante el renombrado.

Mantener los archivos Designer.cs de formularios y controles. Las conexiones, archivos y autenticación se inicializan únicamente durante la ejecución. Los scripts 00, 07 y 09 son exclusivos de una base SQL Server local desechable. El script 11 consulta solo metadatos. El script 15 contiene la semilla comercial idempotente y requiere un usuario activo para las metas; su carga remota también exige autorización. Contrastar los contratos propuestos con los objetos remotos antes de preparar una migración.

## Metodología Gio Chambeador

- Trabajar por prioridad de entrega: recuperar el contexto documentado, inspeccionar lo ya implementado y avanzar directamente sobre los pendientes reales sin repetir análisis ni reconstruir servicios funcionales.
- Mantener cambios pequeños, cohesionados y compatibles con la arquitectura y el Windows Forms Designer; conservar la identidad visual y mejorar también distribución, jerarquía, navegación y espaciado.
- Cerrar cada bloque con el ciclo implementar, compilar, probar y registrar evidencia verificable. Distinguir siempre lo comprobado de lo pendiente y no inventar resultados, evidencias ni datos académicos.
- Resolver primero los defectos que bloquean los flujos esenciales. Cuando una dependencia externa esté bloqueada, documentar el desbloqueo exacto y continuar con el trabajo independiente.
- Preparar cambios de Azure y sus consultas de validación sin ejecutarlos remotamente; usar parametrización, contratos explícitos y operaciones de solo lectura para el diagnóstico.
- Mantener la documentación técnica, académica y PROGRESO.md sincronizados con el código. Redactar en español, optimizar el consumo de recursos y entregar una lista breve de acciones manuales pendientes.
- No exponer secretos, eliminar respaldos, contratar servicios ni hacer commits o push. Solicitar autorización para operaciones destructivas, migraciones remotas y cualquier mutación de Git.

## Entrega académica

La aplicación distribuida opera exclusivamente con Azure SQL. LocalDB y JSON se restringen a validación aislada. El script 25 arranca en modo consulta y el 26 se destina a una base Azure vacía. El comprimido excluye credenciales y salidas generadas.
