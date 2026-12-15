# Colaboración y empaquetado

## Repositorio y ramas

El repositorio oficial es público y está en `https://github.com/giovaar/BurdaBite`. La rama estable es `main` y la integración colaborativa se realiza en `develop`.

Después de aceptar la invitación del propietario:

```powershell
git clone https://github.com/giovaar/BurdaBite.git
cd BurdaBite
git switch develop
git switch -c feature/mi-cambio
```

Antes de abrir una Pull Request hacia `develop`, comprueba `git status --short --branch`, compila Debug y Release, ejecuta las 17 pruebas y verifica la interfaz. Integra `main` únicamente versiones funcionales revisadas. No uses `force push` ni sobrescribas historial.

El propietario invita a cada integrante desde **Settings → Collaborators**, con el permiso mínimo necesario. Cada persona utiliza su propia cuenta de GitHub y sus propias credenciales locales. No se comparten tokens ni cadenas de conexión en el repositorio.

## Configuración local

1. Abre `BurdaBite.slnx` en Visual Studio 2026 con la carga de escritorio y el SDK .NET 10. El archivo `BurdaBite.slnLaunch` ya marca **BurdaBite.Presentacion** como proyecto ejecutable; si el IDE conserva otra selección personal, usa clic derecho sobre ese proyecto → **Establecer como proyecto de inicio**. `BurdaBite.Datos` es una biblioteca y no debe iniciarse.
2. Restaura NuGet, compila Debug y Release e inicia Presentación en modo de demostración.
3. Ejecuta Tests y el recorrido manual. Verifica el instalador SQL y la suite únicamente en una instancia local desechable.
4. Configura Azure solo si tu tarea lo requiere. Conserva temporalmente las variables `BURGERBITE_*`, la base `BurgerBite_Dev` y los identificadores SQL existentes por compatibilidad. Sigue la [guía de Azure](02_Azure.md) y no apliques migraciones sin autorización.

## Acceso individual a Azure SQL

- El responsable proporciona a cada integrante su identidad por un canal privado autorizado. Comprueba su existencia y permisos antes de usarla.
- El responsable de Azure revisa en el firewall del servidor la IP saliente de cada estación y agrega solo los accesos autorizados. Una regla de firewall no concede permisos SQL ni sustituye la autenticación.
- Configura `BURGERBITE_CONNECTION_STRING` para el flujo público. Las variables administrativa y de aprovisionamiento corresponden únicamente a estaciones internas autorizadas; no se comparten con todo el grupo.
- No guardes las cadenas en `.env`, código, capturas, historial de comandos ni documentación. Usa variables de entorno de la estación y comprueba el resultado con los diagnósticos descritos en [Conexión a Azure](02_Azure.md).
- Si el modo conectado está seleccionado y falla SQL, conserva el error y solicita revisión: no cambies a datos locales como si fueran resultados de Azure.

## Segunda computadora y paquete

1. Clona el repositorio privado en una carpeta limpia y repite restauración, compilación, pruebas y arranque antes de la entrega.
2. Para el paquete académico, crea `PF_GrupoNN_BurdaBite.zip` con la solución, los proyectos, SQL, requisitos y documentos finales.
3. Excluye `.git`, `bin`, `obj`, `.vs`, `.dotnet-cli`, configuraciones privadas, datos de ejecución, cadenas de conexión, respaldos y archivos temporales.
4. Extrae el comprimido en otra carpeta limpia y repite las validaciones antes de entregarlo.
