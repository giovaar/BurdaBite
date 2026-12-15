-- Solo lectura de metadatos y permisos. Ejecutar por separado con cada identidad en BurgerBite_Dev.
-- No ejecuta procedimientos ni consulta datos comerciales.
IF DB_NAME() <> N'BurgerBite_Dev'
    THROW 50001, N'Conéctate a BurgerBite_Dev antes de verificar los accesos.', 1;
GO

SELECT DB_NAME() AS Base, ORIGINAL_LOGIN() AS LoginActual, USER_NAME() AS UsuarioActual;

;WITH Contratos AS
(
    SELECT *
    FROM (VALUES
        (N'Público', N'sp_BurgerBite_Menu'),
        (N'Público', N'sp_BurgerBite_PedidoPublico'),
        (N'Público', N'sp_BurgerBite_Seguimiento'),
        (N'Público', N'sp_BurgerBite_Comprobante'),
        (N'Público opcional', N'sp_BurdaBite_Contacto'),
        (N'Admin', N'sp_BurdaBite_Configuracion'),
        (N'Admin', N'sp_BurdaBite_Insumos'),
        (N'Admin', N'sp_BurgerBite_Usuario_Verificador'),
        (N'Admin', N'sp_BurgerBite_Usuario_Activo'),
        (N'Admin', N'sp_BurgerBite_Administracion'),
        (N'Admin', N'sp_Categoria_Registrar'),
        (N'Admin', N'sp_Categoria_Modificar'),
        (N'Admin', N'sp_Producto_Registrar'),
        (N'Admin', N'sp_Producto_Modificar'),
        (N'Admin', N'sp_Cliente_Registrar'),
        (N'Admin', N'sp_Cliente_Modificar'),
        (N'Admin', N'sp_BurgerBite_Promocion_Guardar'),
        (N'Admin', N'sp_MetaVenta_Registrar'),
        (N'Admin', N'sp_MetaVenta_Modificar'),
        (N'Admin', N'sp_Inventario_Movimiento'),
        (N'Admin', N'sp_Pedido_CambiarEstado'),
        (N'Admin', N'sp_Pago_Registrar'),
        (N'Admin', N'sp_Pago_Estado'),
        (N'Admin', N'sp_Producto_ImportarCSV'),
        (N'Aprovisionamiento', N'sp_BurgerBite_Usuario_Inicial')
    ) AS v(Ambito, Nombre)
)
SELECT
    Ambito,
    Nombre,
    OBJECT_ID(N'dbo.' + Nombre, N'P') AS IdObjetoVisible,
    HAS_PERMS_BY_NAME(N'dbo.' + Nombre, N'OBJECT', N'EXECUTE') AS PuedeEjecutar
FROM Contratos
ORDER BY Ambito, Nombre;

SELECT
    N'dbo.TipoDetallePedido' AS Tipo,
    HAS_PERMS_BY_NAME(N'dbo.TipoDetallePedido', N'TYPE', N'EXECUTE') AS PuedeEjecutar,
    HAS_PERMS_BY_NAME(N'dbo.TipoDetallePedido', N'TYPE', N'REFERENCES') AS PuedeReferenciar
UNION ALL
SELECT
    N'dbo.TipoImportacionProducto',
    HAS_PERMS_BY_NAME(N'dbo.TipoImportacionProducto', N'TYPE', N'EXECUTE'),
    HAS_PERMS_BY_NAME(N'dbo.TipoImportacionProducto', N'TYPE', N'REFERENCES');

-- Confirmación del contrato ampliado: los reintentos deben devolver el contenido original.
SELECT p.name AS Parametro, t.name AS Tipo, p.max_length AS Longitud, p.is_output AS EsSalida
FROM sys.parameters AS p
JOIN sys.types AS t ON t.user_type_id = p.user_type_id
WHERE p.object_id = OBJECT_ID(N'dbo.sp_Pedido_Registrar', N'P')
  AND p.name IN (N'@PedidoCreado', N'@EmitirResultado')
ORDER BY p.parameter_id;
GO
