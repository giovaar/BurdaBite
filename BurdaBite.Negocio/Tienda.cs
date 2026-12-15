using System.Security.Cryptography;
using BurdaBite.Datos;
using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public enum OrigenDatos { LocalDB, Azure, Json }

public sealed class Tienda
{
    public const string ConexionLocal = @"Server=(localdb)\MSSQLLocalDB;Database=BurgerBite_Demo;Integrated Security=True;";
    public static IReadOnlyList<string> Modalidades { get; } = Array.AsReadOnly(new[] { "Local", "Para llevar", "Delivery" });
    public static IReadOnlyList<string> Estados { get; } = Array.AsReadOnly(new[] { "Pendiente", "Confirmado", "En preparación", "Listo", "Entregado" });
    public static IReadOnlyList<string> Metodos { get; } = Array.AsReadOnly(new[] { "Efectivo", "Tarjeta", "Yappy", "Transferencia" });
    private readonly AlmacenDemo almacen;
    private readonly AlmacenConfiguracion ajustes;
    private readonly AzurePedidos? azure;
    private readonly bool configuracionInvalida;
    private const string AzureSinConfigurar = "Azure SQL sin configurar";
    private readonly string? conexionAdministrativa;
    private readonly string? conexionPublica;
    public bool Demostracion { get; }
    public bool SqlLocal => AzurePedidos.EsLocal(conexionPublica);
    public string Origen => Demostracion ? "Demostración JSON" : SqlLocal ? "SQL Server LocalDB" : "Azure SQL";
    public string Destino => Demostracion ? $"{Origen} · Archivo local" : $"{Origen} · {AzurePedidos.Destino(conexionPublica)}";

