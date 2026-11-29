using System.Data;
using BurdaBite.Entidades;
using Microsoft.Data.SqlClient;

namespace BurdaBite.Datos;

public sealed class AzureAdministracion(string configuracion)
{
    private readonly string cadena = AzurePedidos.Configurar(configuracion);

    private T Consultar<T>(string procedimiento, Func<SqlDataReader, T> leer, params (string Nombre, object Valor)[] argumentos)
    {
        try
        {
            using var conexion = new SqlConnection(cadena);
            conexion.Open();
            using var comando = new SqlCommand(procedimiento, conexion)
            {
                CommandType = CommandType.StoredProcedure, CommandTimeout = 15
            };
            foreach (var (nombre, valor) in argumentos)
            {
                if (valor is DataTable tabla)
                {
                    var parametro = comando.Parameters.Add(nombre, SqlDbType.Structured);
                    parametro.TypeName = "dbo.TipoImportacionProducto";
                    parametro.Value = tabla;
                }
                else if (valor is DateTime fecha)
                    comando.Parameters.Add(nombre, SqlDbType.DateTime2).Value = fecha;
                else
                    comando.Parameters.AddWithValue(nombre, valor);
            }
            using var lector = comando.ExecuteReader();
            return leer(lector);
        }
        catch (SqlException e)
        {
            throw AzurePedidos.Traducir(e);
        }
    }

    private void Ejecutar(string procedimiento, params (string Nombre, object Valor)[] argumentos)
        => Consultar(procedimiento, _ => true, argumentos);

    public (int Id, byte[] Hash, byte[] Sal)? Verificar(byte[] usuario)
        => Consultar<(int, byte[], byte[])?>( "dbo.sp_BurgerBite_Usuario_Verificador",
            r => r.Read() ? (r.GetInt32(0), r.GetFieldValue<byte[]>(1), r.GetFieldValue<byte[]>(2)) : null,
            ("@UsuarioHash", usuario));

    public void CrearAdministradorInicial(byte[] usuario, byte[] clave, byte[] sal)
        => Ejecutar("dbo.sp_BurgerBite_Usuario_Inicial", ("@NombreCompleto", "Administración"),
            ("@UsuarioHash", usuario), ("@ContrasenaHash", clave), ("@Sal", sal));

    public bool Activo(int id) => Consultar("dbo.sp_BurgerBite_Usuario_Activo", r => r.Read(), ("@IdUsuario", id));

    public EstadoDemo Leer() => Consultar("dbo.sp_BurgerBite_Administracion", r =>
    {
        var datos = new EstadoDemo();
        LeerFilas(r, datos.Categorias, x => new Categoria(x.GetInt32(0), x.GetString(1), x.GetString(2), x.GetBoolean(3)));
        LeerFilas(r, datos.Productos, x => new Producto(x.GetInt32(0), x.GetInt32(1), x.GetString(2), x.GetString(3),
            x.GetString(4), x.GetDecimal(5), x.GetInt32(6), x.GetInt32(7), x.GetBoolean(8), x.GetString(9)));
        LeerFilas(r, datos.Clientes, x => new Cliente(x.GetInt32(0), x.GetString(1), x.GetString(2), x.GetString(3), x.GetBoolean(4)));
        LeerFilas(r, datos.Promociones, x => new Promocion(x.GetInt32(0), x.GetInt32(1), x.GetString(2), x.GetDecimal(3),
            x.GetDateTime(4), x.GetDateTime(5), x.GetBoolean(6)));
        LeerFilas(r, datos.Metas, x => new Meta(x.GetInt32(0), x.GetString(1), x.GetString(2), x.GetDecimal(3),
            x.GetDateTime(4), x.GetDateTime(5), x.GetBoolean(6)));
        LeerFilas(r, datos.Movimientos, x => new Movimiento(x.GetInt32(0), x.GetString(1), x.GetInt32(2), x.GetInt32(3),
            x.GetInt32(4), x.GetString(5), x.GetDateTime(6)));
        LeerFilas(r, datos.Pedidos, x => new Pedido(x.GetInt32(0), x.GetDateTime(1), x.GetString(2), x.GetString(3),
            x.GetString(4), x.GetDecimal(5), x.GetDecimal(6), [], [], [], "", Guid.Empty));
        var lineas = LeerGrupo(r, x => (Linea: new LineaPedido(x.GetInt32(1), x.GetString(2), x.GetString(3),
            x.GetInt32(4), x.GetDecimal(5), x.IsDBNull(6) ? 0 : x.GetDecimal(6)), SinDescuento: x.IsDBNull(6)));
        var historial = LeerGrupo(r, x => new Historial(x.GetString(1), x.GetDateTime(2), x.GetString(3)));
        var pagos = LeerGrupo(r, x => new Pago(x.GetInt32(1), x.GetString(2), x.GetDecimal(3), x.GetString(4),
            x.GetString(5), x.GetDateTime(6), x.IsDBNull(7) ? null : x.GetDateTime(7)));
        LeerFilas(r, datos.Auditoria, x => new EventoAuditoria(x.GetDateTime(0), x.GetString(1)));

        for (int i = 0; i < datos.Pedidos.Count; i++)
        {
            var p = datos.Pedidos[i];
            datos.Pedidos[i] = p with
            {
                Lineas = lineas[p.Id].Select(x => x.Linea).ToArray(),
                DescuentoPorLineaDisponible = p.Descuento == 0 || !lineas[p.Id].Any(x => x.SinDescuento) && lineas.Contains(p.Id),
                Historial = historial[p.Id].ToArray(),
                Pagos = pagos[p.Id].ToArray()
            };
        }
        return datos;
    });

