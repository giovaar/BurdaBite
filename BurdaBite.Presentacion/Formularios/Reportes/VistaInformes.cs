namespace BurdaBite.Formularios.Reportes;

public sealed partial class VistaInformes : UserControl
{
    public VistaInformes()
    {
        InitializeComponent();
        totales.TextChanged += (_, _) => AjustarTotales();
        SizeChanged += (_, _) => AjustarTotales();
    }

    private void AjustarTotales()
    {
        int ancho = Math.Max(1, totales.ClientSize.Width - totales.Padding.Horizontal);
        int alto = TextRenderer.MeasureText(totales.Text, totales.Font, new Size(ancho, int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
        totales.Height = Math.Max(45, alto + totales.Padding.Vertical);
    }

    internal event EventHandler? Consultar;
    private void AlConsultar(object? sender, EventArgs e) => Consultar?.Invoke(this, e);

    internal event EventHandler? Exportar;
    private void AlExportar(object? sender, EventArgs e) => Exportar?.Invoke(this, e);
}
