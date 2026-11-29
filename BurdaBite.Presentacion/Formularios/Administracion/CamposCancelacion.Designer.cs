#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class CamposCancelacion
{
    private TableLayoutPanel tabla = null!;
    private Label etiquetaMotivo = null!;
    internal TextBox motivo = null!;

    private void InitializeComponent()
    {
        tabla = new TableLayoutPanel();
        etiquetaMotivo = new Label();
        motivo = new TextBox();
        SuspendLayout();
        tabla.SuspendLayout();
        
        tabla.Name = "tabla";
        tabla.Dock = DockStyle.Fill;
        tabla.AutoScroll = true;
        tabla.ColumnCount = 2;
        tabla.RowCount = 1;
        tabla.Padding = new Padding(14);
        tabla.Controls.Add(etiquetaMotivo, 0, 0);
        tabla.Controls.Add(motivo, 1, 0);
        
        etiquetaMotivo.Name = "etiquetaMotivo";
        etiquetaMotivo.Text = "Motivo";
        etiquetaMotivo.AutoSize = true;
        etiquetaMotivo.Anchor = AnchorStyles.Left;
        etiquetaMotivo.Margin = new Padding(3, 8, 8, 7);
        
        motivo.Name = "motivo";
        motivo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        motivo.MaxLength = 250;
        
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(255, 248, 239);
        Size = new Size(590, 400);
        Name = "CamposCancelacion";
        Controls.Add(tabla);
        tabla.ResumeLayout(false);
        tabla.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
