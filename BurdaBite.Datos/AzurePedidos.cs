using System.Data;
using BurdaBite.Entidades;
using Microsoft.Data.SqlClient;

namespace BurdaBite.Datos;

public sealed class AzurePedidos
{
    private readonly string cadena;
    public static string Destino(string? configuracion)
    {
        if (string.IsNullOrWhiteSpace(configuracion)) return "Destino sin configurar";
        try
        {
            var opciones = new SqlConnectionStringBuilder(Configurar(configuracion));
            return $"{opciones.DataSource} · {opciones.InitialCatalog}";
        }
        catch (ArgumentException) { return "Destino SQL inválido"; }
    }

    public AzurePedidos(string configuracion) => cadena = Configurar(configuracion);

    internal static string Configurar(string configuracion)
    {
        var opciones = new SqlConnectionStringBuilder(configuracion)
        {
            Encrypt = SqlConnectionEncryptOption.Mandatory, TrustServerCertificate = false,
            ConnectTimeout = 8, PersistSecurityInfo = false
        };
        if (EsLocal(configuracion))
        {
            opciones.Encrypt = SqlConnectionEncryptOption.Optional;
            opciones.TrustServerCertificate = false;
            return opciones.ConnectionString;
        }
        if (!string.Equals(opciones.InitialCatalog, "BurgerBite_Dev", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(opciones.DataSource, "tcp:sql-hpa3-grupo1.database.windows.net,1433", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Servidor o base de datos fuera de la configuración autorizada.");
        return opciones.ConnectionString;
    }

    public static bool EsLocal(string? configuracion)
    {
        if (string.IsNullOrWhiteSpace(configuracion)) return false;
        try
        {
            var c = new SqlConnectionStringBuilder(configuracion);
            return System.Text.RegularExpressions.Regex.IsMatch(c.DataSource, @"^\(localdb\)\\[\w-]+$", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                && c.InitialCatalog.Equals("BurgerBite_Demo", StringComparison.OrdinalIgnoreCase)
                && c.IntegratedSecurity && string.IsNullOrEmpty(c.AttachDBFilename)
                && string.IsNullOrEmpty(c.UserID) && string.IsNullOrEmpty(c.Password);
        }
        catch (ArgumentException) { return false; }
    }

    private async Task<T> Ejecutar<T>(string nombre, Action<SqlParameterCollection> preparar,
        Func<SqlDataReader, Task<T>> leer, bool esEnvio = false)
    {
        bool enviado = false;
        try
        {
            await using var conexion = new SqlConnection(cadena);
            await conexion.OpenAsync();
            await using var comando = new SqlCommand(nombre, conexion) { CommandType = CommandType.StoredProcedure, CommandTimeout = 15 };
            preparar(comando.Parameters);
            enviado = esEnvio;
            await using var lector = await comando.ExecuteReaderAsync();
            return await leer(lector);
        }
        catch (SqlException e)
        {
            var error = Traducir(e, nombre);
            // Estos rechazos impiden la ejecución o garantizan que se revirtió el pedido.
            if (!enviado || e.Number is 229 or 2812 or 201 or 8144 or 547 or 1205 or 2628 or 50503 or 50510 or 50511 or 50513)
                throw error;
            throw new ConfirmacionInciertaException(error);
        }
        catch (Exception e) when (enviado && e is not ConfirmacionInciertaException)
        {
            throw new ConfirmacionInciertaException(e);
        }
    }

    internal static ReglaException Traducir(SqlException e, string operacion = "")
    {
        DiagnosticoSql.Registrar(operacion, e);
        return new(e.Number switch
    {
        2601 or 2627 => "El código, nombre o referencia ya existe.",
        18456 or 4060 or 916 => "Azure SQL rechazó la autenticación o el acceso a la base. Revisa tu cuenta SQL.",
        229 or 15151 => "La cuenta SQL carece del permiso necesario para esta operación.",
        2812 => "Falta un procedimiento requerido por esta versión de BurdaBite.",
        40615 or 47073 => "Azure SQL bloqueó el acceso de red. Consulta al responsable de la base.",
        -2 or 53 or 64 or 233 or 10054 or 10060 or 11001 => "No hubo respuesta de Azure SQL. Comprueba la red y reintenta.",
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
        _ => "SQL Server no está disponible o rechazó la operación. Comprueba el acceso y vuelve a conectarte."
    }, e);
    }

    public Task<string> Contacto() => Ejecutar("dbo.sp_BurdaBite_Contacto", _ => { },
        async r => await r.ReadAsync() ? r.GetString(0) : "");

    public Task<List<Articulo>> Catalogo() => Ejecutar("dbo.sp_BurgerBite_Menu", _ => { }, async lector =>
    {
        var catalogo = new List<Articulo>();
        while (await lector.ReadAsync())
        {
            var producto = new Producto(lector.GetInt32(0), lector.GetInt32(1), lector.GetString(2),
                lector.GetString(3), lector.GetString(4), lector.GetDecimal(5), lector.GetInt32(6), 0,
                Imagen: lector.FieldCount > 9 && !lector.IsDBNull(9) ? lector.GetString(9) : "");
            catalogo.Add(new Articulo(producto, lector.GetString(7), lector.GetDecimal(8)));
        }
        return catalogo;
    });

    public Task<Pedido> Crear(Guid solicitud, string modalidad, string observaciones, CantidadProducto[] items, string? metodoPago = null)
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
            if (metodoPago is not null) p.Add("@MetodoPagoElegido", SqlDbType.NVarChar, 20).Value = metodoPago;
        }, async r =>
        {
            if (!await r.ReadAsync()) throw new ConfirmacionInciertaException();
            // En un reintento, la confirmación conserva los datos del pedido originalmente almacenado.
            var modalidadConfirmada = r.FieldCount >= 8 ? r.GetString(6) : modalidad;
            var observacionesConfirmadas = r.FieldCount >= 8 ? r.GetString(7) : observaciones;
            return new Pedido(r.GetInt32(0), r.GetDateTime(1), modalidadConfirmada, r.GetString(2), observacionesConfirmadas,
                r.GetDecimal(3), r.GetDecimal(4), [], [], [], Convert.ToHexString(r.GetFieldValue<byte[]>(5)), solicitud,
                MetodoPagoElegido: r.FieldCount > 8 ? r.GetString(8) : "");
        }, esEnvio: true);

    public Task<Pedido?> Comprobante(string token) => Ejecutar<Pedido?>("dbo.sp_BurgerBite_Comprobante",
        p => p.Add("@Token", SqlDbType.Binary, 32).Value = Convert.FromHexString(token), async r =>
        {
            if (!await r.ReadAsync()) return null;
            var pedido = new Pedido(r.GetInt32(0), r.GetDateTime(1), r.GetString(2), r.GetString(3), r.GetString(4),
                r.GetDecimal(5), r.GetDecimal(6), [], [], [], token, Guid.Empty, Cliente: r.GetString(7),
                MetodoPagoElegido: r.FieldCount > 8 ? r.GetString(8) : "");
            var lineas = new List<LineaPedido>();
            bool descuentos = true;
            await r.NextResultAsync();
            while (await r.ReadAsync())
            {
                descuentos &= !r.IsDBNull(5);
                lineas.Add(new(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetInt32(3), r.GetDecimal(4),
                    r.IsDBNull(5) ? 0 : r.GetDecimal(5)));
            }
            var pagos = new List<Pago>();
            await r.NextResultAsync();
            while (await r.ReadAsync())
                pagos.Add(new(r.GetInt32(0), r.GetString(1), r.GetDecimal(2), "", r.GetString(3), r.GetDateTime(4),
                    r.IsDBNull(5) ? null : r.GetDateTime(5)));
            return pedido with { Lineas = lineas.ToArray(), Pagos = pagos.ToArray(), DescuentoPorLineaDisponible = descuentos || pedido.Descuento == 0 };
        });

    public Task<Seguimiento?> Buscar(string token) => Ejecutar<Seguimiento?>("dbo.sp_BurgerBite_Seguimiento",
        p => p.Add("@Token", SqlDbType.Binary, 32).Value = Convert.FromHexString(token),
        async r => await r.ReadAsync() ? new Seguimiento(r.GetInt32(0), r.GetString(1)) : null);
}
