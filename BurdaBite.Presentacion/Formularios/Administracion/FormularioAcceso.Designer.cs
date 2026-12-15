#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class FormularioAcceso
{
    private FlowLayoutPanel panel = null!;
    private Panel cabecera = null!;
    private Label titulo = null!;
    private Label descripcionAcceso = null!;
    private Label instruccion = null!;
    private Label etiquetaUsuario = null!;
    private TextBox usuario = null!;
    private Label etiquetaClave = null!;
    private TextBox clave = null!;
    private CheckBox mostrar = null!;
    private Button entrar = null!;
    private Button crear = null!;

    private Label entorno = null!;
    private Label validacion = null!;
    private Button regresar = null!;

    private void InitializeComponent()
    {
        panel = new FlowLayoutPanel();
        cabecera = new Panel();
        titulo = new Label();
        descripcionAcceso = new Label();
        instruccion = new Label();
        etiquetaUsuario = new Label();
        usuario = new TextBox();
        etiquetaClave = new Label();
        clave = new TextBox();
        mostrar = new CheckBox();
        entrar = new Button();
        crear = new Button();
        SuspendLayout();
        panel.SuspendLayout();
        cabecera.SuspendLayout();
        
        panel.Name = "panel";
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;
        panel.Dock = DockStyle.Fill;
        panel.AutoScroll = true;
        panel.Padding = new Padding(24, 14, 24, 12);
        panel.Controls.Add(instruccion);
        entorno = new Label();
        entorno.Name = "entorno";
        entorno.Text = "Administración · Demostración local";
        entorno.AutoSize = true;
        entorno.ForeColor = Color.FromArgb(75, 85, 99);
        entorno.Margin = new Padding(4, 4, 4, 12);
        panel.Controls.Add(entorno);
        panel.Controls.Add(etiquetaUsuario);
        panel.Controls.Add(usuario);
        panel.Controls.Add(etiquetaClave);
        panel.Controls.Add(clave);
        panel.Controls.Add(mostrar);
        validacion = new Label();
        validacion.Name = "validacion";
        validacion.AutoSize = true;
        validacion.MaximumSize = new Size(340, 0);
        validacion.ForeColor = Color.FromArgb(124, 26, 36);
        validacion.Margin = new Padding(3, 4, 3, 4);
        panel.Controls.Add(validacion);
        panel.Controls.Add(crear);
        panel.Controls.Add(entrar);
        regresar = new Button();
        regresar.Name = "regresar";
        regresar.Text = "Volver";
        regresar.AutoSize = false;
        regresar.Width = 340;
        regresar.MinimumSize = new Size(96, 40);
        regresar.Margin = new Padding(3, 0, 3, 6);
        regresar.FlatStyle = FlatStyle.Flat;
        regresar.BackColor = Color.White;
        regresar.DialogResult = DialogResult.Cancel;
        panel.Controls.Add(regresar);

        cabecera.Name = "cabecera";
        cabecera.Dock = DockStyle.Top;
        cabecera.Height = 100;
        cabecera.BackColor = Color.FromArgb(17, 17, 17);
        cabecera.Controls.Add(titulo);
        cabecera.Controls.Add(descripcionAcceso);

        descripcionAcceso.Name = "descripcionAcceso";
        descripcionAcceso.Text = "Acceso del equipo";
        descripcionAcceso.AutoSize = true;
        descripcionAcceso.ForeColor = Color.White;
        descripcionAcceso.Location = new Point(34, 65);

        instruccion.Name = "instruccion";
        instruccion.Text = "Ingresa con tu cuenta autorizada para continuar.";
        instruccion.AutoSize = true;
        instruccion.MaximumSize = new Size(340, 0);
        instruccion.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        instruccion.Margin = new Padding(3, 0, 3, 4);
        
        titulo.Name = "titulo";
        titulo.Text = "BurdaBite";
        titulo.AutoSize = true;
        titulo.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
        titulo.ForeColor = Color.FromArgb(212, 175, 55);
        titulo.Location = new Point(30, 22);
        
        etiquetaUsuario.Name = "etiquetaUsuario";
        etiquetaUsuario.Text = "Usuario";
        etiquetaUsuario.AutoSize = true;
        etiquetaUsuario.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        etiquetaUsuario.Margin = new Padding(3, 12, 3, 4);
        
        usuario.Name = "usuario";
        usuario.Size = new Size(340, 25);
        usuario.MaxLength = 100;
        
        etiquetaClave.Name = "etiquetaClave";
        etiquetaClave.Text = "Contraseña";
        etiquetaClave.AutoSize = true;
        etiquetaClave.MaximumSize = new Size(340, 0);
        etiquetaClave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        etiquetaClave.Margin = new Padding(3, 10, 3, 4);
        
        clave.Name = "clave";
        clave.Size = new Size(340, 25);
        clave.MaxLength = 256;
        clave.UseSystemPasswordChar = true;
        
        mostrar.Name = "mostrar";
        mostrar.Text = "Mostrar contraseña";
        mostrar.AutoSize = true;
        mostrar.Margin = new Padding(3, 8, 3, 8);
        mostrar.CheckedChanged += AlMostrarClave;
        
        entrar.Name = "entrar";
        entrar.Text = "Iniciar sesión";
        entrar.AutoSize = false;
        entrar.Width = 340;
        entrar.Margin = new Padding(3, 4, 3, 4);
        entrar.Size = new Size(340, 44);
        entrar.MinimumSize = new Size(180, 44);
        entrar.FlatStyle = FlatStyle.Flat;
        entrar.FlatAppearance.BorderSize = 0;
        entrar.BackColor = Color.FromArgb(212, 175, 55);
        entrar.ForeColor = Color.FromArgb(17, 17, 17);
        entrar.TextAlign = ContentAlignment.MiddleCenter;
        entrar.UseVisualStyleBackColor = false;
        entrar.Padding = new Padding(8, 0, 8, 0);
        entrar.Cursor = Cursors.Hand;
        entrar.Click += AlEntrar;
        crear.Name = "crear";
        crear.Text = "Crear cuenta local";
        crear.Size = new Size(340, 44);
        crear.MinimumSize = new Size(180, 44);
        crear.Margin = new Padding(3, 4, 3, 4);
        crear.FlatStyle = FlatStyle.Flat;
        crear.FlatAppearance.BorderSize = 0;
        crear.BackColor = Color.FromArgb(212, 175, 55);
        crear.ForeColor = Color.FromArgb(17, 17, 17);
        crear.UseVisualStyleBackColor = false;
        crear.Cursor = Cursors.Hand;
        crear.Visible = false;
        crear.Click += AlCrear;
        
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        ClientSize = new Size(460, 590);
        MinimumSize = new Size(440, 520);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Acceso administrativo";
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = false;
        MinimizeBox = false;
        AcceptButton = entrar;
        CancelButton = regresar;
        panel.AutoScroll = true;
        panel.BackColor = Color.White;
        Name = "FormularioAcceso";
        Controls.Add(panel);
        Controls.Add(cabecera);
        cabecera.ResumeLayout(false);
        cabecera.PerformLayout();
        panel.ResumeLayout(false);
        panel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
