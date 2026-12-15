#nullable enable

namespace BurdaBite.Formularios.Publico;

partial class FormularioPrincipal
{
    private Panel contenido = null!;
    private FlowLayoutPanel barra = null!;
    private Label estado = null!;
    private Panel pieConexion = null!;
    private Button configurarConexion = null!;
    private Button botonInicio = null!;
    private PictureBox logoNavegacion = null!;
    private Label nombreNavegacion = null!;
    private Button botonMenu = null!;
    private Button botonCarrito = null!;
    private Button botonSeguimiento = null!;
    private Button botonAdministrar = null!;



    private FlowLayoutPanel inicio = null!;
    private VistaMenu vistaMenu = null!;
    private VistaCarrito vistaCarrito = null!;
    private VistaSeguimiento vistaSeguimiento = null!;
    private Label tituloInicio = null!;
    private Label subtitulo = null!;
    private Label descripcionInicio = null!;
    private FlowLayoutPanel accionesInicio = null!;
    private Button consultarMenu = null!;
    private Button realizarPedido = null!;
    private Label contacto = null!;
    private Label publico = null!;
    private Label autores = null!;
    private Label identidad = null!;
    private Label atajos = null!;
    private System.Windows.Forms.Timer conexion = null!;
    private System.ComponentModel.IContainer? components;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private TableLayoutPanel portada = null!;
    private Panel artePortada = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        contenido = new Panel();
        portada = new TableLayoutPanel();
        vistaMenu = new VistaMenu();
        vistaCarrito = new VistaCarrito();
        vistaSeguimiento = new VistaSeguimiento();
        inicio = new FlowLayoutPanel();
        tituloInicio = new Label();
        subtitulo = new Label();
        descripcionInicio = new Label();
        accionesInicio = new FlowLayoutPanel();
        consultarMenu = new Button();
        realizarPedido = new Button();
        contacto = new Label();
        publico = new Label();
        autores = new Label();
        identidad = new Label();
        atajos = new Label();
        artePortada = new Panel();
        barra = new FlowLayoutPanel();
        botonInicio = new Button();
        logoNavegacion = new PictureBox();
        nombreNavegacion = new Label();
        botonMenu = new Button();
        botonCarrito = new Button();
        botonSeguimiento = new Button();
        botonAdministrar = new Button();



        estado = new Label();
        pieConexion = new Panel();
        configurarConexion = new Button();
        pieConexion.SuspendLayout();
        conexion = new System.Windows.Forms.Timer(components);
        contenido.SuspendLayout();
        portada.SuspendLayout();
        inicio.SuspendLayout();
        accionesInicio.SuspendLayout();
        barra.SuspendLayout();
        SuspendLayout();
        //
        // contenido
        //
        contenido.Controls.Add(portada);
        contenido.Controls.Add(vistaMenu);
        contenido.Controls.Add(vistaCarrito);
        contenido.Controls.Add(vistaSeguimiento);
        contenido.Dock = DockStyle.Fill;

