namespace BurdaBite.Formularios.Administracion;

public sealed partial class FormularioEditor : Form
{
    private Action? guardar;

    public FormularioEditor()
    {
        InitializeComponent();
        Load += (_, _) => Tema.Aplicar(this);
        cancelar.Click += (_, _) => DialogResult = DialogResult.Cancel;
        CancelButton = cancelar;
    }

    internal FormularioEditor(string titulo, UserControl campos) : this()
    {
        Text = titulo;
        campos.Dock = DockStyle.Fill;
        contenido.Controls.Add(campos);
    }

    internal bool Abrir(Form padre, Action guardar)
    {
        this.guardar = guardar;
        return ShowDialog(padre) == DialogResult.OK;
    }

    private void AlGuardar(object? sender, EventArgs e)
    {
        if (!Enabled || guardar is null) return;
        Enabled = false;
        try
        {
            guardar();
            DialogResult = DialogResult.OK;
        }
        catch (Entidades.ReglaException error) { MessageBox.Show(this, error.Message, Text); }
        catch (Exception) { MessageBox.Show(this, "No se pudo guardar el registro.", Text); }
        finally { if (!IsDisposed) Enabled = true; }
    }
}
