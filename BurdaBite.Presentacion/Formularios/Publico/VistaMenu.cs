namespace BurdaBite.Formularios.Publico;

public sealed partial class VistaMenu : UserControl
{
    public VistaMenu() => InitializeComponent();

    internal event EventHandler? AlFiltrarProductos;
    private void EmitirAlFiltrarProductos(object? sender, EventArgs e) => AlFiltrarProductos?.Invoke(this, e);
}