        vistaMenu.Dock = DockStyle.Fill;
        vistaMenu.Visible = false;
        vistaCarrito.Dock = DockStyle.Fill;
        vistaCarrito.Visible = false;
        vistaSeguimiento.Dock = DockStyle.Fill;
        vistaSeguimiento.Visible = false;
        contenido.Location = new Point(0, 64);
        contenido.Name = "contenido";
        contenido.Padding = new Padding(20);
        contenido.Size = new Size(1924, 1089);
        contenido.TabIndex = 0;
        //
        // portada
        //
        portada.ColumnCount = 2;
        portada.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
        portada.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
        portada.Controls.Add(inicio, 0, 0);
        portada.Controls.Add(artePortada, 1, 0);
        portada.Dock = DockStyle.Fill;
        portada.Location = new Point(20, 20);
        portada.Name = "portada";
        portada.Padding = new Padding(14);
        portada.RowCount = 1;
        portada.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        portada.Size = new Size(1884, 1049);
        portada.TabIndex = 0;
        //
        // inicio
        //
        inicio.AutoScroll = true;
        inicio.BackColor = Color.FromArgb(247, 243, 234);
        inicio.Controls.Add(tituloInicio);
        inicio.Controls.Add(subtitulo);
        inicio.Controls.Add(descripcionInicio);
        inicio.Controls.Add(accionesInicio);
        inicio.Controls.Add(contacto);
        inicio.Controls.Add(autores);
        inicio.Controls.Add(atajos);
        inicio.Dock = DockStyle.Fill;
        inicio.FlowDirection = FlowDirection.TopDown;
        inicio.Location = new Point(19, 19);
        inicio.Name = "inicio";
        inicio.Padding = new Padding(24, 26, 22, 18);
        inicio.Size = new Size(1049, 1011);
        inicio.TabIndex = 0;
        inicio.WrapContents = false;
        //
        // tituloInicio
        //
        tituloInicio.AutoSize = true;
        tituloInicio.Font = new Font("Segoe UI", 37F, FontStyle.Bold);
        tituloInicio.ForeColor = Color.FromArgb(17, 17, 17);
        tituloInicio.Location = new Point(34, 28);
        tituloInicio.Margin = new Padding(0, 0, 0, 2);
        tituloInicio.Name = "tituloInicio";
        tituloInicio.Size = new Size(531, 106);
        tituloInicio.TabIndex = 0;
        tituloInicio.Text = "Sabor que\nse queda.";
        //
        // subtitulo
        //
        subtitulo.AutoSize = true;
        subtitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        subtitulo.ForeColor = Color.FromArgb(17, 17, 17);
        subtitulo.Location = new Point(37, 136);
        subtitulo.MaximumSize = new Size(410, 0);
        subtitulo.Name = "subtitulo";
        subtitulo.Size = new Size(318, 124);
        subtitulo.TabIndex = 1;
        subtitulo.Text = "La cocina venezolana de BurdaBite";
        //
        // descripcionInicio
        //
        descripcionInicio.AutoSize = true;
        descripcionInicio.ForeColor = Color.FromArgb(75, 85, 99);
        descripcionInicio.Location = new Point(37, 264);
        descripcionInicio.Margin = new Padding(3, 4, 3, 14);
        descripcionInicio.MaximumSize = new Size(410, 0);
        descripcionInicio.Name = "descripcionInicio";
        descripcionInicio.Size = new Size(387, 148);
        descripcionInicio.TabIndex = 2;
        descripcionInicio.Text = "Hamburguesas, pepitos y sabores venezolanos. Elige tus favoritos, confirma tu pedido y sigue cada etapa desde aquí.";
        //
        // accionesInicio
        //
        accionesInicio.AutoSize = true;
        accionesInicio.Controls.Add(consultarMenu);
        accionesInicio.Controls.Add(realizarPedido);
        accionesInicio.Location = new Point(34, 426);
        accionesInicio.Margin = new Padding(0, 0, 0, 16);
        accionesInicio.Name = "accionesInicio";
        accionesInicio.Size = new Size(493, 53);
        accionesInicio.TabIndex = 3;
        //
        // consultarMenu
        //
        consultarMenu.AutoSize = true;
        consultarMenu.BackColor = Color.FromArgb(212, 175, 55);
        consultarMenu.Cursor = Cursors.Hand;
        consultarMenu.FlatAppearance.BorderSize = 0;
        consultarMenu.FlatStyle = FlatStyle.Flat;
        consultarMenu.ForeColor = Color.FromArgb(17, 17, 17);
        consultarMenu.Location = new Point(0, 0);
        consultarMenu.Margin = new Padding(0, 0, 10, 6);
        consultarMenu.MinimumSize = new Size(45, 40);
        consultarMenu.Name = "consultarMenu";
        consultarMenu.Padding = new Padding(8, 0, 8, 0);
        consultarMenu.Size = new Size(230, 47);
        consultarMenu.TabIndex = 0;
        consultarMenu.Text = "Consultar menú";
        consultarMenu.UseVisualStyleBackColor = false;
        consultarMenu.Click += AlMenu;
        //
        // realizarPedido
        //
        realizarPedido.AutoSize = true;
        realizarPedido.BackColor = Color.FromArgb(247, 243, 234);
        realizarPedido.Cursor = Cursors.Hand;
        realizarPedido.FlatAppearance.BorderSize = 1;
        realizarPedido.FlatAppearance.BorderColor = Color.FromArgb(212, 173, 54);
        realizarPedido.FlatStyle = FlatStyle.Flat;
        realizarPedido.ForeColor = Color.FromArgb(17, 17, 17);
        realizarPedido.Location = new Point(243, 3);
        realizarPedido.MinimumSize = new Size(45, 40);
        realizarPedido.Name = "realizarPedido";
        realizarPedido.Padding = new Padding(8, 0, 8, 0);
        realizarPedido.Size = new Size(247, 47);
        realizarPedido.TabIndex = 1;
        realizarPedido.Text = "Seguir mi pedido";
        realizarPedido.UseVisualStyleBackColor = false;
        realizarPedido.Click += AlSeguimiento;
        //
        // contacto
        //
        contacto.AutoSize = true;
        contacto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        contacto.Location = new Point(37, 505);
        contacto.Margin = new Padding(3, 10, 3, 8);
        contacto.Name = "contacto";
        contacto.Size = new Size(451, 37);
        contacto.TabIndex = 4;
        contacto.Text = "Contacto pendiente de configurar";
        //
        // publico
        //
        publico.AutoSize = true;
        publico.Location = new Point(37, 550);
        publico.MaximumSize = new Size(400, 0);
        publico.Name = "publico";
        publico.Size = new Size(389, 74);
        publico.TabIndex = 5;
        publico.Text = "Para clientes del restaurante y su equipo de atención y cocina.";
        //
        // autores
        //
        autores.AutoSize = true;
        autores.Location = new Point(37, 624);
        autores.MaximumSize = new Size(400, 0);
        autores.Name = "autores";
        autores.Size = new Size(349, 74);
        autores.TabIndex = 6;
        autores.Text = "Desarrollado por Giovanny, Néstor, David y Luis · UTP";
        //
        // identidad
        //
        identidad.AutoSize = true;
        identidad.ForeColor = Color.FromArgb(75, 85, 99);
        identidad.Location = new Point(37, 708);
        identidad.Margin = new Padding(3, 10, 3, 3);
        identidad.Name = "identidad";
        identidad.Size = new Size(591, 37);
        identidad.TabIndex = 7;
        identidad.Text = "@burdabites · Escanea el QR para nuestras redes";
        //
        // atajos
        //
        atajos.AutoSize = true;
        atajos.Location = new Point(37, 748);
        atajos.MaximumSize = new Size(400, 0);
        atajos.Name = "atajos";
        atajos.Size = new Size(365, 74);
        atajos.TabIndex = 8;
        atajos.Text = "Atajos: Ctrl+M menú · Ctrl+K carrito · Ctrl+S seguimiento";
        //
        // artePortada
        //
        artePortada.AccessibleName = "Fotografía de BurdaBurger y código QR de redes";
        artePortada.BackColor = Color.FromArgb(17, 17, 17);
        artePortada.Dock = DockStyle.Fill;
        artePortada.Location = new Point(1074, 19);
        artePortada.Name = "artePortada";
        artePortada.Size = new Size(791, 1011);
        artePortada.TabIndex = 1;
        artePortada.Paint += AlPintarPortada;
        //
        // barra
        //
        barra.AutoScroll = false;
        logoNavegacion.Name = "logoNavegacion";
        logoNavegacion.Size = new Size(54, 42);
        logoNavegacion.SizeMode = PictureBoxSizeMode.Zoom;
        logoNavegacion.Margin = new Padding(0, 2, 8, 2);
        barra.Controls.Add(logoNavegacion);
        nombreNavegacion.Name = "nombreNavegacion";
        nombreNavegacion.Text = "BurdaBite";
        nombreNavegacion.TextAlign = ContentAlignment.MiddleLeft;
        nombreNavegacion.AutoSize = true;
        nombreNavegacion.ForeColor = Color.FromArgb(212, 173, 54);
        nombreNavegacion.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        nombreNavegacion.Margin = new Padding(0, 9, 14, 0);
        barra.Controls.Add(nombreNavegacion);
        barra.BackColor = Color.FromArgb(17, 17, 17);
        barra.Controls.Add(botonInicio);
        barra.Controls.Add(botonMenu);
        barra.Controls.Add(botonSeguimiento);
        barra.Controls.Add(botonCarrito);
        barra.Controls.Add(botonAdministrar);









