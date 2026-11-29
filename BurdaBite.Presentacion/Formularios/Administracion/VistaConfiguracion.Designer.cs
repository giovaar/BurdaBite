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
    internal Button auditoria = null!;

    private void InitializeComponent()
    {
        panel = new FlowLayoutPanel();
        origen = new Label();
        contacto = new Label();
        intervalo = new Label();
        aclaracion = new Label();
        cargar = new Button();
        auditoria = new Button();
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
        panel.Controls.Add(cargar);
        panel.Controls.Add(auditoria);

        auditoria.Name = "auditoria";
        auditoria.Text = "Consultar auditoría";
        auditoria.AutoSize = true;
        auditoria.MinimumSize = new Size(150, 36);
        auditoria.BackColor = Color.FromArgb(255, 183, 3);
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
        aclaracion.Text = "El contacto y el intervalo se configuran antes de iniciar la aplicación.";
        aclaracion.AutoSize = true;
        
        cargar.Name = "cargar";
        cargar.Text = "Cargar escenario académico";
        cargar.AutoSize = true;
        cargar.Size = new Size(125, 36);
        cargar.MinimumSize = new Size(45, 36);
        cargar.FlatStyle = FlatStyle.Flat;
        cargar.FlatAppearance.BorderSize = 0;
        cargar.BackColor = Color.FromArgb(255, 183, 3);
        cargar.ForeColor = Color.FromArgb(23, 23, 23);
        cargar.TextAlign = ContentAlignment.MiddleCenter;
        cargar.UseVisualStyleBackColor = false;
        cargar.Padding = new Padding(8, 0, 8, 0);
        cargar.Cursor = Cursors.Hand;
        cargar.Click += AlCargar;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(255, 248, 239);
        Size = new Size(930, 550);
        Name = "VistaConfiguracion";
        Controls.Add(panel);
        panel.ResumeLayout(false);
        panel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
