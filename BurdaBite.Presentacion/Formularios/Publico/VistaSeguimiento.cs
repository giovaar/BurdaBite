namespace BurdaBite.Formularios.Publico;

public sealed partial class VistaSeguimiento : UserControl
{
    public VistaSeguimiento()
    {
        InitializeComponent();
        panel.SizeChanged += (_, _) => Ajustar();
        Load += (_, _) => Ajustar();
    }

    internal void Ajustar()
    {
        if (panel.IsDisposed) return;
        int ancho = Math.Max(1, panel.ClientSize.Width - panel.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 16);
        int limite = Math.Min(ancho, (int)Math.Round(640 * DeviceDpi / 96.0));
        codigo.Width = Math.Max(1, limite - codigo.Margin.Horizontal);
        resultado.MaximumSize = new Size(Math.Max(1, limite - resultado.Margin.Horizontal), 0);
        resumenProductos.MaximumSize = new Size(Math.Max(1, limite - resumenProductos.Margin.Horizontal), 0);
        totalSeguimiento.MaximumSize = new Size(limite, 0);
    }

    internal event EventHandler? AlConsultar;
    private void EmitirAlConsultar(object? sender, EventArgs e) => AlConsultar?.Invoke(this, e);
}
