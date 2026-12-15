using System.Drawing.Drawing2D;
using BurdaBite.Entidades;

namespace BurdaBite.Controles;

internal sealed class Barras : Control
{
    private readonly Venta[] datos;
    private readonly Func<Venta, decimal> valor;
    private readonly string unidad;
    private readonly ToolTip tooltip = new() { AutoPopDelay = 5000, InitialDelay = 120, ReshowDelay = 80 };
    private Rectangle[] filasRect = [];
    private int filaActiva = -1;

    public Barras() : this([], valor => valor.Neto, "USD") { }

    public Barras(Venta[] datos, Func<Venta, decimal> valor, string unidad)
    {
        this.datos = datos;
        this.valor = valor;
        this.unidad = unidad;
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    public int AlturaSugerida => Math.Max(80, datos.Length * FilaAlto() + 24);

    private int FilaAlto() => Math.Max(36, Tema.Fuente.Height + 16);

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

        if (datos.Length == 0)
        {
            TextRenderer.DrawText(g, "No hay datos para graficar.", Tema.Fuente, new Point(12, 12), Tema.Carbon);
            filasRect = [];
            return;
        }

        decimal maximo = Math.Max(1m, datos.Max(valor));
        string[] textosValor = datos.Select(FormatearValor).ToArray();
        int maxEtiqueta = datos.Max(d => TextRenderer.MeasureText(g, d.Grupo, Tema.Fuente).Width);
        int maxValor = textosValor.Max(t => TextRenderer.MeasureText(g, t, Tema.Fuente).Width);

        int anchoValores = Math.Clamp(maxValor + 16, 76, 150);
        int maxAnchoEtiquetas = Math.Max(140, (int)(Width * 0.36));
        int anchoEtiquetas = Math.Clamp(maxEtiqueta + 16, 120, maxAnchoEtiquetas);
        int margenDer = 16;
        int anchoGrafico = Math.Max(40, Width - anchoEtiquetas - anchoValores - margenDer - 12);

        int espacio = FilaAlto();
        int altoBarra = Math.Max(14, espacio - 16);
        filasRect = new Rectangle[datos.Length];

        using var pincelBarra = new SolidBrush(Tema.Amarillo);
        using var pincelBarraActiva = new SolidBrush(ControlPaint.Dark(Tema.Amarillo, 0.08f));
        using var pincelPista = new SolidBrush(Tema.Crema);
        using var pincelFondoActivo = new SolidBrush(Color.FromArgb(249, 247, 242));

        for (int i = 0; i < datos.Length; i++)
        {
            var dato = datos[i];
            int y = 10 + i * espacio;
            var rectFila = new Rectangle(6, y, Math.Max(1, Width - 12), espacio - 2);
            filasRect[i] = rectFila;

            if (i == filaActiva)
                g.FillRectangle(pincelFondoActivo, rectFila);

            TextRenderer.DrawText(g, dato.Grupo, Tema.Fuente,
                new Rectangle(12, y, anchoEtiquetas - 12, espacio),
                Tema.Carbon,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            int yBarra = y + (espacio - altoBarra) / 2;
            g.FillRectangle(pincelPista, anchoEtiquetas, yBarra, anchoGrafico, altoBarra);

            float ancho = Math.Max(valor(dato) > 0 ? 4f : 0f, (float)(valor(dato) / maximo) * anchoGrafico);
            g.FillRectangle(i == filaActiva ? pincelBarraActiva : pincelBarra, anchoEtiquetas, yBarra, ancho, altoBarra);

            TextRenderer.DrawText(g, textosValor[i], Tema.Fuente,
                new Rectangle(anchoEtiquetas + anchoGrafico + 8, y, anchoValores, espacio),
                Tema.Carbon,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int encontrada = -1;
        for (int i = 0; i < filasRect.Length; i++)
        {
            if (filasRect[i].Contains(e.Location))
            {
                encontrada = i;
                break;
            }
        }
        if (encontrada == filaActiva) return;
        filaActiva = encontrada;
        if (encontrada >= 0)
        {
            var d = datos[encontrada];
            tooltip.SetToolTip(this, $"{d.Grupo}\n{FormatearValor(d)} · {d.Pedidos} pedidos");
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
        if (filaActiva < 0) return;
        filaActiva = -1;
        tooltip.SetToolTip(this, string.Empty);
        Invalidate();
    }

    private string FormatearValor(Venta dato)
    {
        decimal v = valor(dato);
        return unidad == "USD" ? $"${v:N2}" : $"{v:N0} {unidad}";
    }
}
