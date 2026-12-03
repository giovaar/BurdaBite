using System.Text.Json;
using BurdaBite.Entidades;

namespace BurdaBite.Datos;

public sealed class EstadoDemo
{
    public List<Categoria> Categorias { get; init; } = [];
    public List<Producto> Productos { get; init; } = [];
    public List<Cliente> Clientes { get; init; } = [];
    public List<Promocion> Promociones { get; init; } = [];
    public List<Meta> Metas { get; init; } = [];
    public List<Pedido> Pedidos { get; init; } = [];
    public List<Movimiento> Movimientos { get; init; } = [];
    public List<EventoAuditoria> Auditoria { get; init; } = [];
    public bool DatosAcademicos { get; set; }
    public bool DatosClientesPedidos { get; set; }
    public string VersionCatalogoBurda { get; set; } = "";
    public Credencial? Credencial { get; set; }
}

public sealed class AlmacenDemo(string ruta)
{
    public void RespaldarCatalogo()
    {
        if (File.Exists(ruta))
            File.Copy(ruta, ruta + ".antes-catalogo-burda-" + Guid.NewGuid().ToString("N") + ".bak");
    }

    public EstadoDemo Leer()
    {
        try
        {
            using var archivo = new FileStream(ruta, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
            return JsonSerializer.Deserialize<EstadoDemo>(archivo) ?? throw new IOException("Datos incompletos.");
        }
        catch (FileNotFoundException) { return Semilla(); }
        catch (DirectoryNotFoundException) { return Semilla(); }
    }

    private FileStream Bloquear()
    {
        for (int intento = 0; ; intento++)
        {
            try { return new FileStream(ruta + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None); }
            catch (IOException error) when ((error.HResult & 0xffff) is 32 or 33)
            {
                if (intento >= 20) throw new ReglaException("Otra operación está guardando datos. Intenta de nuevo.");
                Thread.Sleep(25);
            }
        }
    }

    public T Cambiar<T>(Func<EstadoDemo, T> cambio)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        // El bloqueo incluye lectura, validación y reemplazo para proteger el stock entre instancias.
        using var bloqueo = Bloquear();
        var estado = Leer();
        var resultado = cambio(estado);
        string temporal = ruta + ".tmp";
        File.WriteAllText(temporal, JsonSerializer.Serialize(estado));
        File.Move(temporal, ruta, overwrite: true);
        return resultado;
    }

    private static EstadoDemo Semilla()
    {
        var nombres = new[] { "Hamburguesas", "Pepitos", "Perros calientes", "Salchipapas", "Bebidas", "Combos", "Adicionales" };
        var productos = new (string Nombre, string Descripcion, decimal Precio)[]
        {
            ("Hamburguesa clásica", "Carne, queso, vegetales y salsa de la casa.", 6.50m),
            ("Pepito de pollo", "Pan tostado, pollo, papas y salsa.", 7.25m),
            ("Perro venezolano", "Salchicha, repollo, papas y salsas.", 4.25m),
            ("Salchipapas", "Papas doradas, salchicha y salsa.", 5.50m),
            ("Limonada", "Bebida de limón.", 2m),
            ("Combo BurdaBite", "Hamburguesa, papas y bebida.", 9.50m),
            ("Papas adicionales", "Porción de papas fritas.", 2.50m)
        };
        return new EstadoDemo
        {
            Categorias = nombres.Select((n, i) => new Categoria(i + 1, n, "")).ToList(),
            Productos = productos.Select((p, i) => new Producto(i + 1, i + 1, $"DEMO-{i + 1:00}", p.Nombre, p.Descripcion, p.Precio, 20, 5)).ToList()
        };
    }
}
