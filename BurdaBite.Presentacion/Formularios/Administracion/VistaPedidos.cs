namespace BurdaBite.Formularios.Administracion;

public sealed partial class VistaPedidos : UserControl
{
    public VistaPedidos() => InitializeComponent();

    internal event EventHandler? Detalle;
    private void AlDetalle(object? sender, EventArgs e) => Detalle?.Invoke(this, e);

    internal event EventHandler? Avanzar;
    private void AlAvanzar(object? sender, EventArgs e) => Avanzar?.Invoke(this, e);

    internal event EventHandler? Cancelar;
    private void AlCancelar(object? sender, EventArgs e) => Cancelar?.Invoke(this, e);

    internal event EventHandler? Comprobante;
    private void AlComprobante(object? sender, EventArgs e) => Comprobante?.Invoke(this, e);
}
