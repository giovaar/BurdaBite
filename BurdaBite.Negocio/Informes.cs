using System.Globalization;
using System.Text;
using BurdaBite.Entidades;
using BurdaBite.Datos;
using Microsoft.VisualBasic.FileIO;

namespace BurdaBite.Negocio;

public sealed partial class Administracion
{
    private static bool Periodo(DateTime utc, DateTime inicio, DateTime fin)
    {
        var fecha = FechaPanama.Local(utc).Date;
        return fecha >= inicio.Date && fecha <= fin.Date;
    }

    public Venta[] Ventas(DateTime inicio, DateTime fin, string agrupar) => Leer(d => AgruparVentas(d, inicio, fin, agrupar));

    private static Venta[] AgruparVentas(EstadoDemo d, DateTime inicio, DateTime fin, string agrupar)
    {
        Reglas.Exigir(inicio.Date <= fin.Date, "El periodo de consulta no es válido.");
        Reglas.Exigir(agrupar is "Fecha" or "Producto" or "Categoría" or "Modalidad", "Selecciona una agrupación válida.");
        var pedidos = d.Pedidos.Where(p => p.Estado != "Cancelado" && Periodo(p.Fecha, inicio, fin)).ToArray();
        if (agrupar is "Producto" or "Categoría")
        {
            Reglas.Exigir(pedidos.All(p => p.DescuentoPorLineaDisponible),
                "Este período incluye descuentos históricos sin detalle por producto. Consulta el total por fecha o modalidad.");
            return pedidos.SelectMany(p => p.Lineas.Select(l => (p.Id, Linea: l)))
                .GroupBy(x => agrupar == "Producto" ? x.Linea.Producto : x.Linea.Categoria)
                .Select(g => new Venta(g.Key, g.Select(x => x.Id).Distinct().Count(), g.Sum(x => x.Linea.Cantidad),
                    g.Sum(x => x.Linea.Subtotal), g.Sum(x => x.Linea.Descuento),
                    g.Sum(x => x.Linea.Subtotal - x.Linea.Descuento), 0)).OrderByDescending(x => x.Neto).ToArray();
        }

        return pedidos.GroupBy(p => agrupar == "Modalidad" ? p.Modalidad : FechaPanama.Local(p.Fecha).ToString("yyyy-MM-dd"))
            .Select(g => new Venta(g.Key, g.Count(), g.Sum(p => p.Lineas.Sum(l => l.Cantidad)),
                g.Sum(p => p.Subtotal), g.Sum(p => p.Descuento), g.Sum(p => p.Total), g.Sum(p => p.Cobrado)))
            .OrderBy(x => x.Grupo).ToArray();
    }

    public Venta[] Cobros(DateTime inicio, DateTime fin) => Leer(d =>
    {
        Reglas.Exigir(inicio.Date <= fin.Date, "El periodo de consulta no es válido.");
        return d.Pedidos.Where(p => p.Estado != "Cancelado").SelectMany(p => p.Pagos.Select(x => (p.Id, Pago: x)))
            .Where(x => x.Pago.Estado == "Confirmado" && Periodo(x.Pago.FechaConfirmacion ?? x.Pago.Fecha, inicio, fin))
            .GroupBy(x => FechaPanama.Local(x.Pago.FechaConfirmacion ?? x.Pago.Fecha).ToString("yyyy-MM-dd"))
            .OrderBy(g => g.Key)
            .Select(g => new Venta(g.Key, g.Select(x => x.Id).Distinct().Count(), 0, 0, 0, 0, g.Sum(x => x.Pago.Monto)))
            .ToArray();
    });

    public Cumplimiento[] Metas() => Leer(CalcularMetas);

    private static Cumplimiento[] CalcularMetas(EstadoDemo d) => d.Metas.Select(m =>
        new Cumplimiento(m, d.Pedidos.Where(p => p.Estado != "Cancelado").SelectMany(p => p.Pagos)
        .Where(p => p.Estado == "Confirmado" && Periodo(p.FechaConfirmacion ?? p.Fecha, m.Inicio, m.Fin)).Sum(p => p.Monto))).ToArray();

    public Producto[] AlertasStock() => Leer(CalcularAlertasStock);

    private static Producto[] CalcularAlertasStock(EstadoDemo d) => d.Productos.Where(p => p.Activo && p.Stock <= p.StockMinimo)
        .OrderBy(p => p.Stock).ToArray();

