# Respaldo y pruebas en SQL Server LocalDB

Azure SQL es el único origen operativo de la aplicación actual. El SQL autocontenido de LocalDB se conserva para reconstruir un entorno de respaldo o pruebas y para cumplir el formato académico. Ejecuta pruebas de integración únicamente en una instancia desechable.

## SSMS y orden

- Base nueva. Conéctate a **(localdb)\\MSSQLLocalDB** con autenticación de Windows y abre **master**. Activa **Query → SQLCMD Mode** y ejecuta **Create DB Local in SMS/00_Crear_BD_BurdaBite_Completa.sql**.
- Base existente. Selecciona **BurgerBite_Demo** y ejecuta **Create DB Local in SMS/04_Reparar_Objetos_Sin_Perder_Datos.sql** en modo SQLCMD. Este script conserva pedidos, pagos, clientes, productos y usuarios.
- Comprobación. Ejecuta **01_Verificar_Instalacion.sql**, **02_Consultas_Prueba.sql** y, opcionalmente, **03_Prueba_Pedido_Pago_Con_Rollback.sql** de la misma carpeta. Usa **Database/09_Pruebas_Integrales.sql** solo en una instancia desechable.

Consulta de verificación de datos, sin leer credenciales ni códigos privados:

```sql
SELECT DB_NAME() AS Base,
  (SELECT COUNT(*) FROM dbo.Producto WHERE Activo=1) AS ProductosActivos,
  (SELECT COUNT(*) FROM dbo.Cliente WHERE Activo=1) AS ClientesActivos,
  (SELECT COUNT(*) FROM dbo.Pedido) AS Pedidos,
  (SELECT COUNT(*) FROM dbo.Pedido WHERE Archivado=1) AS Archivados,
  (SELECT COUNT(*) FROM dbo.Insumo) AS Insumos;
SELECT MIN(FechaPedido) AS DesdeUtc, MAX(FechaPedido) AS HastaUtc FROM dbo.Pedido;
```

La instalación incluye 40 productos del menú autorizado con existencias ficticias, 15 clientes anónimos, 200 pedidos académicos en aproximadamente 3,5 meses, 199 pagos, cuatro archivados, promociones, meta y 16 insumos. Las cantidades de recetas son estimaciones. La fila de identidad de semilla queda desactivada y usa bytes aleatorios para asociar las metas. La cuenta del docente se crea por separado mediante SHA-256 de usuario normalizado, PBKDF2-SHA256 de contraseña y una sal aleatoria. Entrega sus datos de acceso al docente por el canal privado académico.

La base del propietario conserva los 30 registros previos y 15 clientes activos. Los nombres académicos solicitados se aplicaron solo en esa instancia y su información de contacto quedó vacía. Las fechas se almacenan en UTC y los períodos de negocio se calculan en Panamá.
