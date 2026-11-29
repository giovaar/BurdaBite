# Colaboración y empaquetado

## Repositorio y ramas

El repositorio oficial es privado: `https://github.com/giovaar/BurdaBite`. La rama estable es `main` y la integración colaborativa se realiza en `develop`.

Después de aceptar la invitación del propietario:

```powershell
git clone https://github.com/giovaar/BurdaBite.git
cd BurdaBite
git switch develop
git switch -c feature/mi-cambio
```

Antes de abrir una Pull Request hacia `develop`, comprueba `git status --short --branch`, compila Debug y Release, ejecuta las 16 pruebas y verifica la interfaz. Integra `main` únicamente versiones funcionales revisadas. No uses `force push` ni sobrescribas historial.

El propietario invita a cada integrante desde **Settings → Collaborators**, con el permiso mínimo necesario. Cada persona utiliza su propia cuenta de GitHub y sus propias credenciales locales. No se comparten tokens ni cadenas de conexión en el repositorio.

## Configuración local

1. Abre `BurdaBite.slnx` en Visual Studio 2026 con la carga de escritorio y el SDK .NET 10.
2. Restaura NuGet, compila Debug y Release e inicia Presentación en modo de demostración.
3. Ejecuta Tests y el recorrido manual. Verifica el instalador SQL y la suite únicamente en una instancia local desechable.
4. Configura Azure solo si tu tarea lo requiere. Conserva temporalmente las variables `BURGERBITE_*`, la base `BurgerBite_Dev` y los identificadores SQL existentes por compatibilidad. Sigue la [guía de Azure](02_Azure.md) y no apliques migraciones sin autorización.

## Segunda computadora y paquete

1. Clona el repositorio privado en una carpeta limpia y repite restauración, compilación, pruebas y arranque antes de la entrega.
2. Para el paquete académico, crea `PF_GrupoNN_BurdaBite.zip` con la solución, los proyectos, SQL, requisitos y documentos finales.
3. Excluye `.git`, `bin`, `obj`, `.vs`, `.dotnet-cli`, configuraciones privadas, datos de ejecución, cadenas de conexión, respaldos y archivos temporales.
4. Extrae el comprimido en otra carpeta limpia y repite las validaciones antes de entregarlo.
