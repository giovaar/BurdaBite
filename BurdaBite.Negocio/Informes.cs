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

    public Venta[] Ventas(DateTime inicio, DateTime fin, string agrupar) => VentasConDesglose(inicio, fin, agrupar).Serie;

    public (Venta[] Serie, bool Estimado, bool Incompleto) VentasConDesglose(DateTime inicio, DateTime fin, string agrupar)
        => Leer(d => AgruparVentas(d, inicio, fin, agrupar));

    public (Venta[] Serie, decimal NetoAnterior, bool Estimado, bool Incompleto) Evolucion(
        DateTime inicio, DateTime fin, string intervalo, int producto, string categoria) => Leer(d =>
    {
        inicio = inicio.Date;
        fin = fin.Date;
        Reglas.Exigir(inicio <= fin && intervalo is "Día" or "Semana" or "Mes", "Revisa el período y la agrupación.");
        var anterior = inicio.AddDays(-(fin - inicio).Days - 1);
        var filas = new List<(DateTime Fecha, Venta Venta)>();
        bool filtrar = producto != 0 || categoria.Length > 0;
        bool estimado = false, incompleto = false;
        foreach (var pedido in d.Pedidos.Where(p => p.Estado != "Cancelado" && Periodo(p.Fecha, anterior, fin)))
        {
            var fecha = FechaPanama.Local(pedido.Fecha).Date;
            var detalle = filtrar ? Desglosar(pedido) : (pedido.Lineas, false);
            if (detalle.Item1.Length == 0 && filtrar)
            {
                incompleto = true;
                continue;
            }
            var lineas = detalle.Item1.Where(l => (producto == 0 || l.IdProducto == producto)
                && (categoria.Length == 0 || l.Categoria == categoria)).ToArray();
            if (filtrar && lineas.Length == 0) continue;
            estimado |= detalle.Item2;
            var bruto = filtrar ? lineas.Sum(l => l.Subtotal) : pedido.Subtotal;
            var descuento = filtrar ? lineas.Sum(l => l.Descuento) : pedido.Descuento;
            var periodo = intervalo switch
            {
                "Semana" => fecha.AddDays(-((int)fecha.DayOfWeek + 6) % 7),
                "Mes" => new DateTime(fecha.Year, fecha.Month, 1),
                _ => fecha
            };
            filas.Add((fecha, new Venta(periodo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), 1,
                lineas.Sum(l => l.Cantidad), bruto, descuento, bruto - descuento, filtrar ? 0 : pedido.Cobrado)));
        }
        var serie = filas.Where(x => x.Fecha >= inicio).Select(x => x.Venta).GroupBy(v => v.Grupo)
            .OrderBy(g => g.Key).Select(g => new Venta(g.Key, g.Count(), g.Sum(v => v.Unidades),
                g.Sum(v => v.Bruto), g.Sum(v => v.Descuento), g.Sum(v => v.Neto), g.Sum(v => v.Cobrado))).ToArray();
        return (serie, filas.Where(x => x.Fecha < inicio).Sum(x => x.Venta.Neto), estimado, incompleto);
    });

    private static (LineaPedido[] Lineas, bool Estimado) Desglosar(Pedido p)
    {
        if (p.Lineas.Length == 0 || p.Lineas.Sum(l => l.Subtotal) != p.Subtotal ||
            p.Descuento < 0 || p.Descuento > p.Subtotal ||
            p.Lineas.Any(l => l.Subtotal < 0 || l.Descuento < 0 || l.Descuento > l.Subtotal))
            return ([], false);
        decimal registrado = p.Lineas.Sum(l => l.Descuento);
        if (registrado == p.Descuento) return (p.Lineas, false);
        if (p.DescuentoPorLineaDisponible || registrado > p.Descuento) return ([], false);

        // Un descuento histórico de cabecera no se reparte arbitrariamente entre productos.
        // Se conservan unidades y bruto; la interfaz identifica que el neto por producto no es exacto.
        return (p.Lineas.Select(l => l with { Descuento = 0 }).ToArray(), true);
    }

    private static (Venta[] Serie, bool Estimado, bool Incompleto) AgruparVentas(
        EstadoDemo d, DateTime inicio, DateTime fin, string agrupar)
    {
        Reglas.Exigir(inicio.Date <= fin.Date, "El periodo de consulta no es válido.");
        Reglas.Exigir(agrupar is "Fecha" or "Producto" or "Categoría" or "Modalidad", "Selecciona una agrupación válida.");
        var pedidos = d.Pedidos.Where(p => p.Estado != "Cancelado" && Periodo(p.Fecha, inicio, fin)).ToArray();
        if (agrupar is "Producto" or "Categoría")
        {
            var detalle = pedidos.Select(p => (Pedido: p, Desglose: Desglosar(p))).ToArray();
            var sinDetalle = detalle.Where(x => x.Desglose.Lineas.Length == 0).Select(x => x.Pedido).ToArray();
            var serie = detalle.SelectMany(p => p.Desglose.Lineas.Select(l => (p.Pedido.Id, Linea: l)))
                .GroupBy(x => agrupar == "Producto" ? x.Linea.Producto : x.Linea.Categoria)
                .Select(g => new Venta(g.Key, g.Select(x => x.Id).Distinct().Count(), g.Sum(x => x.Linea.Cantidad),
                    g.Sum(x => x.Linea.Subtotal), g.Sum(x => x.Linea.Descuento),
                    g.Sum(x => x.Linea.Subtotal - x.Linea.Descuento), 0)).OrderByDescending(x => x.Neto).ToList();
            if (sinDetalle.Length > 0)
                serie.Add(new Venta("Sin desglose conciliable", sinDetalle.Length, sinDetalle.Sum(p => p.Lineas.Sum(l => l.Cantidad)),
                    sinDetalle.Sum(p => p.Subtotal), sinDetalle.Sum(p => p.Descuento), sinDetalle.Sum(p => p.Total), 0));
            return (serie.ToArray(), detalle.Any(x => x.Desglose.Estimado), sinDetalle.Length > 0);
        }

        return (pedidos.GroupBy(p => agrupar == "Modalidad" ? p.Modalidad : FechaPanama.Local(p.Fecha).ToString("yyyy-MM-dd"))
            .Select(g => new Venta(g.Key, g.Count(), g.Sum(p => p.Lineas.Sum(l => l.Cantidad)),
                g.Sum(p => p.Subtotal), g.Sum(p => p.Descuento), g.Sum(p => p.Total), g.Sum(p => p.Cobrado)))
            .OrderBy(x => x.Grupo).ToArray(), false, false);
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

    public (Pedido[] Pedidos, Venta[] Ventas, Venta[] Destacados, Producto[] Stock, Cumplimiento[] Metas, bool Estimado, bool Incompleto)
        Resumen(DateTime hoy) => Leer(d =>
    {
        var inicio = hoy.AddDays(-6);
        var destacados = AgruparVentas(d, inicio, hoy, "Producto");
        var productos = destacados.Serie.AsEnumerable();
        if (destacados.Incompleto) productos = productos.SkipLast(1);
        return (d.Pedidos.ToArray(), AgruparVentas(d, inicio, hoy, "Fecha").Serie, productos.Take(5).ToArray(),
            CalcularAlertasStock(d), CalcularMetas(d), destacados.Estimado, destacados.Incompleto);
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

    public void ExportarCsv(string ruta, IEnumerable<Venta> ventas, bool descuentosNoDistribuibles = false)
    {
        Autorizar();
        using var archivo = new StreamWriter(ruta, false, new UTF8Encoding(true));
        archivo.WriteLine(descuentosNoDistribuibles
            ? "Grupo,Pedidos,Unidades,Bruto,Descuento,Neto,Cobrado,Observacion"
            : "Grupo,Pedidos,Unidades,Bruto,Descuento,Neto,Cobrado");
        foreach (var venta in ventas)
        {
            string neto = descuentosNoDistribuibles ? "" : venta.Neto.ToString("0.00", CultureInfo.InvariantCulture);
            string observacion = descuentosNoDistribuibles
                ? ",\"Neto por producto no disponible: descuento de cabecera no distribuido\"" : "";
            archivo.WriteLine(FormattableString.Invariant($"{Celda(venta.Grupo)},{venta.Pedidos},{venta.Unidades},{venta.Bruto:0.00},{venta.Descuento:0.00},{neto},{venta.Cobrado:0.00}") + observacion);
        }
    }

    private static string Celda(string texto)
    {
        // El prefijo evita que una hoja de cálculo interprete nombres como fórmulas.
        string limpio = texto.TrimStart();
        if (limpio.Length > 0 && "=+-@".Contains(limpio[0]) || texto.Length > 0 && char.IsControl(texto[0])) texto = "'" + texto;
        return "\"" + texto.Replace("\"", "\"\"") + "\"";
    }
}
