#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class FormularioDetallePedido
{
    internal TabControl tabs = null!;
    internal FlowLayoutPanel barra = null!;
    internal Label notas = null!;
    internal TabPage lineas = null!;
    internal TabPage historial = null!;
    internal TabPage pagos = null!;
    private Button registrar = null!;
    private Button confirmar = null!;
    private Button anular = null!;
    private Button cerrar = null!;

    private void InitializeComponent()
    {
        tabs = new TabControl();
        barra = new FlowLayoutPanel();
        notas = new Label();
        lineas = new TabPage();
        historial = new TabPage();
        pagos = new TabPage();
        registrar = new Button();
        confirmar = new Button();
        anular = new Button();
        cerrar = new Button();
        SuspendLayout();
        tabs.SuspendLayout();
        barra.SuspendLayout();
        
        tabs.Name = "tabs";
        tabs.Dock = DockStyle.Fill;
        tabs.TabPages.Add(lineas);
        tabs.TabPages.Add(historial);
        tabs.TabPages.Add(pagos);
        
        barra.Name = "barra";
        barra.FlowDirection = FlowDirection.LeftToRight;
        barra.WrapContents = true;
        barra.Dock = DockStyle.Top;
        barra.AutoSize = true;
        barra.Controls.Add(registrar);
        barra.Controls.Add(confirmar);
        barra.Controls.Add(anular);
        barra.Controls.Add(cerrar);
        
        notas.Name = "notas";
        notas.Text = "Resumen del pedido";
        notas.AutoSize = true;
        notas.Dock = DockStyle.Top;
        notas.MaximumSize = new Size(780, 0);
        notas.Padding = new Padding(8, 6, 8, 8);
        
        lineas.Name = "lineas";
        lineas.Text = "Productos";
        lineas.UseVisualStyleBackColor = true;
        
        historial.Name = "historial";
        historial.Text = "Historial";
        historial.UseVisualStyleBackColor = true;
        
        pagos.Name = "pagos";
        pagos.Text = "Pagos";
        pagos.UseVisualStyleBackColor = true;
        
        registrar.Name = "registrar";
        registrar.Text = "Registrar pago";
        registrar.AutoSize = true;
        registrar.Size = new Size(125, 36);
        registrar.MinimumSize = new Size(45, 36);
        registrar.FlatStyle = FlatStyle.Flat;
        registrar.FlatAppearance.BorderSize = 0;
        registrar.BackColor = Color.FromArgb(212, 175, 55);
        registrar.ForeColor = Color.FromArgb(17, 17, 17);
        registrar.TextAlign = ContentAlignment.MiddleCenter;
        registrar.UseVisualStyleBackColor = false;
        registrar.Padding = new Padding(8, 0, 8, 0);
        registrar.Cursor = Cursors.Hand;
        registrar.Click += AlRegistrar;
        
        confirmar.Name = "confirmar";
        confirmar.Text = "Confirmar";
        confirmar.AutoSize = true;
        confirmar.Size = new Size(125, 36);
        confirmar.MinimumSize = new Size(45, 36);
        confirmar.FlatStyle = FlatStyle.Flat;
        confirmar.FlatAppearance.BorderSize = 0;
        confirmar.BackColor = Color.FromArgb(212, 175, 55);
        confirmar.ForeColor = Color.FromArgb(17, 17, 17);
        confirmar.TextAlign = ContentAlignment.MiddleCenter;
        confirmar.UseVisualStyleBackColor = false;
        confirmar.Padding = new Padding(8, 0, 8, 0);
        confirmar.Cursor = Cursors.Hand;
        confirmar.Click += AlConfirmar;
        
        anular.Name = "anular";
        anular.Text = "Anular";
        anular.AutoSize = true;
        anular.Size = new Size(125, 36);
        anular.MinimumSize = new Size(45, 36);
        anular.FlatStyle = FlatStyle.Flat;
        anular.FlatAppearance.BorderSize = 0;
        anular.BackColor = Color.FromArgb(212, 175, 55);
        anular.ForeColor = Color.FromArgb(17, 17, 17);
        anular.TextAlign = ContentAlignment.MiddleCenter;
        anular.UseVisualStyleBackColor = false;
        anular.Padding = new Padding(8, 0, 8, 0);
        anular.Cursor = Cursors.Hand;
        anular.Click += AlAnular;
        
        cerrar.Name = "cerrar";
        cerrar.Text = "Cerrar";
        cerrar.AutoSize = true;
        cerrar.MinimumSize = new Size(90, 36);
        cerrar.FlatStyle = FlatStyle.Flat;
        cerrar.BackColor = Color.White;
        cerrar.DialogResult = DialogResult.Cancel;
        CancelButton = cerrar;

        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        ClientSize = new Size(820, 480);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Detalle de pedido";
        MinimumSize = new Size(650, 400);
        Name = "FormularioDetallePedido";
        Controls.Add(tabs);
        Controls.Add(barra);
        Controls.Add(notas);
        barra.ResumeLayout(false);
        barra.PerformLayout();
        tabs.ResumeLayout(false);
        tabs.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
