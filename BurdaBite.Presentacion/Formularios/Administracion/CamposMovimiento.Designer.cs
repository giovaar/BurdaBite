#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class CamposMovimiento
{
    private TableLayoutPanel tabla = null!;
    private Label etiquetaTipo = null!;
    internal ComboBox tipo = null!;
    internal Label etiquetaCantidad = null!;
    internal NumericUpDown cantidad = null!;
    private Label etiquetaMotivo = null!;
    internal TextBox motivo = null!;

    private void InitializeComponent()
    {
        tabla = new TableLayoutPanel();
        etiquetaTipo = new Label();
        tipo = new ComboBox();
        etiquetaCantidad = new Label();
        cantidad = new NumericUpDown();
        etiquetaMotivo = new Label();
        motivo = new TextBox();
        SuspendLayout();
        tabla.SuspendLayout();
        
        tabla.Name = "tabla";
        tabla.Dock = DockStyle.Fill;
        tabla.AutoScroll = true;
        tabla.ColumnCount = 2;
        tabla.RowCount = 3;
        tabla.Padding = new Padding(14);
        tabla.Controls.Add(etiquetaTipo, 0, 0);
        tabla.Controls.Add(tipo, 1, 0);
        tabla.Controls.Add(etiquetaCantidad, 0, 1);
        tabla.Controls.Add(cantidad, 1, 1);
        tabla.Controls.Add(etiquetaMotivo, 0, 2);
        tabla.Controls.Add(motivo, 1, 2);
        
        etiquetaTipo.Name = "etiquetaTipo";
        etiquetaTipo.Text = "Tipo";
        etiquetaTipo.AutoSize = true;
        etiquetaTipo.Anchor = AnchorStyles.Left;
        etiquetaTipo.Margin = new Padding(3, 8, 8, 7);
        
        tipo.Name = "tipo";
        tipo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        tipo.DropDownStyle = ComboBoxStyle.DropDownList;
        
        etiquetaCantidad.Name = "etiquetaCantidad";
        etiquetaCantidad.Text = "Cantidad";
        etiquetaCantidad.AutoSize = true;
        etiquetaCantidad.Anchor = AnchorStyles.Left;
        etiquetaCantidad.Margin = new Padding(3, 8, 8, 7);
        
        cantidad.Name = "cantidad";
        cantidad.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cantidad.DecimalPlaces = 0;
        cantidad.Minimum = 1M;
        cantidad.Maximum = 2147483647M;
        cantidad.Value = 1M;
        cantidad.ThousandsSeparator = true;
        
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
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(255, 248, 239);
        Size = new Size(590, 400);
        Name = "CamposMovimiento";
        Controls.Add(tabla);
        tabla.ResumeLayout(false);
        tabla.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
