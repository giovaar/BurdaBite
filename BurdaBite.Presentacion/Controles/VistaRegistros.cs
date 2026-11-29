namespace BurdaBite.Controles;

public sealed partial class VistaRegistros : UserControl
{
    public VistaRegistros() => InitializeComponent();

    internal event EventHandler? Nuevo;
    private void Alnuevo(object? sender, EventArgs e) => Nuevo?.Invoke(this, e);

    internal event EventHandler? Editar;
    private void Aleditar(object? sender, EventArgs e) => Editar?.Invoke(this, e);

    internal event EventHandler? Estado;
    private void Alestado(object? sender, EventArgs e) => Estado?.Invoke(this, e);

    internal event EventHandler? Extra;
    private void Alextra(object? sender, EventArgs e) => Extra?.Invoke(this, e);
}