    public Tienda(string ruta, string? conexion = null, string? conexionAdministrativa = null)
    {
        this.conexionAdministrativa = conexionAdministrativa;
        conexionPublica = conexion;
        almacen = new AlmacenDemo(Path.GetFullPath(ruta));
        ajustes = new AlmacenConfiguracion(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(ruta))!, "configuracion.local.json"));
        Demostracion = string.IsNullOrWhiteSpace(conexion);
        if (!Demostracion)
        {
            try { azure = new AzurePedidos(conexion!); }
            catch (ArgumentException) { configuracionInvalida = true; }
        }
    }

    private static string RutaDemo => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BurdaBite", "demo.json");

    public static Tienda Abrir(OrigenDatos origen = OrigenDatos.LocalDB)
    {
        string? publica = Environment.GetEnvironmentVariable("BURGERBITE_CONNECTION_STRING");
        string? administrativa = Environment.GetEnvironmentVariable("BURGERBITE_ADMIN_CONNECTION_STRING");
        if (origen == OrigenDatos.LocalDB)
        {
            string local = AzurePedidos.EsLocal(publica) ? publica! : ConexionLocal;
            return new Tienda(RutaDemo, local, local);
        }
        if (origen == OrigenDatos.Azure)
        {
            publica = CredencialesAzure.Leer(false);
            administrativa = CredencialesAzure.Leer(true);
            if (AzurePedidos.EsLocal(administrativa)) administrativa = null;
            // Una configuración ausente o de LocalDB se informa como inválida.
            if (string.IsNullOrWhiteSpace(publica) || AzurePedidos.EsLocal(publica))
                return new Tienda(RutaDemo, AzureSinConfigurar, administrativa);
            return new Tienda(RutaDemo, publica, administrativa);
        }
        var tienda = AbrirDemostracion();
        if (tienda.Demostracion) tienda.AplicarCatalogoAutorizado();
        return tienda;
    }

    public void AplicarCatalogoAutorizado()
    {
        Reglas.Exigir(Demostracion, "La carga autorizada del catálogo pertenece a la demostración local.");
        if (CatalogoBurda.Aplicar(almacen))
        {
            var actual = ajustes.Leer();
            ajustes.Guardar(actual with { Contacto = CatalogoBurda.Perfil.Contacto });
        }
        else
        {
            var actual = ajustes.Leer();
            string contacto = actual.Contacto.Replace("Todos los días de 6:30 a 11:30",
                CatalogoBurda.Perfil.Horario, StringComparison.Ordinal);
            if (contacto != actual.Contacto) ajustes.Guardar(actual with { Contacto = contacto });
        }
    }

    public static Tienda AbrirDemostracion() => new(RutaDemo);

    public static Task<string> DiagnosticarAzure(bool administracion) => DiagnosticoAzure.Comprobar(
        CredencialesAzure.Leer(administracion),
        administracion);

    public async Task<string> ProbarConexion()
    {
        if (Demostracion)
            return "Demostración JSON activa. Los cambios se guardan en el archivo local.";
        string publico = await DiagnosticoAzure.Comprobar(conexionPublica, false);
        string admin = await DiagnosticoAzure.Comprobar(conexionAdministrativa, true);
        return "Conexión pública: " + publico + Environment.NewLine + Environment.NewLine + "Conexión administrativa: " + admin;
    }

    private AzurePedidos Azure() => configuracionInvalida
        ? throw new ReglaException(conexionPublica == AzureSinConfigurar
            ? "Configura la conexión de Azure SQL y vuelve a abrir BurdaBite."
            : "Revisa la configuración SQL.")
        : azure!;

    public async Task<List<Articulo>> Catalogo(bool incluirAgotados = false)
    {
        var articulos = Demostracion
            ? await Task.Run(() => Catalogo(almacen.Leer(), DateTime.UtcNow))
            : await Azure().Catalogo();
        return articulos
            .Where(a => incluirAgotados || a.Producto.Stock > 0)
            .OrderBy(a => a.Producto.Stock > 0 ? 0 : 1)
            .ThenBy(a => OrdenCategoria(a.Categoria))
            .ThenBy(a => a.Categoria)
            .ThenBy(a => a.Producto.Nombre)
            .ToList();
    }

    public ConfiguracionRestaurante Configuracion() => ajustes.Leer();

    public Task<string> ContactoPublico() => Demostracion || SqlLocal
        ? Task.FromResult(Configuracion().Contacto)
        : Azure().Contacto();

    public Cliente[] ClientesPedido() => Demostracion
        ? almacen.Leer().Clientes.Where(c => c.Activo).OrderBy(c => c.Nombre).ToArray() : [];

    private static int OrdenCategoria(string categoria) => categoria.Trim().ToUpperInvariant() switch
    {
        "HAMBURGUESAS" or "BURGERS" or "BURDABURGERS" => 0,
        "PEPITOS" or "WRAPS" or "WRAPBURGERS" => 1,
        "COMBOS" => 2,
        "PERROS CALIENTES" or "HOT DOGS" or "BURDOGS" => 3,
        "SALCHIPAPAS" or "SALCHIBURDAS" => 4,
        "BEBIDAS" => 8,
        "ADICIONALES" or "SALSAS" => 9,
        _ => 5
    };

    private static List<Articulo> Catalogo(EstadoDemo datos, DateTime ahora)
    {
        return (from p in datos.Productos
                join c in datos.Categorias on p.IdCategoria equals c.Id
                where p.Activo && c.Activo
                let porcentaje = datos.Promociones.Where(x => x.IdProducto == p.Id && x.Activo && x.Inicio <= ahora && ahora < x.Fin)
                    .Select(x => x.Porcentaje).DefaultIfEmpty().Max()
                select new Articulo(p, c.Nombre, decimal.Round(p.Precio * porcentaje / 100, 2, MidpointRounding.AwayFromZero)))
            .OrderBy(a => a.Categoria).ThenBy(a => a.Producto.Nombre).ToList();
    }

    public void ValidarPedido(string modalidad, string observaciones, DatosClientePedido cliente, string? metodoPago)
        => ValidarDatosPedido(modalidad, observaciones, cliente, metodoPago, exigirPago: true);

    private (DatosClientePedido Cliente, string ObservacionesSql) ValidarDatosPedido(string modalidad, string observaciones,
        DatosClientePedido? cliente, string? metodoPago, bool exigirPago)
    {
        if (!Modalidades.Contains(modalidad))
            throw new CampoPedidoException(CampoPedido.Modalidad, "Selecciona una modalidad.");
        if ((exigirPago || metodoPago is not null) && !Metodos.Contains(metodoPago))
            throw new CampoPedidoException(CampoPedido.Pago, "Selecciona un método de pago.");
        var datosCliente = DatosEntrega.Validar(cliente, modalidad);
        if (observaciones.Length > 500)
            throw new CampoPedidoException(CampoPedido.Observaciones, "Las observaciones admiten hasta 500 caracteres.");
        return (datosCliente, Demostracion ? observaciones : DatosEntrega.ParaObservaciones(observaciones, datosCliente));
    }

    public Task<Pedido> Pedir(Guid solicitud, string modalidad, string observaciones, IEnumerable<CantidadProducto> items,
        DatosClientePedido? cliente = null, string? metodoPago = null)
    {
        Reglas.Exigir(solicitud != Guid.Empty, "Solicitud inválida.");
        var (datosCliente, observacionesSql) = ValidarDatosPedido(modalidad, observaciones, cliente, metodoPago, exigirPago: false);
        var cantidades = items.ToArray();
        Reglas.Exigir(cantidades.Length > 0 && cantidades.All(x => x.IdProducto > 0 && x.Cantidad > 0)
            && cantidades.Select(x => x.IdProducto).Distinct().Count() == cantidades.Length, "Revisa las cantidades del carrito.");
        return Demostracion ? Task.Run(() => almacen.Cambiar(d =>
        {
            var anterior = d.Pedidos.Find(p => p.Solicitud == solicitud);
            if (anterior is not null) return anterior;
            var ahora = DateTime.UtcNow;
            var catalogo = Catalogo(d, ahora).ToDictionary(a => a.Producto.Id);
            var lineas = new List<LineaPedido>();
            foreach (var item in cantidades)
            {
                if (!catalogo.TryGetValue(item.IdProducto, out var articulo) || articulo.Producto.Stock < item.Cantidad)
                    throw new ReglaException("Uno de los productos ya no tiene existencias suficientes.");
                lineas.Add(new LineaPedido(item.IdProducto, articulo.Producto.Nombre, articulo.Categoria,
                    item.Cantidad, articulo.Producto.Precio, articulo.DescuentoUnitario * item.Cantidad));
                Reglas.Mover(d, item.IdProducto, -item.Cantidad, "Salida", "Registro de pedido");
            }
            Cliente? comprador = null;
            if (datosCliente.Nombre.Length > 0)
            {
                comprador = d.Clientes.Find(c => c.Activo && c.Nombre.Equals(datosCliente.Nombre, StringComparison.OrdinalIgnoreCase)
                    && (datosCliente.Telefono.Length == 0 || c.Telefono.Length == 0 || c.Telefono == datosCliente.Telefono));
                if (comprador is null)
                {
                    comprador = new Cliente(Reglas.Id(d.Clientes, c => c.Id), datosCliente.Nombre, datosCliente.Telefono, "");
                    d.Clientes.Add(comprador);
                }
                else if (comprador.Telefono.Length == 0 && datosCliente.Telefono.Length > 0)
                {
                    int indiceCliente = d.Clientes.FindIndex(c => c.Id == comprador.Id);
                    comprador = comprador with { Telefono = datosCliente.Telefono };
                    d.Clientes[indiceCliente] = comprador;
                }
            }
            var pedido = new Pedido(Reglas.Id(d.Pedidos, x => x.Id), ahora, modalidad, "Pendiente", observaciones,
                lineas.Sum(x => x.Subtotal), lineas.Sum(x => x.Descuento), lineas.ToArray(), [new("Pendiente", ahora, "")],
                [], Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), solicitud,
                IdCliente: comprador?.Id, Cliente: comprador?.Nombre ?? "", Telefono: datosCliente.Telefono,
                Direccion: datosCliente.Direccion, MetodoPagoElegido: metodoPago ?? "");
            d.Pedidos.Add(pedido);
            return pedido;
        })) : PedirAzure();

        async Task<Pedido> PedirAzure() => DatosEntrega.Recuperar(await Azure().Crear(solicitud, modalidad,
            observacionesSql, cantidades, metodoPago));
    }

    public async Task<Pedido> Comprobante(string token)
    {
        token = ValidarToken(token);
        var p = Demostracion ? almacen.Leer().Pedidos.Find(x => x.Token == token) : await Azure().Comprobante(token);
        return DatosEntrega.Recuperar(p ?? throw new ReglaException("No encontramos un pedido con ese código."));
    }

    private static string ValidarToken(string token)
    {
        token = token.Trim().ToUpperInvariant();
        Reglas.Exigir(token.Length == 64 && token.All(Uri.IsHexDigit), "Introduce el código privado de seguimiento.");
        return token;
    }

    public Task<Seguimiento?> Seguir(string token)
    {
        token = ValidarToken(token);
        return Demostracion ? Task.Run(() =>
        {
            var pedido = almacen.Leer().Pedidos.Find(x => x.Token == token);
            return pedido is null ? null : new Seguimiento(pedido.Id, pedido.Estado);
        }) : Azure().Buscar(token);
    }

    public Administracion AbrirAdministracion()
    {
        if (Demostracion) return new Administracion(almacen, ajustes);
        if (string.IsNullOrWhiteSpace(conexionAdministrativa))
            throw new ReglaException("La administración SQL requiere una conexión interna configurada.");
        if (SqlLocal != AzurePedidos.EsLocal(conexionAdministrativa))
            throw new ReglaException("Las conexiones pública y administrativa deben usar el mismo entorno.");
        try { return new Administracion(new AzureAdministracion(conexionAdministrativa), ajustes); }
        catch (ArgumentException) { throw new ReglaException("Revisa la configuración administrativa SQL."); }
    }
}
