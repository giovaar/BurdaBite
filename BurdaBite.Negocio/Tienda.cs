using System.Security.Cryptography;
using BurdaBite.Datos;
using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public sealed class Tienda
{
    public static IReadOnlyList<string> Modalidades { get; } = Array.AsReadOnly(new[] { "Local", "Para llevar", "Delivery" });
    public static IReadOnlyList<string> Estados { get; } = Array.AsReadOnly(new[] { "Pendiente", "Confirmado", "En preparación", "Listo", "Entregado" });
    public static IReadOnlyList<string> Metodos { get; } = Array.AsReadOnly(new[] { "Efectivo", "Tarjeta", "Yappy", "Transferencia" });
    private readonly AlmacenDemo almacen;
    private readonly AzurePedidos? azure;
    private readonly bool configuracionInvalida;
    private readonly string? conexionAdministrativa;
    public bool Demostracion { get; }

    public Tienda(string ruta, string? conexion = null, string? conexionAdministrativa = null)
    {
        this.conexionAdministrativa = conexionAdministrativa;
        almacen = new AlmacenDemo(Path.GetFullPath(ruta));
        Demostracion = string.IsNullOrWhiteSpace(conexion);
        if (!Demostracion)
        {
            try { azure = new AzurePedidos(conexion!); }
            catch (ArgumentException) { configuracionInvalida = true; }
        }
    }

    public static Tienda Abrir() => new(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BurdaBite", "demo.json"),
        Environment.GetEnvironmentVariable("BURGERBITE_CONNECTION_STRING"),
        Environment.GetEnvironmentVariable("BURGERBITE_ADMIN_CONNECTION_STRING"));

    public static Task<string> DiagnosticarAzure(bool administracion) => DiagnosticoAzure.Comprobar(
        Environment.GetEnvironmentVariable(administracion ? "BURGERBITE_ADMIN_CONNECTION_STRING" : "BURGERBITE_CONNECTION_STRING"),
        administracion);

    private AzurePedidos Azure() => configuracionInvalida
        ? throw new ReglaException("Revisa la configuración de Azure.")
        : azure!;

    public Task<List<Articulo>> Catalogo() => Demostracion
        ? Task.Run(() => Catalogo(almacen.Leer(), DateTime.UtcNow))
        : Azure().Catalogo();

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

    public Task<Pedido> Pedir(Guid solicitud, string modalidad, string observaciones, IEnumerable<CantidadProducto> items)
    {
        Reglas.Exigir(solicitud != Guid.Empty, "Solicitud inválida.");
        Reglas.Exigir(Modalidades.Contains(modalidad), "Selecciona una modalidad.");
        Reglas.Texto(observaciones, 500, requerido: false);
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
            var pedido = new Pedido(Reglas.Id(d.Pedidos, x => x.Id), ahora, modalidad, "Pendiente", observaciones,
                lineas.Sum(x => x.Subtotal), lineas.Sum(x => x.Descuento), lineas.ToArray(), [new("Pendiente", ahora, "")],
                [], Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), solicitud);
            d.Pedidos.Add(pedido);
            return pedido;
        })) : Azure().Crear(solicitud, modalidad, observaciones, cantidades);
    }

    public Task<Seguimiento?> Seguir(string token)
    {
        token = token.Trim().ToUpperInvariant();
        Reglas.Exigir(token.Length == 64 && token.All(Uri.IsHexDigit), "Introduce el código privado de seguimiento.");
        return Demostracion ? Task.Run(() =>
        {
            var pedido = almacen.Leer().Pedidos.Find(x => x.Token == token);
            return pedido is null ? null : new Seguimiento(pedido.Id, pedido.Estado);
        }) : Azure().Buscar(token);
    }

    public Administracion AbrirAdministracion()
    {
        if (Demostracion) return new Administracion(almacen);
        if (string.IsNullOrWhiteSpace(conexionAdministrativa))
            throw new ReglaException("La administración de Azure requiere una conexión interna independiente.");
        try { return new Administracion(new AzureAdministracion(conexionAdministrativa)); }
        catch (ArgumentException) { throw new ReglaException("Revisa la configuración administrativa de Azure."); }
    }
}
