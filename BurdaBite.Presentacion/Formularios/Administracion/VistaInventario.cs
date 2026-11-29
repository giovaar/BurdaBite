namespace BurdaBite.Formularios.Administracion;

public sealed partial class VistaInventario : UserControl
{
    public VistaInventario() => InitializeComponent();

    internal event EventHandler? Registrar;
    private void AlRegistrar(object? sender, EventArgs e) => Registrar?.Invoke(this, e);
}
