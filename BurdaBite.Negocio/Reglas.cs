using BurdaBite.Datos;
using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

internal static class Reglas
{
    internal static void Exigir(bool valido, string error)
    {
        if (!valido) throw new ReglaException(error);
    }

    internal static void Texto(string valor, int limite, bool requerido = true)
        => Exigir(valor.Length <= limite && (!requerido || !string.IsNullOrWhiteSpace(valor)), $"Revisa los campos de texto. Límite de {limite} caracteres.");

    internal static int Id<T>(IEnumerable<T> elementos, Func<T, int> id) => elementos.Select(id).DefaultIfEmpty().Max() + 1;

    internal static void Mover(EstadoDemo d, int id, int delta, string tipo, string motivo)
    {
        Texto(motivo, 250);
        int i = d.Productos.FindIndex(x => x.Id == id);
        Exigir(i >= 0, "El producto no existe.");
        var producto = d.Productos[i];
        long nuevo = (long)producto.Stock + delta;
        Exigir(delta != 0 && nuevo >= 0 && nuevo <= int.MaxValue, "La cantidad no deja un stock válido.");
        d.Productos[i] = producto with { Stock = (int)nuevo };
        d.Movimientos.Add(new(id, tipo, Math.Abs(delta), producto.Stock, (int)nuevo, motivo, DateTime.UtcNow));
    }
}
