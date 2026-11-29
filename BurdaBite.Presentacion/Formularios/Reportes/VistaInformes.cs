namespace BurdaBite.Formularios.Reportes;

public sealed partial class VistaInformes : UserControl
{
    public VistaInformes() => InitializeComponent();

    internal event EventHandler? Consultar;
    private void AlConsultar(object? sender, EventArgs e) => Consultar?.Invoke(this, e);

    internal event EventHandler? Exportar;
    private void AlExportar(object? sender, EventArgs e) => Exportar?.Invoke(this, e);
}
