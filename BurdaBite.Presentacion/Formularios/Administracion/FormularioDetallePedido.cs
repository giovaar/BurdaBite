namespace BurdaBite.Formularios.Administracion;

public sealed partial class FormularioDetallePedido : Form
{
    public FormularioDetallePedido()
    {
        InitializeComponent();
        SizeChanged += (_, _) => notas.MaximumSize = new Size(Math.Max(320, ClientSize.Width - 16), 0);
        Load += (_, _) => Tema.Aplicar(this);
    }

    internal event EventHandler? Registrar;
    private void AlRegistrar(object? sender, EventArgs e) => Registrar?.Invoke(this, e);

    internal event EventHandler? Confirmar;
    private void AlConfirmar(object? sender, EventArgs e) => Confirmar?.Invoke(this, e);

    internal event EventHandler? Anular;
    private void AlAnular(object? sender, EventArgs e) => Anular?.Invoke(this, e);
}
