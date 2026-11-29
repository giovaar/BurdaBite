namespace BurdaBite.Formularios.Reportes;

public sealed partial class VistaMetas : UserControl
{
    public VistaMetas() => InitializeComponent();

    internal event EventHandler? Nueva;
    private void AlNueva(object? sender, EventArgs e) => Nueva?.Invoke(this, e);
}
