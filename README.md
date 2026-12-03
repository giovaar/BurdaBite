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

El ejecutable de pruebas reporta 26 casos automatizados. Después de compilar, verifica también filtros combinados, reposición, reactivación, gráfico de unidades, confirmación fija del carrito, estructura y comportamiento geométrico de los 6 Forms y 20 UserControls:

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

En **Configuración → Cargar 10 clientes y 20 pedidos** puedes agregar otra muestra ficticia, independiente del escenario académico: Nestor Martinez, Giovanny Arpaia, David Delgado, Luis Chung y seis clientes inventados, con dos pedidos por cliente. Incluye varios productos, descuentos, fechas y estados de pago. Solo se carga una vez y agrega existencias mediante movimientos de inventario; no modifica Azure.

En **Productos** se muestran inicialmente los Disponibles. Puedes consultar aparte Agotados o Deshabilitados, o elegir Todos los productos. **Retirar del catálogo** pide confirmación y conserva el registro; **Reactivar producto** permite recuperarlo. **Reponer existencias** abre la gestión de inventario del producto seleccionado. El menú de pedidos oculta los agotados; al reponer existencias vuelven a aparecer si están activos y su categoría también. Los deshabilitados permanecen ocultos.

En **Estadísticas → Unidades vendidas**, la agrupación inicial por Producto muestra las cantidades del período seleccionado. En **Pedidos → Imprimir factura** puedes revisar el comprobante y elegir impresora, incluido Microsoft Print to PDF si está instalado. La factura indica su carácter no fiscal y el modo de demostración cuando corresponde.

El menú prioriza platos principales y combos antes de bebidas y adicionales, con tarjetas compactas y precios destacados. En **Carrito**, el total y **Confirmar pedido** permanecen fijos mientras se desplazan los datos del pedido. Puedes seleccionar un cliente local o escribir un nombre, o usar **Consumidor final**. **Delivery** exige teléfono y dirección; los datos se conservan en el detalle y la factura. En modo conectado se transportan mediante las observaciones del contrato existente, sin migrar Azure; si el texto es demasiado largo, la aplicación solicita acortarlo.

En **Configuración** puedes guardar contacto, actualización de cocina (5–300 segundos) y alerta de demora (5–240 minutos). Se guardan por estación en `%LOCALAPPDATA%\BurdaBite\configuracion.local.json`; el contacto se refleja al cerrar administración y los tiempos se aplican al guardar. Antes de existir ese archivo se usan los valores de entorno compatibles.

El propietario autorizó el catálogo comercial de 40 productos, diez fotos originales, logo, colores, eslogan, Vía Porras y @burdabites. Al iniciar en demostración local se crea un respaldo y se carga el catálogo una sola vez con **20 unidades ficticias por producto**. Los productos genéricos anteriores se deshabilitan; sus pedidos y datos permanecen. Reiniciar conserva las existencias, el estado de productos y los ajustes posteriores.

Contacto confirmado: **+507 6797-1179**. Horario guardado literalmente: **todos los días de 6:30 p. m. a 11:30 p. m.**, confirmado por el propietario Consulta los [datos autorizados y sus fuentes](Documentacion/14_Propuesta_Datos_Reales.md) y la carpeta `../informacion-local` del espacio compartido. No se modificó Azure ni se inventaron datos fiscales.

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
- Antes de publicar, actualiza tu rama, compila Debug y Release, ejecuta las 26 pruebas y revisa `git status`.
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
