#nullable enable

namespace BurdaBite.Formularios.Publico;

partial class VistaSeguimiento
{
    internal Label tituloSeguimiento = null!;
    internal Label totalSeguimiento = null!;
    private Label etiquetaCodigo = null!;
    internal TextBox codigo = null!;
    private Button consultar = null!;
    internal Label resultado = null!;

    private FlowLayoutPanel panel = null!;

    private void InitializeComponent()
    {
        tituloSeguimiento = new Label();
        totalSeguimiento = new Label();
        etiquetaCodigo = new Label();
        codigo = new TextBox();
        consultar = new Button();
        resultado = new Label();
        panel = new FlowLayoutPanel();
        panel.SuspendLayout();
        SuspendLayout();
        
        tituloSeguimiento.Name = "tituloSeguimiento";
        tituloSeguimiento.Text = "Sigue tu pedido";
        tituloSeguimiento.AutoSize = true;
        tituloSeguimiento.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        tituloSeguimiento.ForeColor = Color.FromArgb(17, 17, 17);
        
        totalSeguimiento.Name = "totalSeguimiento";
        totalSeguimiento.Text = "";
        totalSeguimiento.AutoSize = true;
        
        etiquetaCodigo.Name = "etiquetaCodigo";
        etiquetaCodigo.Text = "Código privado";
        etiquetaCodigo.AutoSize = true;
        
        codigo.Name = "codigo";
        codigo.Size = new Size(510, 25);
        codigo.Font = new Font("Consolas", 10F);
        codigo.MaxLength = 64;
        
        consultar.Name = "consultar";
        consultar.Text = "Consultar estado";
        consultar.AutoSize = true;
        consultar.Size = new Size(125, 36);
        consultar.MinimumSize = new Size(45, 36);
        consultar.FlatStyle = FlatStyle.Flat;
        consultar.FlatAppearance.BorderSize = 0;
        consultar.BackColor = Color.FromArgb(212, 175, 55);
        consultar.ForeColor = Color.FromArgb(17, 17, 17);
        consultar.TextAlign = ContentAlignment.MiddleCenter;
        consultar.UseVisualStyleBackColor = false;
        consultar.Padding = new Padding(8, 0, 8, 0);
        consultar.Cursor = Cursors.Hand;
        consultar.Click += EmitirAlConsultar;
        
        resultado.Name = "resultado";
        resultado.Text = "";
        resultado.AutoSize = true;
        resultado.MaximumSize = new Size(520, 0);
        resultado.BackColor = Color.White;
        resultado.Padding = new Padding(12);
        resultado.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(1060, 600);
        Name = "VistaSeguimiento";
        panel.Controls.Add(tituloSeguimiento);
        panel.Controls.Add(totalSeguimiento);
        panel.Controls.Add(etiquetaCodigo);
        panel.Controls.Add(codigo);
        panel.Controls.Add(consultar);
        panel.Controls.Add(resultado);
        panel.Name = "panel";
        panel.Dock = DockStyle.Fill;
        panel.AutoScroll = true;
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;
        Controls.Add(panel);
        panel.ResumeLayout(false);
        panel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
