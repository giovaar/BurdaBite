using BurdaBite.Negocio;
using BurdaBite.Entidades;

namespace BurdaBite.Formularios.Administracion;

public sealed partial class FormularioAcceso : Form
{
    private readonly Negocio.Administracion admin = null!;
    private bool inicial;
    private int minimo = 12;
    private readonly Action<string, string>? aprovisionar;

    internal bool CambiarCuentaSql { get; private set; }

    public FormularioAcceso() => InitializeComponent();

    private void PrepararVista()
    {
        Load += (_, _) => { Tema.Aplicar(this); AjustarAnchos(); };
        var imagen = MarcaBurda.Cargar("logo-original.jpg");
        if (imagen is not null)
        {
            var logo = new PictureBox { Image = imagen, SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Right, Width = 100, Margin = new Padding(12), AccessibleName = "Logo de BurdaBite" };
            cabecera.Controls.Add(logo);
            logo.BringToFront();
            Disposed += (_, _) => imagen.Dispose();
        }
        panel.SizeChanged += (_, _) => AjustarAnchos();
    }

    internal FormularioAcceso(Negocio.Administracion admin, bool inicial) : this()
    {
        PrepararVista();
        this.admin = admin;
        if (!admin.Demostracion && !admin.SqlLocal)
        {
            var cambiar = new LinkLabel { Text = "Actualizar cuenta SQL administrativa", AutoSize = true };
            cambiar.LinkClicked += (_, _) => { CambiarCuentaSql = true; DialogResult = DialogResult.Cancel; };
            panel.Controls.Add(cambiar);
        }
        this.inicial = inicial;
        entorno.Text = "Administración · " + admin.Origen;
        ActualizarModo();
    }

    internal FormularioAcceso(Action<string, string> aprovisionar, bool sqlLocal = false) : this()
    {
        PrepararVista();
        this.aprovisionar = aprovisionar;
        minimo = sqlLocal ? 5 : 12;
        entorno.Text = sqlLocal ? "Aprovisionamiento · SQL Server LocalDB" : "Aprovisionamiento autorizado · Azure SQL";
        Text = "Aprovisionar administrador SQL";
        etiquetaClave.Text = $"Contraseña (mínimo {minimo} caracteres)";
        instruccion.Text = sqlLocal ? "Crea una cuenta académica independiente en LocalDB." : "Crea el administrador inicial autorizado de Azure SQL.";
        crear.Text = "Crear administrador";
        crear.Visible = true;
        entrar.Visible = false;
        AcceptButton = crear;
    }

    private void ActualizarModo()
    {
        Text = inicial ? "Configurar administración local" : "Acceso administrativo";
        instruccion.Text = inicial ? "Crea tu cuenta local antes de iniciar sesión." : "Ingresa con tu cuenta autorizada para continuar.";
        etiquetaClave.Text = inicial ? $"Contraseña (mínimo {minimo} caracteres)" : "Contraseña";
        crear.Visible = inicial;
        entrar.Enabled = !inicial;
        AcceptButton = inicial ? crear : entrar;
    }

    private void AjustarAnchos()
    {
        int ancho = Math.Max(1, panel.ClientSize.Width - panel.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 12);
        foreach (Control c in new Control[] { usuario, clave, entrar, crear, regresar }) c.Width = ancho;
        foreach (Label c in new[] { instruccion, entorno, etiquetaClave, validacion }) c.MaximumSize = new Size(ancho, 0);
    }

    private void AlMostrarClave(object? sender, EventArgs e) => clave.UseSystemPasswordChar = !mostrar.Checked;
    private async void AlEntrar(object? sender, EventArgs e) => await Procesar(false);
    private async void AlCrear(object? sender, EventArgs e) => await Procesar(true);

    private async Task Procesar(bool crearCuenta)
    {
        if (!Enabled || (!crearCuenta && inicial) || (crearCuenta && !inicial && aprovisionar is null)) return;
        var u = usuario.Text;
        var p = clave.Text;
        var error = Negocio.Administracion.ValidarCredenciales(u, p, crearCuenta, minimo);
        if (error is not null)
        {
            validacion.ForeColor = Color.FromArgb(124, 26, 36);
            validacion.Text = error;
            if (string.IsNullOrWhiteSpace(u)) usuario.Focus(); else clave.Focus();
            return;
        }
        Enabled = false;
        validacion.Text = "";
        try
        {
            // Las excepciones esperadas se manejan en el mismo hilo que ejecuta la operación.
            string? fallo = await Task.Run<string?>(() =>
            {
                try
                {
                    if (aprovisionar is not null) aprovisionar(u, p);
                    else if (crearCuenta) admin.Inicializar(u, p);
                    else admin.Iniciar(u, p);
                    return null;
                }
                catch (ReglaException ex) { return ex.Message; }
            });
            if (fallo is not null) { validacion.ForeColor = Color.FromArgb(124, 26, 36); validacion.Text = fallo; return; }
            if (aprovisionar is not null)
            {
                MessageBox.Show(this, "Administrador inicial registrado en la base SQL.", Text);
                DialogResult = DialogResult.OK;
            }
            else if (crearCuenta)
            {
                inicial = false;
                ActualizarModo();
                validacion.ForeColor = Color.FromArgb(20, 110, 55);
                validacion.Text = "Cuenta creada. Ingresa tu contraseña e inicia sesión.";
            }
            else DialogResult = DialogResult.OK;
        }
        catch (Exception) { validacion.ForeColor = Color.FromArgb(124, 26, 36); validacion.Text = "No se pudo completar el acceso administrativo. Revisa la configuración y vuelve a intentarlo."; }
        finally
        {
            if (!IsDisposed)
            {
                Enabled = true;
                clave.Clear();
                clave.Focus();
            }
        }
    }
}
