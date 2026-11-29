# BurdaBite

Sistema de escritorio para un restaurante venezolano de comida rápida. Proyecto final de Herramientas de Programación Aplicada III, Universidad Tecnológica de Panamá. Equipo de Giovanny, Néstor, David y Luis.

**Repositorio privado:** [github.com/giovaar/BurdaBite](https://github.com/giovaar/BurdaBite)

## Requisitos

- Windows 10 u 11 compatible con .NET 10.
- SDK de **.NET 10** (el proyecto fue verificado con 10.0.403).
- **Visual Studio 2026** recomendado, con la carga de trabajo **Desarrollo de escritorio de .NET**.
- Acceso autorizado al repositorio privado. Azure SQL es opcional y se configura por separado.

Comprueba la instalación del SDK con:

```powershell
dotnet --version
```

## Instalación

Acepta la invitación del propietario y clona el repositorio:

```powershell
git clone https://github.com/giovaar/BurdaBite.git
cd BurdaBite
git switch develop
```

En Visual Studio abre [BurdaBite.slnx](BurdaBite.slnx), restaura los paquetes NuGet, selecciona **BurdaBite.Presentacion** como proyecto de inicio y presiona F5.

Desde PowerShell, en la raíz de la solución:

```powershell
$env:DOTNET_CLI_HOME = Join-Path $PWD '.dotnet-cli'
New-Item -ItemType Directory -Path $env:DOTNET_CLI_HOME -Force | Out-Null

dotnet restore BurdaBite.slnx -p:TargetPlatformDisplayName=Windows
```

La ruta local de `DOTNET_CLI_HOME` evita depender de un perfil de usuario de solo lectura. La propiedad `TargetPlatformDisplayName` permite que la CLI evalúe correctamente el SDK de Windows en esta solución; Visual Studio no necesita estos ajustes.

## Compilación y pruebas

```powershell
dotnet build BurdaBite.slnx --no-restore -c Debug -p:TargetPlatformDisplayName=Windows
dotnet build BurdaBite.slnx --no-restore -c Release -p:TargetPlatformDisplayName=Windows

dotnet run --project BurdaBite.Tests --no-build -c Debug -p:TargetPlatformDisplayName=Windows
dotnet run --project BurdaBite.Tests --no-build -c Release -p:TargetPlatformDisplayName=Windows
```

El ejecutable de pruebas reporta los 16 casos automatizados. Después de compilar, verifica también la estructura y el comportamiento geométrico de los 6 Forms y 20 UserControls:

```powershell
powershell -ExecutionPolicy Bypass -File Documentacion/Verificar_Interfaz.ps1 -Configuracion Debug
powershell -ExecutionPolicy Bypass -File Documentacion/Verificar_Interfaz.ps1 -Configuracion Release
```

## Ejecución y modo demostración

```powershell
dotnet run --project BurdaBite.Presentacion --no-build -c Debug -p:TargetPlatformDisplayName=Windows
```

Sin la variable `BURGERBITE_CONNECTION_STRING`, la aplicación abre en **Demostración local**, con datos ficticios y sin conectarse a Azure. Entra en **Administración** para elegir tu usuario y contraseña inicial; utiliza al menos 12 caracteres. En **Configuración → Cargar escenario académico** puedes agregar 40 ventas de aproximadamente 11 semanas y un pedido demorado.

Los datos nuevos se guardan en `%LOCALAPPDATA%\BurdaBite\demo.json`. Ese archivo contiene el verificador de la contraseña y códigos privados de seguimiento: no lo compartas ni lo agregues a Git.

## Configuración independiente de Azure

No necesitas Azure para desarrollar ni ejecutar las pruebas locales. El modo conectado usa `Microsoft.Data.SqlClient` y procedimientos almacenados parametrizados. Configura las credenciales únicamente en variables de entorno de tu estación; nunca en archivos del repositorio.

| Variable | Uso |
|---|---|
| `BURGERBITE_CONNECTION_STRING` | Catálogo, pedidos y seguimiento público. |
| `BURGERBITE_ADMIN_CONNECTION_STRING` | Administración desde una estación interna autorizada. |
| `BURGERBITE_PROVISION_CONNECTION_STRING` | Aprovisionamiento temporal del administrador inicial. |

Durante el renombrado comercial se conservan temporalmente los nombres de compatibilidad `BURGERBITE_*`, la base `BurgerBite_Dev`, los procedimientos, triggers y roles SQL existentes. Estos identificadores heredados no cambian el nombre oficial del proyecto. No ejecutes migraciones ni cambios remotos sin autorización. Consulta la [guía de Azure](Documentacion/02_Azure.md) antes de configurar el modo conectado.

## Arquitectura

La solución conserva cinco proyectos. Presentación llama a Negocio, Negocio llama a Datos y las tres capas usan Entidades. Tests ejercita las entradas de Negocio.

```text
BurdaBite.Presentacion → BurdaBite.Negocio → BurdaBite.Datos
          │                       │                    │
          └───────────────────────┴──→ BurdaBite.Entidades

BurdaBite.Tests → BurdaBite.Negocio y BurdaBite.Entidades
```

## Flujo de ramas

- `main`: versión funcional y estable.
- `develop`: integración del trabajo colaborativo.
- Crea ramas `feature/<descripcion-corta>` desde `develop` para cada cambio.
- Antes de publicar, actualiza tu rama, compila Debug y Release, ejecuta las 16 pruebas y revisa `git status`.
- Integra los cambios en `develop` mediante Pull Request y revisión de un compañero. Promueve a `main` únicamente versiones verificadas.
- No uses `force push`, no publiques secretos y no ejecutes cambios en Azure desde una rama de desarrollo.

## Instrucciones para los integrantes

1. El propietario debe invitar individualmente a cada compañero en **Settings → Collaborators** del repositorio privado.
2. Acepta la invitación, clona el repositorio y cambia a `develop`.
3. Crea tu rama de funcionalidad antes de editar y conserva la arquitectura y la compatibilidad con Windows Forms Designer.
4. No modifiques los archivos `*.Designer.cs` manualmente salvo que el cambio sea necesario y compatible con el diseñador.
5. Usa únicamente datos ficticios en demostraciones y pruebas. Cada integrante configura sus propias credenciales locales.
6. Ejecuta todas las validaciones antes de solicitar revisión. Consulta también la [guía de colaboración](Documentacion/13_Colaboracion.md).

## Documentación

- [Instalación](Documentacion/01_Instalacion.md)
- [Conexión a Azure](Documentacion/02_Azure.md)
- [Manuales de usuario y administración](Documentacion/03_Manuales.md)
- [Arquitectura y diagramas](Documentacion/04_Arquitectura.md)
- [Diccionario y procedimientos](Documentacion/05_Base_de_datos.md)
- [Siete herramientas](Documentacion/06_Herramientas.md)
- [Matriz de requisitos de la cátedra](Documentacion/07_Matriz_requisitos.md)
- [Evidencias y limitaciones](Documentacion/08_Evidencias.md)
- [Guía de sustentación y preguntas](Documentacion/09_Sustentacion.md)
- [Verificación y entrega](Documentacion/10_Verificacion_Entrega.md)
- [Borrador de informe](Documentacion/11_Borrador_Informe.md), [guion de presentación](Documentacion/12_Borrador_Presentacion.md) y [colaboración](Documentacion/13_Colaboracion.md)
- [Plan](PLAN.md) y [estado por fase](PROGRESO.md)