        barra.Dock = DockStyle.Top;
        barra.Location = new Point(0, 0);
        barra.Name = "barra";
        barra.Padding = new Padding(16, 10, 8, 6);
        barra.Size = new Size(1924, 64);
        barra.TabIndex = 1;
        barra.WrapContents = false;
        //
        // botonInicio
        //
        botonInicio.AutoSize = true;
        botonInicio.BackColor = Color.FromArgb(212, 175, 55);
        botonInicio.Cursor = Cursors.Hand;
        botonInicio.FlatAppearance.BorderSize = 0;
        botonInicio.FlatStyle = FlatStyle.Flat;
        botonInicio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        botonInicio.ForeColor = Color.FromArgb(17, 17, 17);
        botonInicio.Location = new Point(19, 13);
        botonInicio.MinimumSize = new Size(45, 40);
        botonInicio.Name = "botonInicio";
        botonInicio.Padding = new Padding(8, 0, 8, 0);
        botonInicio.Size = new Size(208, 47);
        botonInicio.TabIndex = 0;
        botonInicio.Text = "Inicio";
        botonInicio.UseVisualStyleBackColor = false;
        botonInicio.Click += AlInicio;
        //
        // botonMenu
        //
        botonMenu.AutoSize = true;
        botonMenu.BackColor = Color.FromArgb(212, 175, 55);
        botonMenu.Cursor = Cursors.Hand;
        botonMenu.FlatAppearance.BorderSize = 0;
        botonMenu.FlatStyle = FlatStyle.Flat;
        botonMenu.ForeColor = Color.FromArgb(17, 17, 17);
        botonMenu.Location = new Point(233, 13);
        botonMenu.MinimumSize = new Size(45, 40);
        botonMenu.Name = "botonMenu";
        botonMenu.Padding = new Padding(8, 0, 8, 0);
        botonMenu.Size = new Size(125, 47);
        botonMenu.TabIndex = 1;
        botonMenu.Text = "Menú";
        botonMenu.UseVisualStyleBackColor = false;
        botonMenu.Click += AlMenu;
        //
        // botonCarrito
        //
        botonCarrito.AutoSize = true;
        botonCarrito.BackColor = Color.FromArgb(212, 175, 55);
        botonCarrito.Cursor = Cursors.Hand;
        botonCarrito.FlatAppearance.BorderSize = 0;
        botonCarrito.FlatStyle = FlatStyle.Flat;
        botonCarrito.ForeColor = Color.FromArgb(17, 17, 17);
        botonCarrito.Location = new Point(364, 13);
        botonCarrito.MinimumSize = new Size(45, 40);
        botonCarrito.Name = "botonCarrito";
        botonCarrito.Padding = new Padding(8, 0, 8, 0);
        botonCarrito.Size = new Size(125, 47);
        botonCarrito.TabIndex = 2;
        botonCarrito.Text = "Carrito";
        botonCarrito.UseVisualStyleBackColor = false;
        botonCarrito.Click += AlCarrito;
        //
        // botonSeguimiento
        //
        botonSeguimiento.AutoSize = true;
        botonSeguimiento.BackColor = Color.FromArgb(212, 175, 55);
        botonSeguimiento.Cursor = Cursors.Hand;
        botonSeguimiento.FlatAppearance.BorderSize = 0;
        botonSeguimiento.FlatStyle = FlatStyle.Flat;
        botonSeguimiento.ForeColor = Color.FromArgb(17, 17, 17);
        botonSeguimiento.Location = new Point(495, 13);
        botonSeguimiento.MinimumSize = new Size(45, 40);
        botonSeguimiento.Name = "botonSeguimiento";
        botonSeguimiento.Padding = new Padding(8, 0, 8, 0);
        botonSeguimiento.Size = new Size(193, 47);
        botonSeguimiento.TabIndex = 3;
        botonSeguimiento.Text = "Seguimiento";
        botonSeguimiento.UseVisualStyleBackColor = false;
        botonSeguimiento.Click += AlSeguimiento;
        //
        // botonAdministrar
        //
        botonAdministrar.AutoSize = true;
        botonAdministrar.BackColor = Color.FromArgb(212, 175, 55);
        botonAdministrar.Cursor = Cursors.Hand;
        botonAdministrar.FlatAppearance.BorderSize = 0;
        botonAdministrar.FlatStyle = FlatStyle.Flat;
        botonAdministrar.ForeColor = Color.FromArgb(17, 17, 17);
        botonAdministrar.Location = new Point(694, 13);
        botonAdministrar.MinimumSize = new Size(45, 40);
        botonAdministrar.Name = "botonAdministrar";
        botonAdministrar.Padding = new Padding(8, 0, 8, 0);
        botonAdministrar.Size = new Size(221, 47);
        botonAdministrar.TabIndex = 4;
        botonAdministrar.Text = "Administración";
        botonAdministrar.UseVisualStyleBackColor = false;
        botonAdministrar.Click += AlAdministrar;
        //
        // estado
        //
        estado.BackColor = Color.FromArgb(17, 17, 17);
        estado.Dock = DockStyle.Fill;
        estado.AutoEllipsis = true;
        estado.ForeColor = Color.White;
        estado.Location = new Point(0, 1153);
        estado.Name = "estado";
        estado.Padding = new Padding(12, 5, 0, 0);
        estado.Size = new Size(1924, 30);
        estado.TabIndex = 2;
        estado.Text = "Azure SQL · Pendiente de comprobación";
        pieConexion.BackColor = Color.FromArgb(17, 17, 17);
        pieConexion.Controls.Add(estado);
        pieConexion.Controls.Add(configurarConexion);
        pieConexion.Dock = DockStyle.Bottom;
        pieConexion.Height = 34;
        pieConexion.Name = "pieConexion";
        configurarConexion.Dock = DockStyle.Right;
        configurarConexion.Width = 150;
        configurarConexion.Name = "configurarConexion";
        configurarConexion.Text = "Conexión SQL…";
        configurarConexion.Click += AlConfigurarConexion;
        pieConexion.ResumeLayout(false);
        estado.Cursor = Cursors.Hand;
        estado.Click += AlReintentar;
        //
        // conexion
        //
        conexion.Interval = 60000;
        conexion.Tick += AlVerificarConexion;
        //
        // FormularioPrincipal
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(242, 237, 228);
        ClientSize = new Size(1200, 740);
        Controls.Add(contenido);
        Controls.Add(barra);
        Controls.Add(pieConexion);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(640, 465);
        Name = "FormularioPrincipal";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "BurdaBite";
        Shown += AlMostrar;
        contenido.ResumeLayout(false);
        portada.ResumeLayout(false);
        inicio.ResumeLayout(false);
        inicio.PerformLayout();
        accionesInicio.ResumeLayout(false);
        accionesInicio.PerformLayout();
        barra.ResumeLayout(false);
        barra.PerformLayout();
        ResumeLayout(false);
    }
}
