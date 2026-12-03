using System.Text.Json;
using System.Text.Json.Serialization;
using BurdaBite.Datos;
using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public static class CatalogoBurda
{
    private static readonly Lazy<PerfilComercial> perfil = new(() => Leer<PerfilComercial>("burda-negocio.json"));
    private static readonly Lazy<ProductoComercial[]> productos = new(() => Leer<ProductoComercial[]>("catalogo-burda.json"));
    public static PerfilComercial Perfil => perfil.Value;
    public static IReadOnlyList<ProductoComercial> Productos => Array.AsReadOnly(productos.Value);

    private static T Leer<T>(string nombre)
    {
        using var recurso = typeof(CatalogoBurda).Assembly.GetManifestResourceStream("BurdaBite.Negocio.Datos." + nombre)
            ?? throw new IOException("No se encontró el catálogo comercial incluido.");
        return JsonSerializer.Deserialize<T>(recurso, new JsonSerializerOptions { NumberHandling = JsonNumberHandling.AllowReadingFromString })
            ?? throw new IOException("El catálogo comercial está incompleto.");
    }

    internal static bool Aplicar(AlmacenDemo almacen)
    {
        if (almacen.Leer().VersionCatalogoBurda == Perfil.Version) return false;
        return almacen.Cambiar(d =>
        {
            if (d.VersionCatalogoBurda == Perfil.Version) return false;
            Reglas.Exigir(Productos.Count == 40 && Productos.Select(p => p.Codigo).Distinct().Count() == 40,
                "El catálogo autorizado debe contener 40 códigos únicos.");
            foreach (var producto in Productos)
                Reglas.Exigir(!d.Productos.Any(p => p.Codigo == producto.Codigo && p.Nombre != producto.Nombre),
                    "Un código del catálogo comercial ya se utiliza en otro producto.");
            almacen.RespaldarCatalogo();
            for (int i = 0; i < d.Productos.Count; i++)
                if (d.Productos[i].Codigo.StartsWith("DEMO-", StringComparison.OrdinalIgnoreCase)
                    || d.Productos[i].Codigo.StartsWith("ACA-", StringComparison.OrdinalIgnoreCase))
                    d.Productos[i] = d.Productos[i] with { Activo = false };
            foreach (var producto in Productos)
            {
                var categoria = d.Categorias.Find(c => c.Nombre.Equals(producto.Categoria, StringComparison.OrdinalIgnoreCase));
                if (categoria is null)
                {
                    categoria = new Categoria(Reglas.Id(d.Categorias, c => c.Id), producto.Categoria, "Catálogo autorizado de BURDABITES");
                    d.Categorias.Add(categoria);
                }
                else if (!categoria.Activo)
                {
                    categoria = categoria with { Activo = true };
                    d.Categorias[d.Categorias.FindIndex(c => c.Id == categoria.Id)] = categoria;
                }
                if (d.Productos.Any(p => p.Codigo == producto.Codigo)) continue;
                var nuevo = new Producto(Reglas.Id(d.Productos, p => p.Id), categoria.Id, producto.Codigo,
                    producto.Nombre, producto.Descripcion, producto.Precio, 0, 5, Imagen: producto.Imagen);
                d.Productos.Add(nuevo);
                Reglas.Mover(d, nuevo.Id, 20, "Entrada", "Stock ficticio autorizado de demostración · Catálogo BURDABITES");
            }
            d.VersionCatalogoBurda = Perfil.Version;
            d.Auditoria.Add(new(DateTime.UtcNow, "Aplicar catálogo comercial autorizado de BURDABITES; stock ficticio de 20 unidades"));
            return true;
        });
    }
}
