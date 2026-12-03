#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class VistaConfiguracion
{
    private FlowLayoutPanel panel = null!;
    internal Label origen = null!;
    internal Label contacto = null!;
    internal Label intervalo = null!;
    private Label aclaracion = null!;
    internal Button cargar = null!;
    internal Button cargarClientes = null!;
    internal Button auditoria = null!;
    internal TextBox entradaContacto = null!;
    internal NumericUpDown actualizacion = null!;
    internal NumericUpDown demora = null!;
    internal Button guardar = null!;
    private Label etiquetaContacto = null!;
    private Label etiquetaActualizacion = null!;
    private Label etiquetaDemora = null!;

    private void InitializeComponent()
    {
        panel = new FlowLayoutPanel();
        origen = new Label();
        contacto = new Label();
        intervalo = new Label();
        aclaracion = new Label();
        cargar = new Button();
        cargarClientes = new Button();
        auditoria = new Button();
        entradaContacto = new TextBox();
        actualizacion = new NumericUpDown();
        demora = new NumericUpDown();
        guardar = new Button();
        etiquetaContacto = new Label();
        etiquetaActualizacion = new Label();
        etiquetaDemora = new Label();
        SuspendLayout();
        panel.SuspendLayout();
        
        panel.Name = "panel";
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;
        panel.Dock = DockStyle.Fill;
        panel.AutoScroll = true;
        panel.Controls.Add(origen);
        panel.Controls.Add(contacto);
        panel.Controls.Add(intervalo);
        panel.Controls.Add(aclaracion);
        panel.Controls.Add(etiquetaContacto);
        panel.Controls.Add(entradaContacto);
        panel.Controls.Add(etiquetaActualizacion);
        panel.Controls.Add(actualizacion);
        panel.Controls.Add(etiquetaDemora);
        panel.Controls.Add(demora);
        panel.Controls.Add(guardar);
        panel.Controls.Add(cargar);
        panel.Controls.Add(cargarClientes);
        panel.Controls.Add(auditoria);

        auditoria.Name = "auditoria";
        auditoria.Text = "Consultar auditoría";
        auditoria.AutoSize = true;
        auditoria.MinimumSize = new Size(150, 36);
        auditoria.BackColor = Color.FromArgb(212, 175, 55);
        auditoria.FlatStyle = FlatStyle.Flat;
        
        origen.Name = "origen";
        origen.Text = "Origen actual: demostración local.";
        origen.AutoSize = true;
        
        contacto.Name = "contacto";
        contacto.Text = "Contacto: Pendiente de configurar";
        contacto.AutoSize = true;
        
        intervalo.Name = "intervalo";
        intervalo.Text = "Actualización de cocina: 15 segundos.";
        intervalo.AutoSize = true;
        
        aclaracion.Name = "aclaracion";
        aclaracion.Text = "Guarda los ajustes de esta estación. El contacto se muestra en Inicio y en las facturas.";
        aclaracion.AutoSize = true;

        etiquetaContacto.Text = "Contacto del restaurante";
        etiquetaContacto.AutoSize = true;
        entradaContacto.Name = "entradaContacto";
        entradaContacto.Width = 420;
        entradaContacto.Height = 54;
        entradaContacto.Multiline = true;
        entradaContacto.MaxLength = 250;
        entradaContacto.AccessibleName = "Contacto del restaurante";
        etiquetaActualizacion.Text = "Actualizar cocina cada (segundos)";
        etiquetaActualizacion.AutoSize = true;
        actualizacion.Name = "actualizacion";
        actualizacion.Minimum = 5;
        actualizacion.Maximum = 300;
        actualizacion.Value = 15;
        actualizacion.Width = 160;
        actualizacion.AccessibleName = "Intervalo de cocina en segundos";
        etiquetaDemora.Text = "Marcar pedido demorado después de (minutos)";
        etiquetaDemora.AutoSize = true;
        demora.Name = "demora";
        demora.Minimum = 5;
        demora.Maximum = 240;
        demora.Value = 30;
        demora.Width = 160;
        demora.AccessibleName = "Umbral de demora en minutos";
        guardar.Name = "guardar";
        guardar.Text = "Guardar configuración";
        guardar.AutoSize = true;
        guardar.MinimumSize = new Size(200, 40);
        
        cargar.Name = "cargar";
        cargar.Text = "Cargar escenario académico";
        cargar.AutoSize = true;
        cargar.Size = new Size(125, 36);
        cargar.MinimumSize = new Size(45, 36);
        cargar.FlatStyle = FlatStyle.Flat;
        cargar.FlatAppearance.BorderSize = 0;
        cargar.BackColor = Color.FromArgb(212, 175, 55);
        cargar.ForeColor = Color.FromArgb(17, 17, 17);
        cargar.TextAlign = ContentAlignment.MiddleCenter;
        cargar.UseVisualStyleBackColor = false;
        cargar.Padding = new Padding(8, 0, 8, 0);
        cargar.Cursor = Cursors.Hand;
        cargar.Click += AlCargar;

        cargarClientes.Name = "cargarClientes";
        cargarClientes.Text = "Cargar 10 clientes y 20 pedidos";
        cargarClientes.AutoSize = true;
        cargarClientes.MinimumSize = new Size(240, 36);
        cargarClientes.FlatStyle = FlatStyle.Flat;
        cargarClientes.BackColor = Color.FromArgb(212, 175, 55);
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(930, 550);
        Name = "VistaConfiguracion";
        Controls.Add(panel);
        panel.ResumeLayout(false);
        panel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
