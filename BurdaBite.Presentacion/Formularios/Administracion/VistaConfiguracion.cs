namespace BurdaBite.Formularios.Administracion;

public sealed partial class VistaConfiguracion : UserControl
{
    public VistaConfiguracion() => InitializeComponent();

    internal event EventHandler? Cargar;
    private void AlCargar(object? sender, EventArgs e) => Cargar?.Invoke(this, e);
}
