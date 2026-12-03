#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class FormularioAdministracion
{
    private Panel area = null!;
    private FlowLayoutPanel lateral = null!;
    private Label pie = null!;
    private Panel contenido = null!;
    private Label encabezado = null!;
    private System.Windows.Forms.Timer cocina = null!;
    private Button botonDashboard = null!;
    private Button botonPedidos = null!;
    private Button botonCocina = null!;
    private Button botonProductos = null!;
    private Button botonCategorias = null!;
    private Button botonInventario = null!;
    private Button botonClientes = null!;
    private Button botonPagos = null!;
    private Button botonPromociones = null!;
    private Button botonMetas = null!;
    private Button botonEstadisticas = null!;
    private Button botonInformes = null!;
    private Button botonAlertas = null!;
    private Button botonConfiguracion = null!;
    private Button botonSalir = null!;
    private System.ComponentModel.IContainer? components;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private Label marca = null!;
    private Label comercio = null!;
    private Label analisis = null!;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        area = new Panel();
        lateral = new FlowLayoutPanel();
        pie = new Label();
        contenido = new Panel();
        encabezado = new Label();
        cocina = new System.Windows.Forms.Timer(components);
        botonDashboard = new Button();
        botonPedidos = new Button();
        botonCocina = new Button();
        botonProductos = new Button();
        botonCategorias = new Button();
        botonInventario = new Button();
        botonClientes = new Button();
        botonPagos = new Button();
        botonPromociones = new Button();
        botonMetas = new Button();
        botonEstadisticas = new Button();
        botonInformes = new Button();
        botonAlertas = new Button();
        botonConfiguracion = new Button();
        botonSalir = new Button();
        SuspendLayout();
        area.SuspendLayout();
        lateral.SuspendLayout();
        
        area.Name = "area";
        area.Dock = DockStyle.Fill;
        area.Padding = new Padding(24);
        area.Controls.Add(contenido);
        area.Controls.Add(encabezado);
        
        lateral.Name = "lateral";
        lateral.FlowDirection = FlowDirection.TopDown;
        lateral.WrapContents = false;
        lateral.Dock = DockStyle.Left;
        lateral.Width = 208;
        lateral.AutoScroll = true;
        lateral.BackColor = Color.FromArgb(17, 17, 17);
        lateral.Padding = new Padding(12, 8, 8, 12);
        marca = new Label();
        marca.Name = "marca";
        marca.Text = "BURDABITE";
        marca.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        marca.ForeColor = Color.FromArgb(212, 175, 55);
        marca.AutoSize = true;
        marca.Margin = new Padding(8, 12, 0, 8);
        lateral.Controls.Add(marca);
        lateral.Controls.Add(botonDashboard);
        lateral.Controls.Add(botonPedidos);
        lateral.Controls.Add(botonCocina);
        comercio = new Label();
        comercio.Name = "comercio";
        comercio.Text = "GESTIÓN COMERCIAL";
        comercio.ForeColor = Color.Gainsboro;
        comercio.AutoSize = true;
        comercio.Margin = new Padding(8, 12, 0, 4);
        lateral.Controls.Add(comercio);
        lateral.Controls.Add(botonProductos);
        lateral.Controls.Add(botonCategorias);
        lateral.Controls.Add(botonInventario);
        lateral.Controls.Add(botonClientes);
        lateral.Controls.Add(botonPagos);
        lateral.Controls.Add(botonPromociones);
        analisis = new Label();
        analisis.Name = "analisis";
        analisis.Text = "RESULTADOS";
        analisis.ForeColor = Color.Gainsboro;
        analisis.AutoSize = true;
        analisis.Margin = new Padding(8, 12, 0, 4);
        lateral.Controls.Add(analisis);
        lateral.Controls.Add(botonMetas);
        lateral.Controls.Add(botonEstadisticas);
        lateral.Controls.Add(botonInformes);
        lateral.Controls.Add(botonAlertas);
        lateral.Controls.Add(botonConfiguracion);
        lateral.Controls.Add(botonSalir);
        
        pie.Name = "pie";
        pie.Text = "  Administración · Demostración local";
        pie.AutoSize = false;
        pie.Dock = DockStyle.Bottom;
        pie.Height = 28;
        pie.BackColor = Color.FromArgb(17, 17, 17);
        pie.ForeColor = Color.White;
        
        contenido.Name = "contenido";
        contenido.Dock = DockStyle.Fill;
        
        
        encabezado.Name = "encabezado";
        encabezado.Text = "Inicio";
        encabezado.Padding = new Padding(0, 0, 0, 12);
        encabezado.AutoSize = true;
        encabezado.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        encabezado.ForeColor = Color.FromArgb(17, 17, 17);
        encabezado.Dock = DockStyle.Top;
        
        cocina.Interval = 15000;
        cocina.Tick += AlActualizarCocina;
        
        botonDashboard.Name = "botonDashboard";
        botonDashboard.Text = "Inicio";
        botonDashboard.AutoSize = false;
        botonDashboard.Size = new Size(176, 40);
        botonDashboard.MinimumSize = new Size(45, 40);
        botonDashboard.FlatStyle = FlatStyle.Flat;
        botonDashboard.FlatAppearance.BorderSize = 0;
        botonDashboard.BackColor = Color.FromArgb(17, 17, 17);
        botonDashboard.ForeColor = Color.White;
        botonDashboard.TextAlign = ContentAlignment.MiddleLeft;
        botonDashboard.UseVisualStyleBackColor = false;
        botonDashboard.Padding = new Padding(32, 0, 4, 0);
        botonDashboard.Cursor = Cursors.Hand;
        botonDashboard.Click += AlDashboard;
        
        botonPedidos.Name = "botonPedidos";
        botonPedidos.Text = "Pedidos";
        botonPedidos.AutoSize = false;
        botonPedidos.Size = new Size(176, 40);
        botonPedidos.MinimumSize = new Size(45, 40);
        botonPedidos.FlatStyle = FlatStyle.Flat;
        botonPedidos.FlatAppearance.BorderSize = 0;
        botonPedidos.BackColor = Color.FromArgb(17, 17, 17);
        botonPedidos.ForeColor = Color.White;
        botonPedidos.TextAlign = ContentAlignment.MiddleLeft;
        botonPedidos.UseVisualStyleBackColor = false;
        botonPedidos.Padding = new Padding(32, 0, 4, 0);
        botonPedidos.Cursor = Cursors.Hand;
        botonPedidos.Click += AlPedidos;
        
        botonCocina.Name = "botonCocina";
        botonCocina.Text = "Cocina";
        botonCocina.AutoSize = false;
        botonCocina.Size = new Size(176, 40);
        botonCocina.MinimumSize = new Size(45, 40);
        botonCocina.FlatStyle = FlatStyle.Flat;
        botonCocina.FlatAppearance.BorderSize = 0;
        botonCocina.BackColor = Color.FromArgb(17, 17, 17);
        botonCocina.ForeColor = Color.White;
        botonCocina.TextAlign = ContentAlignment.MiddleLeft;
        botonCocina.UseVisualStyleBackColor = false;
        botonCocina.Padding = new Padding(32, 0, 4, 0);
        botonCocina.Cursor = Cursors.Hand;
        botonCocina.Click += AlCocina;
        
        botonProductos.Name = "botonProductos";
        botonProductos.Text = "Productos";
        botonProductos.AutoSize = false;
        botonProductos.Size = new Size(176, 40);
        botonProductos.MinimumSize = new Size(45, 40);
        botonProductos.FlatStyle = FlatStyle.Flat;
        botonProductos.FlatAppearance.BorderSize = 0;
        botonProductos.BackColor = Color.FromArgb(17, 17, 17);
        botonProductos.ForeColor = Color.White;
        botonProductos.TextAlign = ContentAlignment.MiddleLeft;
        botonProductos.UseVisualStyleBackColor = false;
        botonProductos.Padding = new Padding(32, 0, 4, 0);
        botonProductos.Cursor = Cursors.Hand;
        botonProductos.Click += AlProductos;
        
        botonCategorias.Name = "botonCategorias";
        botonCategorias.Text = "Categorías";
        botonCategorias.AutoSize = false;
        botonCategorias.Size = new Size(176, 40);
        botonCategorias.MinimumSize = new Size(45, 40);
        botonCategorias.FlatStyle = FlatStyle.Flat;
        botonCategorias.FlatAppearance.BorderSize = 0;
        botonCategorias.BackColor = Color.FromArgb(17, 17, 17);
        botonCategorias.ForeColor = Color.White;
        botonCategorias.TextAlign = ContentAlignment.MiddleLeft;
        botonCategorias.UseVisualStyleBackColor = false;
        botonCategorias.Padding = new Padding(32, 0, 4, 0);
        botonCategorias.Cursor = Cursors.Hand;
        botonCategorias.Click += AlCategorias;
        
        botonInventario.Name = "botonInventario";
        botonInventario.Text = "Inventario";
        botonInventario.AutoSize = false;
        botonInventario.Size = new Size(176, 40);
        botonInventario.MinimumSize = new Size(45, 40);
        botonInventario.FlatStyle = FlatStyle.Flat;
        botonInventario.FlatAppearance.BorderSize = 0;
        botonInventario.BackColor = Color.FromArgb(17, 17, 17);
        botonInventario.ForeColor = Color.White;
        botonInventario.TextAlign = ContentAlignment.MiddleLeft;
        botonInventario.UseVisualStyleBackColor = false;
        botonInventario.Padding = new Padding(32, 0, 4, 0);
        botonInventario.Cursor = Cursors.Hand;
        botonInventario.Click += AlInventario;
        
        botonClientes.Name = "botonClientes";
        botonClientes.Text = "Clientes";
        botonClientes.AutoSize = false;
        botonClientes.Size = new Size(176, 40);
        botonClientes.MinimumSize = new Size(45, 40);
        botonClientes.FlatStyle = FlatStyle.Flat;
        botonClientes.FlatAppearance.BorderSize = 0;
        botonClientes.BackColor = Color.FromArgb(17, 17, 17);
        botonClientes.ForeColor = Color.White;
        botonClientes.TextAlign = ContentAlignment.MiddleLeft;
        botonClientes.UseVisualStyleBackColor = false;
        botonClientes.Padding = new Padding(32, 0, 4, 0);
        botonClientes.Cursor = Cursors.Hand;
        botonClientes.Click += AlClientes;
        
        botonPagos.Name = "botonPagos";
        botonPagos.Text = "Pagos";
        botonPagos.AutoSize = false;
        botonPagos.Size = new Size(176, 40);
        botonPagos.MinimumSize = new Size(45, 40);
        botonPagos.FlatStyle = FlatStyle.Flat;
        botonPagos.FlatAppearance.BorderSize = 0;
        botonPagos.BackColor = Color.FromArgb(17, 17, 17);
        botonPagos.ForeColor = Color.White;
        botonPagos.TextAlign = ContentAlignment.MiddleLeft;
        botonPagos.UseVisualStyleBackColor = false;
        botonPagos.Padding = new Padding(32, 0, 4, 0);
        botonPagos.Cursor = Cursors.Hand;
        botonPagos.Click += AlPagos;
        
        botonPromociones.Name = "botonPromociones";
        botonPromociones.Text = "Promociones";
        botonPromociones.AutoSize = false;
        botonPromociones.Size = new Size(176, 40);
        botonPromociones.MinimumSize = new Size(45, 40);
        botonPromociones.FlatStyle = FlatStyle.Flat;
        botonPromociones.FlatAppearance.BorderSize = 0;
        botonPromociones.BackColor = Color.FromArgb(17, 17, 17);
        botonPromociones.ForeColor = Color.White;
        botonPromociones.TextAlign = ContentAlignment.MiddleLeft;
        botonPromociones.UseVisualStyleBackColor = false;
        botonPromociones.Padding = new Padding(32, 0, 4, 0);
        botonPromociones.Cursor = Cursors.Hand;
        botonPromociones.Click += AlPromociones;
        
        botonMetas.Name = "botonMetas";
        botonMetas.Text = "Metas comerciales";
        botonMetas.AutoSize = false;
        botonMetas.Size = new Size(176, 40);
        botonMetas.MinimumSize = new Size(45, 40);
        botonMetas.FlatStyle = FlatStyle.Flat;
        botonMetas.FlatAppearance.BorderSize = 0;
        botonMetas.BackColor = Color.FromArgb(17, 17, 17);
        botonMetas.ForeColor = Color.White;
        botonMetas.TextAlign = ContentAlignment.MiddleLeft;
        botonMetas.UseVisualStyleBackColor = false;
        botonMetas.Padding = new Padding(32, 0, 4, 0);
        botonMetas.Cursor = Cursors.Hand;
        botonMetas.Click += AlMetas;
        
        botonEstadisticas.Name = "botonEstadisticas";
        botonEstadisticas.Text = "Estadísticas";
        botonEstadisticas.AutoSize = false;
        botonEstadisticas.Size = new Size(176, 40);
        botonEstadisticas.MinimumSize = new Size(45, 40);
        botonEstadisticas.FlatStyle = FlatStyle.Flat;
        botonEstadisticas.FlatAppearance.BorderSize = 0;
        botonEstadisticas.BackColor = Color.FromArgb(17, 17, 17);
        botonEstadisticas.ForeColor = Color.White;
        botonEstadisticas.TextAlign = ContentAlignment.MiddleLeft;
        botonEstadisticas.UseVisualStyleBackColor = false;
        botonEstadisticas.Padding = new Padding(32, 0, 4, 0);
        botonEstadisticas.Cursor = Cursors.Hand;
        botonEstadisticas.Click += AlEstadisticas;
        
        botonInformes.Name = "botonInformes";
        botonInformes.Text = "Informes";
        botonInformes.AutoSize = false;
        botonInformes.Size = new Size(176, 40);
        botonInformes.MinimumSize = new Size(45, 40);
        botonInformes.FlatStyle = FlatStyle.Flat;
        botonInformes.FlatAppearance.BorderSize = 0;
        botonInformes.BackColor = Color.FromArgb(17, 17, 17);
        botonInformes.ForeColor = Color.White;
        botonInformes.TextAlign = ContentAlignment.MiddleLeft;
        botonInformes.UseVisualStyleBackColor = false;
        botonInformes.Padding = new Padding(32, 0, 4, 0);
        botonInformes.Cursor = Cursors.Hand;
        botonInformes.Click += AlInformes;
        
        botonAlertas.Name = "botonAlertas";
        botonAlertas.Text = "Alertas";
        botonAlertas.AutoSize = false;
        botonAlertas.Size = new Size(176, 40);
        botonAlertas.MinimumSize = new Size(45, 40);
        botonAlertas.FlatStyle = FlatStyle.Flat;
        botonAlertas.FlatAppearance.BorderSize = 0;
        botonAlertas.BackColor = Color.FromArgb(17, 17, 17);
        botonAlertas.ForeColor = Color.White;
        botonAlertas.TextAlign = ContentAlignment.MiddleLeft;
        botonAlertas.UseVisualStyleBackColor = false;
        botonAlertas.Padding = new Padding(32, 0, 4, 0);
        botonAlertas.Cursor = Cursors.Hand;
        botonAlertas.Click += AlAlertas;
        
        botonConfiguracion.Name = "botonConfiguracion";
        botonConfiguracion.Text = "Configuración";
        botonConfiguracion.AutoSize = false;
        botonConfiguracion.Size = new Size(176, 40);
        botonConfiguracion.MinimumSize = new Size(45, 40);
        botonConfiguracion.FlatStyle = FlatStyle.Flat;
        botonConfiguracion.FlatAppearance.BorderSize = 0;
        botonConfiguracion.BackColor = Color.FromArgb(17, 17, 17);
        botonConfiguracion.ForeColor = Color.White;
        botonConfiguracion.TextAlign = ContentAlignment.MiddleLeft;
        botonConfiguracion.UseVisualStyleBackColor = false;
        botonConfiguracion.Padding = new Padding(32, 0, 4, 0);
        botonConfiguracion.Cursor = Cursors.Hand;
        botonConfiguracion.Click += AlConfiguracion;
        
        botonSalir.Name = "botonSalir";
        botonSalir.Text = "Cerrar sesión";
        botonSalir.AutoSize = false;
        botonSalir.Size = new Size(176, 40);
        botonSalir.MinimumSize = new Size(45, 40);
        botonSalir.FlatStyle = FlatStyle.Flat;
        botonSalir.FlatAppearance.BorderSize = 0;
        botonSalir.BackColor = Color.FromArgb(17, 17, 17);
        botonSalir.ForeColor = Color.White;
        botonSalir.TextAlign = ContentAlignment.MiddleLeft;
        botonSalir.UseVisualStyleBackColor = false;
        botonSalir.Padding = new Padding(32, 0, 4, 0);
        botonSalir.Margin = new Padding(0, 16, 0, 4);
        botonSalir.Cursor = Cursors.Hand;
        botonSalir.Click += AlSalir;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        ClientSize = new Size(1180, 720);
        StartPosition = FormStartPosition.CenterParent;
        Text = "BURDABITES | Administración";
        MinimumSize = new Size(780, 480);
        Name = "FormularioAdministracion";
        Controls.Add(area);
        Controls.Add(lateral);
        Controls.Add(pie);
        Shown += AlMostrar;
        lateral.ResumeLayout(false);
        lateral.PerformLayout();
        area.ResumeLayout(false);
        area.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
