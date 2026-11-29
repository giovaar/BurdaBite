namespace BurdaBite.Formularios.Publico;

public sealed partial class VistaSeguimiento : UserControl
{
    public VistaSeguimiento() => InitializeComponent();

    internal event EventHandler? AlConsultar;
    private void EmitirAlConsultar(object? sender, EventArgs e) => AlConsultar?.Invoke(this, e);
}
