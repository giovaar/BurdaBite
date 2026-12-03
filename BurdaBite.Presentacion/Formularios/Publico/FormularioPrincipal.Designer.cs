#nullable enable

namespace BurdaBite.Formularios.Publico;

partial class FormularioPrincipal
{
    private Panel contenido = null!;
    private FlowLayoutPanel barra = null!;
    private Label estado = null!;
    private Button botonInicio = null!;
    private Button botonMenu = null!;
    private Button botonCarrito = null!;
    private Button botonSeguimiento = null!;
    private Button botonAdministrar = null!;
    private Button botonReconectar = null!;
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
        barra = new FlowLayoutPanel();
        estado = new Label();
        botonInicio = new Button();
        botonMenu = new Button();
        botonCarrito = new Button();
        botonSeguimiento = new Button();
        botonAdministrar = new Button();
        botonReconectar = new Button();
        inicio = new FlowLayoutPanel();
        portada = new TableLayoutPanel();
        vistaMenu = new VistaMenu();
        vistaCarrito = new VistaCarrito();
        vistaSeguimiento = new VistaSeguimiento();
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
        conexion = new System.Windows.Forms.Timer(components);
        SuspendLayout();
        barra.SuspendLayout();
        contenido.SuspendLayout();
        inicio.SuspendLayout();
        accionesInicio.SuspendLayout();
        
        contenido.Name = "contenido";
        contenido.Dock = DockStyle.Fill;
        contenido.Padding = new Padding(20);
        contenido.Controls.Add(portada);
        contenido.Controls.Add(vistaMenu);
        contenido.Controls.Add(vistaCarrito);
        contenido.Controls.Add(vistaSeguimiento);
        
        barra.Name = "barra";
        barra.FlowDirection = FlowDirection.LeftToRight;
        barra.WrapContents = false;
        barra.Dock = DockStyle.Top;
        barra.Height = 64;
        barra.Padding = new Padding(16, 10, 8, 6);
        barra.BackColor = Color.FromArgb(17, 17, 17);
        barra.AutoScroll = true;
        barra.Controls.Add(botonInicio);
        barra.Controls.Add(botonMenu);
        barra.Controls.Add(botonCarrito);
        barra.Controls.Add(botonSeguimiento);
        barra.Controls.Add(botonAdministrar);
        barra.Controls.Add(botonReconectar);
        
        estado.Name = "estado";
        estado.Text = "BURDABITES";
        estado.AutoSize = false;
        estado.Dock = DockStyle.Bottom;
        estado.Height = 30;
        estado.Padding = new Padding(12, 5, 0, 0);
        estado.BackColor = Color.FromArgb(17, 17, 17);
        estado.ForeColor = Color.White;
        
        botonInicio.Name = "botonInicio";
        botonInicio.Text = "BURDABITES";
        botonInicio.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        botonInicio.AutoSize = true;
        botonInicio.Size = new Size(125, 36);
        botonInicio.MinimumSize = new Size(45, 40);
        botonInicio.FlatStyle = FlatStyle.Flat;
        botonInicio.FlatAppearance.BorderSize = 0;
        botonInicio.BackColor = Color.FromArgb(212, 175, 55);
        botonInicio.ForeColor = Color.FromArgb(17, 17, 17);
        botonInicio.TextAlign = ContentAlignment.MiddleCenter;
        botonInicio.UseVisualStyleBackColor = false;
        botonInicio.Padding = new Padding(8, 0, 8, 0);
        botonInicio.Cursor = Cursors.Hand;
        botonInicio.Click += AlInicio;
        
        botonMenu.Name = "botonMenu";
        botonMenu.Text = "Menú";
        botonMenu.AutoSize = true;
        botonMenu.Size = new Size(125, 36);
        botonMenu.MinimumSize = new Size(45, 40);
        botonMenu.FlatStyle = FlatStyle.Flat;
        botonMenu.FlatAppearance.BorderSize = 0;
        botonMenu.BackColor = Color.FromArgb(212, 175, 55);
        botonMenu.ForeColor = Color.FromArgb(17, 17, 17);
        botonMenu.TextAlign = ContentAlignment.MiddleCenter;
        botonMenu.UseVisualStyleBackColor = false;
        botonMenu.Padding = new Padding(8, 0, 8, 0);
        botonMenu.Cursor = Cursors.Hand;
        botonMenu.Click += AlMenu;
        
        botonCarrito.Name = "botonCarrito";
        botonCarrito.Text = "Carrito";
        botonCarrito.AutoSize = true;
        botonCarrito.Size = new Size(125, 36);
        botonCarrito.MinimumSize = new Size(45, 40);
        botonCarrito.FlatStyle = FlatStyle.Flat;
        botonCarrito.FlatAppearance.BorderSize = 0;
        botonCarrito.BackColor = Color.FromArgb(212, 175, 55);
        botonCarrito.ForeColor = Color.FromArgb(17, 17, 17);
        botonCarrito.TextAlign = ContentAlignment.MiddleCenter;
        botonCarrito.UseVisualStyleBackColor = false;
        botonCarrito.Padding = new Padding(8, 0, 8, 0);
        botonCarrito.Cursor = Cursors.Hand;
        botonCarrito.Click += AlCarrito;
        
