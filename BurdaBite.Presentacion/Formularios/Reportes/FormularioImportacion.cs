namespace BurdaBite.Formularios.Reportes;

public sealed partial class FormularioImportacion : Form
{
    public FormularioImportacion()
    {
        InitializeComponent();
        Load += (_, _) => Tema.Aplicar(this);
    }

    internal event EventHandler? Importar;
    private void AlImportar(object? sender, EventArgs e) => Importar?.Invoke(this, e);
}
