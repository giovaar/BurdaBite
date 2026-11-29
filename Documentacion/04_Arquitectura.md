# Arquitectura

Se conservó una sola solución y se reorganizó el formulario inicial con su Designer y sus recursos. Los tres proyectos operativos representan las capas de presentación, negocio y datos. Entidades es la biblioteca de contratos. Tests es un ejecutable separado.

```mermaid
flowchart LR
    P[Presentación · Windows Forms] --> N[Negocio · Tienda y Administración]
    N --> D[Datos · Almacén y SqlClient]
    P --> E[Entidades · Modelos y DTO]
    N --> E
    D --> E
    D --> A[Azure SQL · Identidades pública e interna]
    D --> L[Archivo JSON · Demostración]
    T[Pruebas] --> N
```

| Clase | Responsabilidad y métodos |
|---|---|
| FormularioPrincipal | Inicio, catálogo, carrito, seguimiento y apertura del login. |
| FormularioAcceso y FormularioAdministracion | Captura de credenciales, navegación, editores, cocina e informes. |
| Tienda | `Catalogo`, `Pedir` y `Seguir`. Valida el carrito y selecciona el proveedor al iniciar. |
| Administracion | Inicializa y protege la sesión. Valida catálogos, pedidos, pagos, stock, metas y archivos CSV. |
| AlmacenDemo | Lee el JSON y realiza cambios bajo un bloqueo de archivo con reemplazo al confirmar. |
| AzurePedidos | Fija opciones de conexión y transforma conjuntos de resultados del contrato público. |
| AzureAdministracion | Consulta el verificador y el estado del usuario. Ejecuta procedimientos administrativos y materializa una lectura comercial para las reglas e informes compartidos. |

## Diagrama de clases

```mermaid
classDiagram
    FormularioPrincipal --> Tienda
    FormularioPrincipal --> FormularioAcceso
    FormularioAdministracion --> Administracion
    FormularioAcceso --> Administracion
    Tienda --> AzurePedidos
    Tienda --> AlmacenDemo
    Tienda --> Administracion
    Administracion --> AlmacenDemo
    Administracion --> AzureAdministracion
    AzurePedidos ..> Articulo
    Articulo --> Producto
    Producto ..> Categoria
    Pedido "1" *-- "*" LineaPedido
    Pedido "1" *-- "*" Pago
    Pedido "1" *-- "*" Historial
    Promocion ..> Producto
    Movimiento ..> Producto
    Cumplimiento --> Meta
```

## Flujo de pedido

WinForms captura cantidades y observaciones. Negocio verifica modalidad, cantidad y unicidad de líneas. Datos envía una tabla `dbo.TipoDetallePedido` a Azure. El procedimiento propuesto valida productos y stock y determina los montos definitivos. El script propuesto conserva número y token para reintentos de una misma solicitud. En demostración, negocio realiza los cálculos dentro de una operación persistida como unidad.

## Autenticación

La cuenta local usa el nombre normalizado en UTF-8 con SHA-256. La clave se deriva con PBKDF2-HMAC-SHA256, sal criptográfica de 32 bytes, 600 000 iteraciones y resultado de 32 bytes. Las comparaciones se hacen con `CryptographicOperations.FixedTimeEquals`. Estos tamaños son compatibles con `UsuarioHash BINARY(32)`, `ContrasenaHash VARBINARY(64)` y `Sal VARBINARY(32)`. El inicio de Azure usa un verificador expuesto por un procedimiento interno. Cada operación administrativa verifica la sesión en Negocio y el proveedor conectado confirma que la cuenta sigue activa. La validación contra Azure queda pendiente.

Windows Forms usa .NET 10 para el cliente. El proyecto Datos usa el runtime Windows Desktop para aprovechar los ensamblados de plataforma que resuelve SqlClient en Windows. Entidades conserva `net10.0` y no depende de WinForms.