        botonSeguimiento.Name = "botonSeguimiento";
        botonSeguimiento.Text = "Seguimiento";
        botonSeguimiento.AutoSize = true;
        botonSeguimiento.Size = new Size(125, 36);
        botonSeguimiento.MinimumSize = new Size(45, 40);
        botonSeguimiento.FlatStyle = FlatStyle.Flat;
        botonSeguimiento.FlatAppearance.BorderSize = 0;
        botonSeguimiento.BackColor = Color.FromArgb(212, 175, 55);
        botonSeguimiento.ForeColor = Color.FromArgb(17, 17, 17);
        botonSeguimiento.TextAlign = ContentAlignment.MiddleCenter;
        botonSeguimiento.UseVisualStyleBackColor = false;
        botonSeguimiento.Padding = new Padding(8, 0, 8, 0);
        botonSeguimiento.Cursor = Cursors.Hand;
        botonSeguimiento.Click += AlSeguimiento;
        
        botonAdministrar.Name = "botonAdministrar";
        botonAdministrar.Text = "Administración";
        botonAdministrar.AutoSize = true;
        botonAdministrar.Size = new Size(125, 36);
        botonAdministrar.MinimumSize = new Size(45, 40);
        botonAdministrar.FlatStyle = FlatStyle.Flat;
        botonAdministrar.FlatAppearance.BorderSize = 0;
        botonAdministrar.BackColor = Color.FromArgb(212, 175, 55);
        botonAdministrar.ForeColor = Color.FromArgb(17, 17, 17);
        botonAdministrar.TextAlign = ContentAlignment.MiddleCenter;
        botonAdministrar.UseVisualStyleBackColor = false;
        botonAdministrar.Padding = new Padding(8, 0, 8, 0);
        botonAdministrar.Cursor = Cursors.Hand;
        botonAdministrar.Click += AlAdministrar;
        
        botonReconectar.Name = "botonReconectar";
        botonReconectar.Text = "Reconectar";
        botonReconectar.AutoSize = true;
        botonReconectar.Size = new Size(125, 36);
        botonReconectar.MinimumSize = new Size(45, 40);
        botonReconectar.FlatStyle = FlatStyle.Flat;
        botonReconectar.FlatAppearance.BorderSize = 0;
        botonReconectar.BackColor = Color.FromArgb(212, 175, 55);
        botonReconectar.ForeColor = Color.FromArgb(17, 17, 17);
        botonReconectar.TextAlign = ContentAlignment.MiddleCenter;
        botonReconectar.UseVisualStyleBackColor = false;
        botonReconectar.Padding = new Padding(8, 0, 8, 0);
        botonReconectar.Cursor = Cursors.Hand;
        botonReconectar.Click += AlReconectar;
        
        artePortada = new Panel();
        portada.Name = "portada";
        portada.Dock = DockStyle.Fill;
        portada.ColumnCount = 2;
        portada.RowCount = 1;
        portada.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
        portada.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
        portada.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        portada.Padding = new Padding(16);
        artePortada.Name = "artePortada";
        artePortada.Dock = DockStyle.Fill;
        artePortada.BackColor = Color.FromArgb(17, 17, 17);
        artePortada.AccessibleName = "Logotipo original de BURDABITES y código QR de redes";
        artePortada.Paint += AlPintarPortada;

        inicio.Name = "inicio";
        inicio.FlowDirection = FlowDirection.TopDown;
        inicio.WrapContents = false;
        inicio.Dock = DockStyle.Fill;
        inicio.AutoScroll = true;
        inicio.Controls.Add(tituloInicio);
        inicio.Controls.Add(subtitulo);
        inicio.Controls.Add(descripcionInicio);
        inicio.Controls.Add(accionesInicio);
        inicio.Controls.Add(contacto);
        inicio.Controls.Add(publico);
        inicio.Controls.Add(autores);
        inicio.Controls.Add(identidad);
        inicio.Controls.Add(atajos);
        inicio.AutoScroll = true;
        inicio.BackColor = Color.White;
        inicio.Padding = new Padding(34, 28, 24, 20);

        descripcionInicio.Name = "descripcionInicio";
        descripcionInicio.Text = "Hamburguesas, pepitos y sabores venezolanos. Elige tus favoritos, confirma tu pedido y sigue cada etapa desde aquí.";
        descripcionInicio.AutoSize = true;
        descripcionInicio.MaximumSize = new Size(410, 0);
        descripcionInicio.ForeColor = Color.FromArgb(75, 85, 99);
        descripcionInicio.Margin = new Padding(3, 4, 3, 14);

