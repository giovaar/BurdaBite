namespace BurdaBite.Formularios.Cocina;

public sealed partial class VistaCocina : UserControl
{
    public VistaCocina() => InitializeComponent();

    internal event EventHandler? Actualizar;
    private void AlActualizar(object? sender, EventArgs e) => Actualizar?.Invoke(this, e);
}
