namespace BurdaBite.Formularios.Administracion;

public sealed partial class VistaDashboard : UserControl
{
    public VistaDashboard()
    {
        InitializeComponent();
        Load += (_, _) =>
        {
            if (DesignMode) return;
            Tema.Aplicar(this);
            AjustarVentas();
        };
        panel.SizeChanged += (_, _) => AjustarVentas();
        indicadores.SizeChanged += (_, _) => AjustarVentas();
    }

    internal void AjustarVentas()
    {
        if (panel.IsDisposed || ventas.IsDisposed) return;
        int ancho = Math.Max(220, panel.ClientSize.Width - 10);
        ventas.Width = ancho - 6;
        indicadores.Width = ancho;
        indicadores.MaximumSize = new Size(ancho, 0);
        accesos.MaximumSize = new Size(ancho, 0);
        resumenOperativo.MaximumSize = new Size(ancho, 0);
        mejoresProductos.MaximumSize = new Size(Math.Max(200, ancho - 8), 0);
        alertasRecientes.MaximumSize = new Size(Math.Max(200, ancho - 8), 0);

        var tarjetas = indicadores.Controls.OfType<FlowLayoutPanel>().ToArray();
        int columnas = ancho >= 720 ? 3 : ancho >= 440 ? 2 : 1;
        int anchoTarjeta = Math.Max(160, (ancho - columnas * 8) / columnas);
        foreach (var tarjeta in tarjetas)
        {
            tarjeta.Width = anchoTarjeta;

            tarjeta.Padding = new Padding(12, 8, 8, 4);
            int alto = tarjeta.Padding.Vertical;
            foreach (var etiqueta in tarjeta.Controls.OfType<Label>())
            {
                etiqueta.MaximumSize = new Size(Math.Max(1, anchoTarjeta - tarjeta.Padding.Horizontal - etiqueta.Margin.Horizontal), 0);
                alto += etiqueta.GetPreferredSize(etiqueta.MaximumSize).Height + etiqueta.Margin.Vertical;
            }
            tarjeta.Height = Math.Max((int)Math.Round(92 * DeviceDpi / 96.0), alto + 4);
        }
    }

    internal event EventHandler? Pedidos;
    private void AlPedidos(object? sender, EventArgs e) => Pedidos?.Invoke(this, e);

    internal event EventHandler? Cocina;
    private void AlCocina(object? sender, EventArgs e) => Cocina?.Invoke(this, e);

    internal event EventHandler? Inventario;
    private void AlInventario(object? sender, EventArgs e) => Inventario?.Invoke(this, e);
}
