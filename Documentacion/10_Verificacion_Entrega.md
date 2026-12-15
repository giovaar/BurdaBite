# Verificación y entrega

El equipo confirmó la entrega y la defensa del proyecto semestral. El [registro de progreso](../PROGRESO.md) documenta el respaldo de la versión definitiva y la verificación posterior. Las indicaciones académicas de esta guía corresponden a la preparación del paquete.

- Compila Debug y Release. Ejecuta las pruebas de negocio y el verificador de interfaz. Para integración LocalDB prepara una instancia desechable con Database/00_Instalacion_Burda_Local.sql desde la raíz, con SQLCMD y **-f 65001**. Define BURDABITE_QA_LOCAL, BURDABITE_QA_CONEXION, BURDABITE_QA_USUARIO, BURDABITE_QA_CLAVE y BURDABITE_QA_PROVISIONAR solo en el proceso. Genera una clave efímera.
- Las capturas de módulos y pruebas de integración son locales. El usuario confirmó que Visual Studio Designer abre las pantallas. Quedan pendientes la comprobación visual de la versión final en Azure y la impresión física.
- El enunciado exige un archivo **PF_GrupoNN_NombreDelNegocio** con la solución, el script, el diagrama, Word y PDF y un PowerPoint de hasta diez diapositivas. Para informe y presentación usa **PF_GNN – (Inicial Apellido, Nombre – …)**.
- Confirma el número en Moodle y completa las cédulas, responsabilidades, conclusiones individuales y herramienta inédita. Valida con el docente la composición de cuatro integrantes y la organización por proyectos de capa. Entrega la credencial de demostración de manera privada.
- Un integrante sube el comprimido a Virtual UTP. Si supera el límite de la tarea, confirma que el docente admite un enlace de Google Drive y limita el permiso de lectura.

## Resultados del cierre

En el cierre final Debug y Release compilaron con cero advertencias y cero errores. Pasaron **32/32 pruebas en cada configuración**. La distribución independiente restauró NuGet y repitió Release con 32/32. La integración LocalDB anterior sigue documentada; no se repitió durante este cierre.

El verificador WinForms cubrió 6 formularios, 20 controles, 312 escenarios geométricos y cuatro combinaciones de contraste, tanto en Entrega como en la distribución. Comprobó la apertura del catálogo desde el carrito vacío y los formatos de Clientes, Categorías, Pedidos, Pagos e Inventario. La prueba dirigida de Promociones sembró una fila temporal y verificó ProductoNombre, InicioPanama y FinPanama visibles/no vacíos, columnas técnicas ocultas y tipos FormattedValue correctos.

El script 27 se probó con una copia temporal que cambiaba la guardia exclusivamente a LocalDB. El modo consulta reportó el estado, la primera aplicación agregó 80 pedidos con seis estados y la segunda agregó cero filas. Los datos de partida de esa instancia eran locales. Azure SQL se mantiene como origen operativo. El equipo confirmó la conexión, 120 pedidos históricos, 40 productos activos y el script 25. La aplicación remota del script 27 se confirma en SSMS según la guía 02.

Los documentos usan el nombre institucional con **NN** mientras se confirma el número oficial del equipo. El grupo de clase se registra por separado. La cátedra solicita cinco integrantes y un proyecto WinForms con carpetas por capa. El equipo informado consta de cuatro personas y la solución separa las capas en proyectos. Se conserva un instalador SQL autocontenido para LocalDB con aprovisionamiento interactivo.
