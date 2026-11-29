namespace BurdaBite.Formularios.Reportes;

public sealed partial class VistaAlertas : UserControl
{
    public VistaAlertas() => InitializeComponent();

    internal event EventHandler? Actualizar;
    private void AlActualizar(object? sender, EventArgs e) => Actualizar?.Invoke(this, e);
}
