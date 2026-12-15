using System.Drawing.Drawing2D;
using System.Globalization;
using BurdaBite.Entidades;

namespace BurdaBite.Controles;

internal sealed class GraficaLineal : Control
{
    private readonly (DateTime Fecha, decimal Valor)[] puntos;
    private readonly ToolTip tooltip = new() { AutoPopDelay = 5000, InitialDelay = 120, ReshowDelay = 80 };
    private PointF[] coordenadas = [];
    private int indiceActivo = -1;

    public GraficaLineal(DateTime inicio, DateTime fin, Venta[] ventas, bool bruto = false)
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;

        var porFecha = ventas.ToDictionary(v => v.Grupo, v => bruto ? v.Bruto : v.Neto, StringComparer.Ordinal);
        int dias = Math.Max(1, (fin.Date - inicio.Date).Days + 1);
        puntos = Enumerable.Range(0, dias)
            .Select(i =>
            {
                var fecha = inicio.Date.AddDays(i);
                porFecha.TryGetValue(fecha.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), out decimal neto);
                return (fecha, neto);
            })
            .ToArray();
    }

    public GraficaLineal(Venta[] serie, bool bruto = false)
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
        puntos = serie.Select(v => (DateTime.ParseExact(v.Grupo, "yyyy-MM-dd", CultureInfo.InvariantCulture), bruto ? v.Bruto : v.Neto)).ToArray();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) tooltip.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.Clear(Color.White);
        g.SmoothingMode = SmoothingMode.AntiAlias;

        if (puntos.Length == 0 || Width < 140 || Height < 100) return;

        decimal maxBruto = puntos.Max(p => p.Valor);
        decimal techo = CalcularTecho(maxBruto);
        const int divisiones = 4;

        using var fuenteEje = new Font(Tema.Fuente.FontFamily, 8.5f);
        string[] etiquetasY = Enumerable.Range(0, divisiones + 1)
            .Select(i => FormatearMoneda(techo * i / divisiones, techo))
            .ToArray();
        int anchoEtiquetaY = etiquetasY.Max(t => TextRenderer.MeasureText(g, t, fuenteEje).Width);

        int margenIzq = Math.Max(46, anchoEtiquetaY + 14);
        int margenDer = 24;
        int margenSup = 18;
        int margenInf = Math.Max(34, fuenteEje.Height + 18);

        var area = new Rectangle(margenIzq, margenSup, Math.Max(10, Width - margenIzq - margenDer),
            Math.Max(10, Height - margenSup - margenInf));

        using var plumaRejilla = new Pen(Tema.GrisClaro, 1f);
        using var plumaEje = new Pen(Color.FromArgb(200, 200, 200), 1f);
        for (int i = 0; i <= divisiones; i++)
        {
            float y = area.Bottom - (float)i / divisiones * area.Height;
            g.DrawLine(i == 0 ? plumaEje : plumaRejilla, area.Left, y, area.Right, y);
            TextRenderer.DrawText(g, etiquetasY[i], fuenteEje,
                new Rectangle(4, (int)Math.Round(y - fuenteEje.Height / 2f), margenIzq - 10, fuenteEje.Height + 2),
                Tema.Secundario, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        g.DrawLine(plumaEje, area.Left, area.Top, area.Left, area.Bottom);

        coordenadas = new PointF[puntos.Length];
        float pasoX = puntos.Length == 1 ? 0 : (float)area.Width / (puntos.Length - 1);
        for (int i = 0; i < puntos.Length; i++)
        {
            float x = puntos.Length == 1 ? area.Left + area.Width / 2f : area.Left + i * pasoX;
            float proporcion = techo > 0 ? (float)(puntos[i].Valor / techo) : 0f;
            float y = area.Bottom - proporcion * area.Height;
            coordenadas[i] = new PointF(x, y);

            string etiquetaX = puntos[i].Fecha.ToString("dd/MM", CultureInfo.InvariantCulture);
            int anchoTexto = TextRenderer.MeasureText(g, etiquetaX, fuenteEje).Width + 6;
            TextRenderer.DrawText(g, etiquetaX, fuenteEje,
                new Rectangle((int)Math.Round(x - anchoTexto / 2f), area.Bottom + 6, anchoTexto, fuenteEje.Height + 2),
                Tema.Secundario, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPrefix);
        }

        if (coordenadas.Length >= 2)
        {
            using var relleno = new LinearGradientBrush(
                new Rectangle(area.Left, area.Top, area.Width, Math.Max(1, area.Height)),
                Color.FromArgb(65, Tema.Amarillo), Color.FromArgb(8, Tema.Amarillo), LinearGradientMode.Vertical);
            using var ruta = new GraphicsPath();
            ruta.AddLine(coordenadas[0].X, area.Bottom, coordenadas[0].X, coordenadas[0].Y);
            ruta.AddLines(coordenadas);
            ruta.AddLine(coordenadas[^1].X, coordenadas[^1].Y, coordenadas[^1].X, area.Bottom);
            ruta.CloseFigure();
            g.FillPath(relleno, ruta);

            using var plumaLinea = new Pen(Tema.Amarillo, 2.6f) { LineJoin = LineJoin.Round };
            g.DrawLines(plumaLinea, coordenadas);
        }

        using var pincelPunto = new SolidBrush(Tema.Amarillo);
        using var plumaBorde = new Pen(Tema.Carbon, 1.8f);
        using var pincelActivo = new SolidBrush(Tema.Carbon);
        using var plumaHalo = new Pen(Color.FromArgb(90, Tema.Amarillo), 5f);

        for (int i = 0; i < coordenadas.Length; i++)
        {
            float radio = i == indiceActivo ? 5.5f : 4f;
            var pt = coordenadas[i];
            if (i == indiceActivo)
                g.DrawEllipse(plumaHalo, pt.X - 7f, pt.Y - 7f, 14f, 14f);
            g.FillEllipse(i == indiceActivo ? pincelActivo : pincelPunto, pt.X - radio, pt.Y - radio, radio * 2, radio * 2);
            g.DrawEllipse(plumaBorde, pt.X - radio, pt.Y - radio, radio * 2, radio * 2);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int cercano = -1;
        float mejorDistancia = 18f * 18f;
        for (int i = 0; i < coordenadas.Length; i++)
        {
            float dx = e.X - coordenadas[i].X;
            float dy = e.Y - coordenadas[i].Y;
            float dist2 = dx * dx + dy * dy;
            if (dist2 <= mejorDistancia)
            {
                mejorDistancia = dist2;
                cercano = i;
            }
        }

        if (cercano == indiceActivo) return;
        indiceActivo = cercano;
        Cursor = cercano >= 0 ? Cursors.Hand : Cursors.Default;
        if (cercano >= 0)
        {
            var (fecha, valor) = puntos[cercano];
            tooltip.SetToolTip(this, $"{fecha:dd/MM/yyyy}\nVentas netas: ${valor:N2}");
        }
        else
        {
            tooltip.SetToolTip(this, string.Empty);
        }
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (indiceActivo < 0) return;
        indiceActivo = -1;
        Cursor = Cursors.Default;
        tooltip.SetToolTip(this, string.Empty);
        Invalidate();
    }

    private static decimal CalcularTecho(decimal maximo)
    {
        if (maximo <= 0) return 10m;
        double valor = (double)maximo;
        double magnitud = Math.Pow(10, Math.Floor(Math.Log10(valor)));
        double norm = valor / magnitud;
        double paso = norm <= 1.2 ? 1.2 : norm <= 2 ? 2 : norm <= 4 ? 4 : norm <= 6 ? 6 : norm <= 8 ? 8 : 10;
        return (decimal)(paso * magnitud);
    }

    private static string FormatearMoneda(decimal valor, decimal techo) =>
        techo < 10m ? $"${valor:N2}" : $"${valor:N0}";
}
