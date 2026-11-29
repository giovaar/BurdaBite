using BurdaBite.Negocio;
using BurdaBite.Entidades;

namespace BurdaBite.Formularios.Administracion;

public sealed partial class FormularioAcceso : Form
{
    private readonly Negocio.Administracion admin = null!;
    private readonly bool inicial;
    private readonly Action<string, string>? aprovisionar;

    public FormularioAcceso()
    {
        InitializeComponent();
        Load += (_, _) => Tema.Aplicar(this);
    }

    internal FormularioAcceso(Negocio.Administracion admin, bool inicial) : this()
    {
        this.admin = admin;
        this.inicial = inicial;
        entorno.Text = admin.Demostracion ? "Administración · Demostración local" : "Administración · Azure SQL";
        if (!inicial) return;
        Text = "Configurar administración local";
        etiquetaClave.Text = "Contraseña (mínimo 12 caracteres)";
        entrar.Text = "Crear cuenta local";
    }

    internal FormularioAcceso(Action<string, string> aprovisionar) : this()
    {
        this.aprovisionar = aprovisionar;
        entorno.Text = "Aprovisionamiento autorizado · Azure SQL";
        Text = "Aprovisionar administrador de Azure";
        etiquetaClave.Text = "Contraseña (mínimo 12 caracteres)";
        entrar.Text = "Crear administrador";
    }

    private void AlMostrarClave(object? sender, EventArgs e) => clave.UseSystemPasswordChar = !mostrar.Checked;

    private async void AlEntrar(object? sender, EventArgs e)
    {
        Enabled = false;
        validacion.Text = "";
        var u = usuario.Text;
        var p = clave.Text;
        try
        {
            await Task.Run(() =>
            {
                if (aprovisionar is not null) aprovisionar(u, p);
                else
                {
                    if (inicial) admin.Inicializar(u, p);
                    admin.Iniciar(u, p);
                }
            });
            if (aprovisionar is not null) MessageBox.Show(this, "Administrador inicial registrado en Azure.", Text);
            DialogResult = DialogResult.OK;
        }
        catch (ReglaException error) { validacion.Text = error.Message; }
        catch (Exception) { validacion.Text = "No se pudo abrir el acceso administrativo."; }
        finally
        {
            if (!IsDisposed)
            {
                Enabled = true;
                clave.Clear();
            }
        }
    }
}
