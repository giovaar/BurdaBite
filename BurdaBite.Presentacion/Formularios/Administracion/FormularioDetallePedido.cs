namespace BurdaBite.Formularios.Administracion;

public sealed partial class FormularioDetallePedido : Form
{
    public FormularioDetallePedido()
    {
        InitializeComponent();
        Load += (_, _) => Tema.Aplicar(this);
    }

    internal event EventHandler? Registrar;
    private void AlRegistrar(object? sender, EventArgs e) => Registrar?.Invoke(this, e);

    internal event EventHandler? Confirmar;
    private void AlConfirmar(object? sender, EventArgs e) => Confirmar?.Invoke(this, e);

    internal event EventHandler? Anular;
    private void AlAnular(object? sender, EventArgs e) => Anular?.Invoke(this, e);
}
