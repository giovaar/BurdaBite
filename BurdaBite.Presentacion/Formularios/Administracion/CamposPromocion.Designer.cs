#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class CamposPromocion
{
    private TableLayoutPanel tabla = null!;
    private Label etiquetaEtiqueta = null!;
    internal TextBox etiqueta = null!;
    private Label etiquetaProducto = null!;
    internal ComboBox producto = null!;
    private Label etiquetaPorcentaje = null!;
    internal NumericUpDown porcentaje = null!;
    private Label etiquetaInicio = null!;
    internal DateTimePicker inicio = null!;
    private Label etiquetaFin = null!;
    internal DateTimePicker fin = null!;

    private void InitializeComponent()
    {
        tabla = new TableLayoutPanel();
        etiquetaEtiqueta = new Label();
        etiqueta = new TextBox();
        etiquetaProducto = new Label();
        producto = new ComboBox();
        etiquetaPorcentaje = new Label();
        porcentaje = new NumericUpDown();
        etiquetaInicio = new Label();
        inicio = new DateTimePicker();
        etiquetaFin = new Label();
        fin = new DateTimePicker();
        SuspendLayout();
        tabla.SuspendLayout();
        
        tabla.Name = "tabla";
        tabla.Dock = DockStyle.Fill;
        tabla.AutoScroll = true;
        tabla.ColumnCount = 2;
        tabla.RowCount = 5;
        tabla.Padding = new Padding(14);
        tabla.Controls.Add(etiquetaEtiqueta, 0, 0);
        tabla.Controls.Add(etiqueta, 1, 0);
        tabla.Controls.Add(etiquetaProducto, 0, 1);
        tabla.Controls.Add(producto, 1, 1);
        tabla.Controls.Add(etiquetaPorcentaje, 0, 2);
        tabla.Controls.Add(porcentaje, 1, 2);
        tabla.Controls.Add(etiquetaInicio, 0, 3);
        tabla.Controls.Add(inicio, 1, 3);
        tabla.Controls.Add(etiquetaFin, 0, 4);
        tabla.Controls.Add(fin, 1, 4);
        
        etiquetaEtiqueta.Name = "etiquetaEtiqueta";
        etiquetaEtiqueta.Text = "Nombre";
        etiquetaEtiqueta.AutoSize = true;
        etiquetaEtiqueta.Anchor = AnchorStyles.Left;
        etiquetaEtiqueta.Margin = new Padding(3, 8, 8, 7);
        
        etiqueta.Name = "etiqueta";
        etiqueta.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        etiqueta.MaxLength = 100;
        
        etiquetaProducto.Name = "etiquetaProducto";
        etiquetaProducto.Text = "Producto";
        etiquetaProducto.AutoSize = true;
        etiquetaProducto.Anchor = AnchorStyles.Left;
        etiquetaProducto.Margin = new Padding(3, 8, 8, 7);
        
        producto.Name = "producto";
        producto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        producto.DropDownStyle = ComboBoxStyle.DropDownList;
        
        etiquetaPorcentaje.Name = "etiquetaPorcentaje";
        etiquetaPorcentaje.Text = "Descuento (%)";
        etiquetaPorcentaje.AutoSize = true;
        etiquetaPorcentaje.Anchor = AnchorStyles.Left;
        etiquetaPorcentaje.Margin = new Padding(3, 8, 8, 7);
        
        porcentaje.Name = "porcentaje";
        porcentaje.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        porcentaje.DecimalPlaces = 2;
        porcentaje.Minimum = 0M;
        porcentaje.Maximum = 100M;
        porcentaje.Value = 0M;
        porcentaje.ThousandsSeparator = true;
        
        etiquetaInicio.Name = "etiquetaInicio";
        etiquetaInicio.Text = "Inicio en Panamá";
        etiquetaInicio.AutoSize = true;
        etiquetaInicio.Anchor = AnchorStyles.Left;
        etiquetaInicio.Margin = new Padding(3, 8, 8, 7);
        
        inicio.Name = "inicio";
        inicio.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        inicio.Format = DateTimePickerFormat.Custom;
        inicio.CustomFormat = "dd/MM/yyyy HH:mm";
        
        etiquetaFin.Name = "etiquetaFin";
        etiquetaFin.Text = "Fin en Panamá";
        etiquetaFin.AutoSize = true;
        etiquetaFin.Anchor = AnchorStyles.Left;
        etiquetaFin.Margin = new Padding(3, 8, 8, 7);
        
        fin.Name = "fin";
        fin.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fin.Format = DateTimePickerFormat.Custom;
        fin.CustomFormat = "dd/MM/yyyy HH:mm";
        
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(255, 248, 239);
        Size = new Size(590, 400);
        Name = "CamposPromocion";
        Controls.Add(tabla);
        tabla.ResumeLayout(false);
        tabla.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
