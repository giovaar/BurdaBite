namespace BurdaBite.Formularios.Publico;

public sealed partial class VistaMenu : UserControl
{
    public VistaMenu()
    {
        InitializeComponent();
        panelPedido.SizeChanged += (_, _) => AjustarResumen();
        Load += (_, _) => AjustarResumen();
    }

    private void AjustarResumen()
    {
        if (panelPedido.IsDisposed) return;
        int ancho = Math.Max(1, panelPedido.ClientSize.Width - panelPedido.Padding.Horizontal - 12);
        tituloPedido.MaximumSize = new Size(ancho, 0);
        resumenPedido.MaximumSize = new Size(ancho, 0);
        continuar.MinimumSize = Size.Empty;
        continuar.AutoSize = false;
        continuar.Width = Math.Max(1, ancho - continuar.Margin.Horizontal);
        continuar.Height = Math.Max((int)Math.Round(44 * DeviceDpi / 96.0), continuar.Font.Height + 16);
    }

    internal event EventHandler? AlFiltrarProductos;
    private void EmitirAlFiltrarProductos(object? sender, EventArgs e) => AlFiltrarProductos?.Invoke(this, e);
}