        accionesInicio.Name = "accionesInicio";
        accionesInicio.AutoSize = true;
        accionesInicio.WrapContents = true;
        accionesInicio.Margin = new Padding(0, 0, 0, 16);
        accionesInicio.Controls.Add(consultarMenu);
        accionesInicio.Controls.Add(realizarPedido);
        portada.Controls.Add(inicio, 0, 0);
        portada.Controls.Add(artePortada, 1, 0);
        
        vistaMenu.Name = "vistaMenu";
        vistaMenu.Dock = DockStyle.Fill;
        vistaMenu.Visible = false;
        
        vistaCarrito.Name = "vistaCarrito";
        vistaCarrito.Dock = DockStyle.Fill;
        vistaCarrito.Visible = false;
        
        vistaSeguimiento.Name = "vistaSeguimiento";
        vistaSeguimiento.Dock = DockStyle.Fill;
        vistaSeguimiento.Visible = false;
        
        tituloInicio.Name = "tituloInicio";
        tituloInicio.Text = "BURDABITES";
        tituloInicio.AutoSize = true;
        tituloInicio.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        tituloInicio.ForeColor = Color.FromArgb(17, 17, 17);
        tituloInicio.Margin = new Padding(0, 0, 0, 2);
        
        subtitulo.Name = "subtitulo";
        subtitulo.Text = "Sabor que se queda.";
        subtitulo.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        subtitulo.AutoSize = true;
        subtitulo.MaximumSize = new Size(410, 0);
        subtitulo.ForeColor = Color.FromArgb(17, 17, 17);
        
        consultarMenu.Name = "consultarMenu";
        consultarMenu.Text = "Consultar menú";
        consultarMenu.AutoSize = true;
        consultarMenu.Size = new Size(125, 36);
        consultarMenu.MinimumSize = new Size(45, 40);
        consultarMenu.FlatStyle = FlatStyle.Flat;
        consultarMenu.FlatAppearance.BorderSize = 0;
        consultarMenu.BackColor = Color.FromArgb(212, 175, 55);
        consultarMenu.ForeColor = Color.FromArgb(17, 17, 17);
        consultarMenu.TextAlign = ContentAlignment.MiddleCenter;
        consultarMenu.UseVisualStyleBackColor = false;
        consultarMenu.Padding = new Padding(8, 0, 8, 0);
        consultarMenu.Cursor = Cursors.Hand;
        consultarMenu.Margin = new Padding(0, 0, 10, 6);
        consultarMenu.Click += AlMenu;
        
        realizarPedido.Name = "realizarPedido";
        realizarPedido.Text = "Seguir mi pedido";
        realizarPedido.AutoSize = true;
        realizarPedido.Size = new Size(125, 36);
        realizarPedido.MinimumSize = new Size(45, 40);
        realizarPedido.FlatStyle = FlatStyle.Flat;
        realizarPedido.FlatAppearance.BorderSize = 0;
        realizarPedido.BackColor = Color.FromArgb(212, 175, 55);
        realizarPedido.ForeColor = Color.FromArgb(17, 17, 17);
        realizarPedido.TextAlign = ContentAlignment.MiddleCenter;
        realizarPedido.UseVisualStyleBackColor = false;
        realizarPedido.Padding = new Padding(8, 0, 8, 0);
        realizarPedido.Cursor = Cursors.Hand;
        realizarPedido.Click += AlSeguimiento;
        
        contacto.Name = "contacto";
        contacto.Text = "Contacto pendiente de configurar";
        contacto.AutoSize = true;
        contacto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        contacto.Margin = new Padding(3, 10, 3, 8);
        
        publico.Name = "publico";
        publico.Text = "Para clientes del restaurante y su equipo de atención y cocina.";
        publico.AutoSize = true;
        publico.MaximumSize = new Size(400, 0);
        
        autores.Name = "autores";
        autores.Text = "Desarrollado por Giovanny, Néstor, David y Luis · UTP";
        autores.AutoSize = true;
        autores.MaximumSize = new Size(400, 0);
        
        identidad.Name = "identidad";
        identidad.Text = "@burdabites · Escanea el QR para nuestras redes";
        identidad.AutoSize = true;
        identidad.ForeColor = Color.FromArgb(75, 85, 99);
        identidad.Margin = new Padding(3, 10, 3, 3);
        
        atajos.Name = "atajos";
        atajos.Text = "Atajos: Ctrl+M menú · Ctrl+K carrito · Ctrl+S seguimiento";
        atajos.AutoSize = true;
        atajos.MaximumSize = new Size(400, 0);
        
        conexion.Interval = 60000;
        conexion.Tick += AlVerificarConexion;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        ClientSize = new Size(1120, 620);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "BURDABITES";
        MinimumSize = new Size(780, 480);
        Name = "FormularioPrincipal";
        Controls.Add(contenido);
        Controls.Add(barra);
        Controls.Add(estado);
        Shown += AlMostrar;
        accionesInicio.ResumeLayout(false);
        accionesInicio.PerformLayout();
        inicio.ResumeLayout(false);
        inicio.PerformLayout();
        contenido.ResumeLayout(false);
        contenido.PerformLayout();
        barra.ResumeLayout(false);
        barra.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