    public (Pedido[] Pedidos, Venta[] Ventas, Venta[] Destacados, Producto[] Stock, Cumplimiento[] Metas, bool Desglose)
        Resumen(DateTime hoy) => Leer(d =>
    {
        var inicio = hoy.AddDays(-6);
        bool desglose = d.Pedidos.All(p => p.Estado == "Cancelado" || p.DescuentoPorLineaDisponible ||
            !Periodo(p.Fecha, inicio, hoy));
        return (d.Pedidos.ToArray(), AgruparVentas(d, inicio, hoy, "Fecha"),
            desglose ? AgruparVentas(d, inicio, hoy, "Producto").Take(5).ToArray() : Array.Empty<Venta>(),
            CalcularAlertasStock(d), CalcularMetas(d), desglose);
    });

    public Pedido[] Demorados() => Leer(d =>
    {
        var limite = TimeSpan.FromMinutes(ajustes.Leer().DemoraMinutos);
        return d.Pedidos.Where(p => Activo(p) && DateTime.UtcNow - p.Fecha >= limite).OrderBy(p => p.Fecha).ToArray();
    });

    public static bool Activo(Pedido p) => p.Estado is not ("Entregado" or "Cancelado");

    public Producto[] VistaPreviaCsv(string ruta)
    {
        Autorizar();
        var categorias = Categorias().Where(c => c.Activo).ToDictionary(c => c.Nombre, StringComparer.OrdinalIgnoreCase);
        var codigos = Productos().Select(p => p.Codigo).ToHashSet(StringComparer.OrdinalIgnoreCase);
        string[] encabezados = ["Codigo", "Nombre", "Categoria", "Precio", "Descripcion", "StockMinimo"];
        using var lector = new TextFieldParser(ruta, Encoding.UTF8, detectEncoding: true);
        lector.SetDelimiters(",");
        lector.HasFieldsEnclosedInQuotes = true;
        string[] Campos(long fila)
        {
            try { return lector.ReadFields() ?? []; }
            catch (MalformedLineException) { throw new ReglaException($"CSV mal formado en la línea {fila}."); }
        }
        Reglas.Exigir(Campos(lector.LineNumber).SequenceEqual(encabezados, StringComparer.OrdinalIgnoreCase),
            "Encabezados esperados en orden: " + string.Join(", ", encabezados));
        var productos = new List<Producto>();
        while (!lector.EndOfData)
        {
            long fila = lector.LineNumber;
            string[] c = Campos(fila);
            Reglas.Exigir(c.Length == 6, $"La línea {fila} debe tener seis columnas.");
            Reglas.Exigir(c[0].Length is > 0 and <= 20 && c[1].Length is > 0 and <= 100 && c[4].Length <= 500
                && codigos.Add(c[0]), $"Código duplicado o texto inválido en la línea {fila}.");
            Reglas.Exigir(categorias.TryGetValue(c[2], out var categoria), $"Categoría activa desconocida en la línea {fila}.");
            Reglas.Exigir(decimal.TryParse(c[3], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var precio)
                && precio > 0 && precio <= 99_999_999.99m && decimal.Round(precio, 2) == precio, $"Precio inválido en la línea {fila}.");
            Reglas.Exigir(int.TryParse(c[5], out int minimo) && minimo >= 0, $"Stock mínimo inválido en la línea {fila}.");
            productos.Add(new Producto(0, categoria!.Id, c[0], c[1], c[4], precio, 0, minimo));
            Reglas.Exigir(productos.Count <= 10_000, "El límite es de 10 000 productos por archivo.");
        }
        Reglas.Exigir(productos.Count > 0, "El archivo no contiene productos.");
        return productos.ToArray();
    }

    public void ExportarCsv(string ruta, IEnumerable<Venta> ventas)
    {
        Autorizar();
        using var archivo = new StreamWriter(ruta, false, new UTF8Encoding(true));
        archivo.WriteLine("Grupo,Pedidos,Unidades,Bruto,Descuento,Neto,Cobrado");
        foreach (var venta in ventas)
            archivo.WriteLine(FormattableString.Invariant($"{Celda(venta.Grupo)},{venta.Pedidos},{venta.Unidades},{venta.Bruto:0.00},{venta.Descuento:0.00},{venta.Neto:0.00},{venta.Cobrado:0.00}"));
    }

    private static string Celda(string texto)
    {
        // El prefijo evita que una hoja de cálculo interprete nombres como fórmulas.
        string limpio = texto.TrimStart();
        if (limpio.Length > 0 && "=+-@".Contains(limpio[0]) || texto.Length > 0 && char.IsControl(texto[0])) texto = "'" + texto;
        return "\"" + texto.Replace("\"", "\"\"") + "\"";
    }
}
