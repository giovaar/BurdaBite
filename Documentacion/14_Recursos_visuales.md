# Recursos visuales y procedencia

## Identidad

BurdaBite utiliza la paleta definida en `BurdaBite.Presentacion/Recursos/Tema.cs`: carbón `#171717`, amarillo `#FFB703`, naranja `#FB8500`, rojo `#E63946` y crema `#FFF8EF`. La tipografía es **Segoe UI**, incluida en Windows. Los iconos de navegación y las ilustraciones de comida se dibujan con GDI+ en `Recursos/Ilustraciones.cs`.

## Fuentes y licencias

| Recurso | Procedencia | Uso |
|---|---|---|
| Logotipo tipográfico BurdaBite | Creación original del proyecto mediante texto y formas GDI+. | Portada, acceso y navegación. |
| Iconos de navegación y estados | Trazos vectoriales originales incluidos en el código fuente. | Acciones públicas y administrativas. |
| Hamburguesas, pepitos, perros calientes, salchipapas, bebidas y adicionales | Ilustraciones vectoriales originales incluidas en el código fuente; no proceden de bancos de imágenes. | Portada y sustitución visual de productos sin fotografía. |
| Fotografías locales opcionales | Solo archivos propios, autorizados o con licencia compatible que el equipo agregue manualmente a `%LOCALAPPDATA%\BurdaBite\Imagenes`. | Catálogo y detalle comercial. |

No se incorporan fotografías de terceros al repositorio. Las ilustraciones integradas garantizan que la aplicación tenga contenido visual desde el primer arranque, incluso sin archivos externos. No se utilizan emojis como sustitutos generales de iconos.

Si el equipo agrega una fotografía, debe registrar aquí **archivo, autor, fuente, licencia/autorización y fecha** antes de incluirla en la entrega. No deben copiarse imágenes encontradas en Internet sin comprobar esos datos.

## Comprobación visual pendiente

La procedencia de los recursos no certifica su presentación en todos los equipos. La revisión manual en Visual Studio y Windows debe comprobar legibilidad, recortes, escalas 100/125/150 % y resoluciones 1366 × 768 y 1920 × 1080; los resultados reales se registran en `PROGRESO.md` y `08_Evidencias.md`.
