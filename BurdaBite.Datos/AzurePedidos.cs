using System.Data;
using BurdaBite.Entidades;
using Microsoft.Data.SqlClient;

namespace BurdaBite.Datos;

public sealed class AzurePedidos
{
    private readonly string cadena;

    public AzurePedidos(string configuracion) => cadena = Configurar(configuracion);

    internal static string Configurar(string configuracion)
    {
        var opciones = new SqlConnectionStringBuilder(configuracion)
        {
            Encrypt = SqlConnectionEncryptOption.Mandatory, TrustServerCertificate = false,
            ConnectTimeout = 8, PersistSecurityInfo = false
        };
        if (!string.Equals(opciones.InitialCatalog, "BurgerBite_Dev", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(opciones.DataSource, "tcp:sql-hpa3-grupo1.database.windows.net,1433", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Servidor o base de datos fuera de la configuración autorizada.");
        return opciones.ConnectionString;
    }

    private async Task<T> Ejecutar<T>(string nombre, Action<SqlParameterCollection> preparar,
        Func<SqlDataReader, Task<T>> leer)
    {
        try
        {
            await using var conexion = new SqlConnection(cadena);
            await conexion.OpenAsync();
            await using var comando = new SqlCommand(nombre, conexion) { CommandType = CommandType.StoredProcedure, CommandTimeout = 15 };
            preparar(comando.Parameters);
            await using var lector = await comando.ExecuteReaderAsync();
            return await leer(lector);
        }
        catch (SqlException e)
        {
            throw Traducir(e);
        }
    }

    internal static ReglaException Traducir(SqlException e) => new(e.Number switch
    {
        2601 or 2627 => "El código, nombre o referencia ya existe.",
        547 => "Los datos incumplen una restricción de la base.",
        1205 => "Otra operación modificó estos datos. Actualiza y vuelve a intentarlo.",
        50401 => "El registro ya no existe. Actualiza los datos y vuelve a intentarlo.",
        50402 => "El archivo no contiene productos.",
        50403 => "Una categoría del archivo no está activa.",
        50501 => "La solicitud está en proceso. Espera y vuelve a intentarlo.",
        50503 => "La solicitud del pedido no es válida.",
        50510 => "Revisa las cantidades del carrito.",
        50511 => "La operación fue rechazada. Revisa disponibilidad y datos.",
        50512 => "El registro cambió o ya está cerrado.",
        50513 => "Revisa los datos y el motivo de la operación.",
        50514 => "El pedido tiene pagos confirmados.",
        50515 => "La transición de estado no está autorizada.",
        50516 => "Revisa el saldo disponible.",
        50517 => "La referencia de pago ya está registrada.",
        50518 => "Solo se pueden cambiar pagos pendientes de pedidos vigentes.",
        50519 => "Revisa el tipo, la cantidad y el motivo del movimiento.",
        50520 => "El movimiento no produce una existencia válida.",
        50521 => "No se pudo verificar la reserva original de inventario.",
        50522 => "Ya existe un administrador inicial. Usa el acceso administrativo.",
        50601 => "El período de consulta no es válido.",
        _ => "Azure no está disponible o rechazó la operación. Comprueba el acceso y vuelve a conectarte."
    });

    public Task<List<Articulo>> Catalogo() => Ejecutar("dbo.sp_BurgerBite_Menu", _ => { }, async lector =>
    {
        var catalogo = new List<Articulo>();
        while (await lector.ReadAsync())
        {
            var producto = new Producto(lector.GetInt32(0), lector.GetInt32(1), lector.GetString(2),
                lector.GetString(3), lector.GetString(4), lector.GetDecimal(5), lector.GetInt32(6), 0,
                Imagen: lector.FieldCount > 9 ? lector.GetString(9) : "");
            catalogo.Add(new Articulo(producto, lector.GetString(7), lector.GetDecimal(8)));
        }
        return catalogo;
    });

    public Task<Pedido> Crear(Guid solicitud, string modalidad, string observaciones, CantidadProducto[] items)
        => Ejecutar("dbo.sp_BurgerBite_PedidoPublico", p =>
        {
            using var tabla = new DataTable();
            tabla.Columns.Add("IdProducto", typeof(int));
            tabla.Columns.Add("Cantidad", typeof(int));
            tabla.Columns.Add("Observaciones", typeof(string));
            foreach (var item in items) tabla.Rows.Add(item.IdProducto, item.Cantidad, DBNull.Value);
            p.Add("@Detalles", SqlDbType.Structured).TypeName = "dbo.TipoDetallePedido";
            p["@Detalles"].Value = tabla.Copy();
            p.Add("@Solicitud", SqlDbType.UniqueIdentifier).Value = solicitud;
            p.Add("@Modalidad", SqlDbType.NVarChar, 20).Value = modalidad;
            p.Add("@Observaciones", SqlDbType.NVarChar, 500).Value = observaciones;
        }, async r =>
        {
            if (!await r.ReadAsync()) throw new ReglaException("No se recibió la confirmación del pedido.");
            // En un reintento, la confirmación conserva los datos del pedido originalmente almacenado.
            var modalidadConfirmada = r.FieldCount >= 8 ? r.GetString(6) : modalidad;
            var observacionesConfirmadas = r.FieldCount >= 8 ? r.GetString(7) : observaciones;
            return new Pedido(r.GetInt32(0), r.GetDateTime(1), modalidadConfirmada, r.GetString(2), observacionesConfirmadas,
                r.GetDecimal(3), r.GetDecimal(4), [], [], [], Convert.ToHexString(r.GetFieldValue<byte[]>(5)), solicitud);
        });

    public Task<Seguimiento?> Buscar(string token) => Ejecutar<Seguimiento?>("dbo.sp_BurgerBite_Seguimiento",
        p => p.Add("@Token", SqlDbType.Binary, 32).Value = Convert.FromHexString(token),
        async r => await r.ReadAsync() ? new Seguimiento(r.GetInt32(0), r.GetString(1)) : null);
}
