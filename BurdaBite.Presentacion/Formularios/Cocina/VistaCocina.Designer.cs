#nullable enable

namespace BurdaBite.Formularios.Cocina;

partial class VistaCocina
{
    internal FlowLayoutPanel tarjetas = null!;
    private FlowLayoutPanel barra = null!;
    private Button actualizar = null!;

    private void InitializeComponent()
    {
        tarjetas = new FlowLayoutPanel();
        barra = new FlowLayoutPanel();
        actualizar = new Button();
        SuspendLayout();
        barra.SuspendLayout();
        
        tarjetas.Name = "tarjetas";
        tarjetas.FlowDirection = FlowDirection.LeftToRight;
        tarjetas.WrapContents = false;
        tarjetas.Dock = DockStyle.Fill;
        tarjetas.AutoScroll = true;
        tarjetas.Padding = new Padding(0, 12, 0, 0);
        
        barra.Name = "barra";
        barra.FlowDirection = FlowDirection.LeftToRight;
        barra.WrapContents = false;
        barra.Dock = DockStyle.Top;
        barra.Height = 48;
        barra.Controls.Add(actualizar);
        
        actualizar.Name = "actualizar";
        actualizar.Text = "Actualizar";
        actualizar.AutoSize = true;
        actualizar.Size = new Size(125, 36);
        actualizar.MinimumSize = new Size(45, 36);
        actualizar.FlatStyle = FlatStyle.Flat;
        actualizar.FlatAppearance.BorderSize = 0;
        actualizar.BackColor = Color.FromArgb(212, 175, 55);
        actualizar.ForeColor = Color.FromArgb(17, 17, 17);
        actualizar.TextAlign = ContentAlignment.MiddleCenter;
        actualizar.UseVisualStyleBackColor = false;
        actualizar.Padding = new Padding(8, 0, 8, 0);
        actualizar.Cursor = Cursors.Hand;
        actualizar.Click += AlActualizar;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(930, 550);
        Name = "VistaCocina";
        Controls.Add(tarjetas);
        Controls.Add(barra);
        barra.ResumeLayout(false);
        barra.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
