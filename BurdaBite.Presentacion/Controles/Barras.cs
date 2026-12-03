using BurdaBite.Entidades;

namespace BurdaBite.Controles;

internal sealed class Barras(Venta[] datos, Func<Venta, decimal> valor, string unidad) : Control
{
    public Barras() : this([], valor => valor.Neto, "USD") { }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.Clear(Color.White);
        if (datos.Length == 0)
        {
            e.Graphics.DrawString("No hay datos para graficar.", Tema.Fuente, Brushes.Black, 10, 10);
            return;
        }
        var maximo = Math.Max(1m, datos.Max(valor));
        int etiquetas = Math.Clamp(Width / 3, 80, 180);
        int anchoGrafico = Math.Max(0, Width - etiquetas - 104);
        using var barra = new SolidBrush(Tema.Amarillo);
        using var pista = new SolidBrush(Tema.Crema);
        int espacio = Math.Min(34, Math.Max(13, (Height - 28) / datos.Length));
        int filas = Math.Min(datos.Length, Math.Max(0, (Height - 28) / espacio));
        for (int i = 0; i < filas; i++)
        {
            var dato = datos[i];
            int y = 8 + i * espacio;
            TextRenderer.DrawText(e.Graphics, dato.Grupo, Tema.Fuente, new Rectangle(8, y, etiquetas - 8, espacio), Tema.Carbon,
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
            float ancho = (float)(valor(dato) / maximo) * anchoGrafico;
            e.Graphics.FillRectangle(pista, etiquetas, y + 5, anchoGrafico, espacio - 10);
            e.Graphics.FillRectangle(barra, etiquetas, y + 5, ancho, espacio - 10);
            string numero = valor(dato).ToString(unidad == "USD" ? "N2" : "N0");
            TextRenderer.DrawText(e.Graphics, $"{numero} {unidad}", Tema.Fuente,
                new Rectangle(etiquetas + anchoGrafico + 6, y, 94, espacio), Tema.Carbon,
                TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
        if (filas < datos.Length)
            e.Graphics.DrawString($"{filas} de {datos.Length} grupos visibles. Consulta la tabla para ver todos.", Tema.Fuente, Brushes.Black, 8, Height - 24);
    }
}
