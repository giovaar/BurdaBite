#nullable enable

namespace BurdaBite.Formularios.Reportes;

partial class VistaMetas
{
    internal FlowLayoutPanel lista = null!;
    private FlowLayoutPanel acciones = null!;
    internal Button nueva = null!;

    private void InitializeComponent()
    {
        lista = new FlowLayoutPanel();
        acciones = new FlowLayoutPanel();
        nueva = new Button();
        SuspendLayout();
        acciones.SuspendLayout();
        
        lista.Name = "lista";
        lista.FlowDirection = FlowDirection.TopDown;
        lista.WrapContents = false;
        lista.Dock = DockStyle.Fill;
        lista.AutoScroll = true;
        
        acciones.Name = "acciones";
        acciones.FlowDirection = FlowDirection.LeftToRight;
        acciones.WrapContents = true;
        acciones.Dock = DockStyle.Top;
        acciones.AutoSize = true;
        acciones.Controls.Add(nueva);
        
        nueva.Name = "nueva";
        nueva.Text = "Nueva meta";
        nueva.AutoSize = true;
        nueva.Size = new Size(125, 36);
        nueva.MinimumSize = new Size(45, 36);
        nueva.FlatStyle = FlatStyle.Flat;
        nueva.FlatAppearance.BorderSize = 0;
        nueva.BackColor = Color.FromArgb(212, 175, 55);
        nueva.ForeColor = Color.FromArgb(17, 17, 17);
        nueva.TextAlign = ContentAlignment.MiddleCenter;
        nueva.UseVisualStyleBackColor = false;
        nueva.Padding = new Padding(8, 0, 8, 0);
        nueva.Cursor = Cursors.Hand;
        nueva.Click += AlNueva;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(930, 550);
        Name = "VistaMetas";
        Controls.Add(lista);
        Controls.Add(acciones);
        acciones.ResumeLayout(false);
        acciones.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
