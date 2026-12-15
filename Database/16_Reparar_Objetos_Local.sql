:ON ERROR EXIT
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO
-- Reparación no destructiva de objetos SQL para una base local ya creada.
-- Ejecutar desde la raíz del repositorio. No crea ni elimina la base y no carga datos.
IF CONVERT(INT, SERVERPROPERTY('EngineEdition')) IN (5, 8)
    THROW 50001, N'Este script es exclusivo de SQL Server local.', 1;
IF DB_NAME() <> N'BurgerBite_Demo'
    THROW 50001, N'Conéctate a BurgerBite_Demo antes de reparar los objetos.', 1;
IF OBJECT_ID(N'dbo.Categoria', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Producto', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Cliente', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Pedido', N'U') IS NULL
   OR OBJECT_ID(N'dbo.DetallePedido', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Pago', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
   OR OBJECT_ID(N'dbo.MovimientoInventario', N'U') IS NULL
   OR OBJECT_ID(N'dbo.HistorialPedido', N'U') IS NULL
   OR OBJECT_ID(N'dbo.MetaVenta', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Promocion', N'U') IS NULL
   OR OBJECT_ID(N'dbo.Auditoria', N'U') IS NULL
    THROW 50002, N'Faltan tablas base. No ejecutes la reparación sobre una instalación incompleta.', 1;
GO

:r Database/04_Procedimientos_CRUD.sql
GO
:r Database/05_Procedimientos_Operaciones.sql
GO
:r Database/06_Vistas_Informes.sql
GO
:r Database/08_Seguridad.sql
GO
:r Database/10_Contrato_Publico.sql
GO
:r Database/12_Propuesta_Promociones_Usuario.sql
GO
:r Database/13_Propuesta_Administracion.sql
:r Database/17_Insumos.sql
:r Database/18_Academico_Local.sql
GO

-- Verificación final: la reparación debe dejar disponibles los contratos principales.
IF COL_LENGTH(N'dbo.DetallePedido', N'Descuento') IS NULL
   OR COL_LENGTH(N'dbo.Pago', N'FechaConfirmacion') IS NULL
   OR TYPE_ID(N'dbo.TipoDetallePedido') IS NULL
   OR TYPE_ID(N'dbo.TipoImportacionProducto') IS NULL
   OR OBJECT_ID(N'dbo.PedidoSeguimiento', N'U') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Menu', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_PedidoPublico', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Seguimiento', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Administracion', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Usuario_Verificador', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_BurgerBite_Usuario_Activo', N'P') IS NULL
   OR OBJECT_ID(N'dbo.sp_Producto_ImportarCSV', N'P') IS NULL
   OR NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE parent_object_id = OBJECT_ID(N'dbo.DetallePedido') AND name = N'CK_DetallePedido_Descuento')
    THROW 50003, N'La verificación de objetos SQL no se completó.', 1;

SELECT
    DB_NAME() AS BaseDatos,
    (SELECT COUNT(*) FROM dbo.Producto) AS Productos,
    (SELECT COUNT(*) FROM dbo.Cliente) AS Clientes,
    (SELECT COUNT(*) FROM dbo.Pedido) AS Pedidos,
    N'Objetos SQL reparados; no se cargaron ni eliminaron datos.' AS Resultado;
GO
