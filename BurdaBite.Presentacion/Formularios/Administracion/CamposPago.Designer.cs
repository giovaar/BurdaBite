#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class CamposPago
{
    private TableLayoutPanel tabla = null!;
    private Label etiquetaMetodo = null!;
    internal ComboBox metodo = null!;
    private Label etiquetaMonto = null!;
    internal NumericUpDown monto = null!;
    private Label etiquetaReferencia = null!;
    internal TextBox referencia = null!;

    private void InitializeComponent()
    {
        tabla = new TableLayoutPanel();
        etiquetaMetodo = new Label();
        metodo = new ComboBox();
        etiquetaMonto = new Label();
        monto = new NumericUpDown();
        etiquetaReferencia = new Label();
        referencia = new TextBox();
        SuspendLayout();
        tabla.SuspendLayout();
        
        tabla.Name = "tabla";
        tabla.Dock = DockStyle.Fill;
        tabla.AutoScroll = true;
        tabla.ColumnCount = 2;
        tabla.RowCount = 3;
        tabla.Padding = new Padding(14);
        tabla.Controls.Add(etiquetaMetodo, 0, 0);
        tabla.Controls.Add(metodo, 1, 0);
        tabla.Controls.Add(etiquetaMonto, 0, 1);
        tabla.Controls.Add(monto, 1, 1);
        tabla.Controls.Add(etiquetaReferencia, 0, 2);
        tabla.Controls.Add(referencia, 1, 2);
        
        etiquetaMetodo.Name = "etiquetaMetodo";
        etiquetaMetodo.Text = "Método";
        etiquetaMetodo.AutoSize = true;
        etiquetaMetodo.Anchor = AnchorStyles.Left;
        etiquetaMetodo.Margin = new Padding(3, 8, 8, 7);
        
        metodo.Name = "metodo";
        metodo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        metodo.DropDownStyle = ComboBoxStyle.DropDownList;
        
        etiquetaMonto.Name = "etiquetaMonto";
        etiquetaMonto.Text = "Monto";
        etiquetaMonto.AutoSize = true;
        etiquetaMonto.Anchor = AnchorStyles.Left;
        etiquetaMonto.Margin = new Padding(3, 8, 8, 7);
        
        monto.Name = "monto";
        monto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        monto.DecimalPlaces = 2;
        monto.Minimum = 0M;
        monto.Maximum = 9999999999.99M;
        monto.Value = 0M;
        monto.ThousandsSeparator = true;
        
        etiquetaReferencia.Name = "etiquetaReferencia";
        etiquetaReferencia.Text = "Referencia";
        etiquetaReferencia.AutoSize = true;
        etiquetaReferencia.Anchor = AnchorStyles.Left;
        etiquetaReferencia.Margin = new Padding(3, 8, 8, 7);
        
        referencia.Name = "referencia";
        referencia.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        referencia.MaxLength = 100;
        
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
        Name = "CamposPago";
        Controls.Add(tabla);
        tabla.ResumeLayout(false);
        tabla.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