    private static void LeerFilas<T>(SqlDataReader r, List<T> destino, Func<SqlDataReader, T> mapear)
    {
        while (r.Read()) destino.Add(mapear(r));
        r.NextResult();
    }

    private static ILookup<int, T> LeerGrupo<T>(SqlDataReader r, Func<SqlDataReader, T> mapear)
    {
        var filas = new List<(int Pedido, T Registro)>();
        LeerFilas(r, filas, x => (x.GetInt32(0), mapear(x)));
        return filas.ToLookup(x => x.Pedido, x => x.Registro);
    }

    private void Guardar(string entidad, string idParametro, int id, params (string Nombre, object Valor)[] valores)
    {
        if (id == 0) Ejecutar($"dbo.sp_{entidad}_Registrar", valores);
        else Ejecutar($"dbo.sp_{entidad}_Modificar", [.. valores, (idParametro, id)]);
    }

    public void Guardar(Categoria x) => Guardar("Categoria", "@IdCategoria", x.Id,
        ("@Nombre", x.Nombre), ("@Descripcion", x.Descripcion), ("@Activo", x.Activo));
    public void Guardar(Producto x) => Guardar("Producto", "@IdProducto", x.Id,
        ("@IdCategoria", x.IdCategoria), ("@Codigo", x.Codigo), ("@Nombre", x.Nombre), ("@Descripcion", x.Descripcion),
        ("@Precio", x.Precio), ("@StockMinimo", x.StockMinimo), ("@Activo", x.Activo), ("@Imagen", x.Imagen));
    public void Guardar(Cliente x) => Guardar("Cliente", "@IdCliente", x.Id,
        ("@Nombre", x.Nombre), ("@Telefono", x.Telefono), ("@Correo", x.Correo), ("@Activo", x.Activo));
    public void Guardar(Promocion x) => Ejecutar("dbo.sp_BurgerBite_Promocion_Guardar",
        ("@IdPromocion", x.Id == 0 ? DBNull.Value : x.Id), ("@IdProducto", x.IdProducto), ("@Nombre", x.Nombre),
        ("@PorcentajeDescuento", x.Porcentaje), ("@FechaInicio", x.Inicio), ("@FechaFin", x.Fin), ("@Activo", x.Activo));
    public void Guardar(Meta x, int usuario) => Guardar("MetaVenta", "@IdMeta", x.Id,
        ("@IdUsuario", usuario), ("@Nombre", x.Nombre), ("@TipoMeta", x.Tipo), ("@MontoObjetivo", x.Objetivo),
        ("@FechaInicio", x.Inicio), ("@FechaFin", x.Fin), ("@Activo", x.Activo));

    public void Inventario(int producto, string tipo, int cantidad, string motivo, int usuario)
        => Ejecutar("dbo.sp_Inventario_Movimiento", ("@IdProducto", producto), ("@TipoMovimiento", tipo),
            ("@Cantidad", cantidad), ("@Motivo", motivo), ("@IdUsuario", usuario));
    public void EstadoPedido(int pedido, string anterior, string nuevo, string motivo, int usuario)
        => Ejecutar("dbo.sp_Pedido_CambiarEstado", ("@IdPedido", pedido), ("@EstadoEsperado", anterior),
            ("@EstadoNuevo", nuevo), ("@Motivo", motivo), ("@IdUsuario", usuario));
    public void RegistrarPago(int pedido, string metodo, decimal monto, string referencia)
        => Ejecutar("dbo.sp_Pago_Registrar", ("@IdPedido", pedido), ("@MetodoPago", metodo), ("@Monto", monto), ("@Referencia", referencia));
    public void EstadoPago(int pago, string estado)
        => Ejecutar("dbo.sp_Pago_Estado", ("@IdPago", pago), ("@EstadoNuevo", estado));

    public void Importar(IReadOnlyList<Producto> productos)
    {
        using var tabla = new DataTable();
        tabla.Columns.Add("Codigo", typeof(string));
        tabla.Columns.Add("Nombre", typeof(string));
        tabla.Columns.Add("IdCategoria", typeof(int));
        tabla.Columns.Add("Precio", typeof(decimal));
        tabla.Columns.Add("Descripcion", typeof(string));
        tabla.Columns.Add("StockMinimo", typeof(int));
        foreach (var p in productos) tabla.Rows.Add(p.Codigo, p.Nombre, p.IdCategoria, p.Precio, p.Descripcion, p.StockMinimo);
        Ejecutar("dbo.sp_Producto_ImportarCSV", ("@Productos", tabla));
    }
}
