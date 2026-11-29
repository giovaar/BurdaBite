#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class CamposProducto
{
    private TableLayoutPanel tabla = null!;
    private Label etiquetaCodigo = null!;
    internal TextBox codigo = null!;
    private Label etiquetaNombre = null!;
    internal TextBox nombre = null!;
    private Label etiquetaCategoria = null!;
    internal ComboBox categoria = null!;
    private Label etiquetaDescripcion = null!;
    internal TextBox descripcion = null!;
    private Label etiquetaPrecio = null!;
    internal NumericUpDown precio = null!;
    private Label etiquetaMinimo = null!;
    internal NumericUpDown minimo = null!;
    private Label etiquetaImagen = null!;
    internal TextBox imagen = null!;

    private void InitializeComponent()
    {
        tabla = new TableLayoutPanel();
        etiquetaCodigo = new Label();
        codigo = new TextBox();
        etiquetaNombre = new Label();
        nombre = new TextBox();
        etiquetaCategoria = new Label();
        categoria = new ComboBox();
        etiquetaDescripcion = new Label();
        descripcion = new TextBox();
        etiquetaPrecio = new Label();
        precio = new NumericUpDown();
        etiquetaMinimo = new Label();
        minimo = new NumericUpDown();
        etiquetaImagen = new Label();
        imagen = new TextBox();
        SuspendLayout();
        tabla.SuspendLayout();
        
        tabla.Name = "tabla";
        tabla.Dock = DockStyle.Fill;
        tabla.AutoScroll = true;
        tabla.ColumnCount = 2;
        tabla.RowCount = 7;
        tabla.Padding = new Padding(14);
        tabla.Controls.Add(etiquetaCodigo, 0, 0);
        tabla.Controls.Add(codigo, 1, 0);
        tabla.Controls.Add(etiquetaNombre, 0, 1);
        tabla.Controls.Add(nombre, 1, 1);
        tabla.Controls.Add(etiquetaCategoria, 0, 2);
        tabla.Controls.Add(categoria, 1, 2);
        tabla.Controls.Add(etiquetaDescripcion, 0, 3);
        tabla.Controls.Add(descripcion, 1, 3);
        tabla.Controls.Add(etiquetaPrecio, 0, 4);
        tabla.Controls.Add(precio, 1, 4);
        tabla.Controls.Add(etiquetaMinimo, 0, 5);
        tabla.Controls.Add(minimo, 1, 5);
        tabla.Controls.Add(etiquetaImagen, 0, 6);
        tabla.Controls.Add(imagen, 1, 6);

        etiquetaImagen.Name = "etiquetaImagen";
        etiquetaImagen.Text = "Imagen local";
        etiquetaImagen.AutoSize = true;
        etiquetaImagen.Anchor = AnchorStyles.Left;
        imagen.Name = "imagen";
        imagen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        imagen.PlaceholderText = "Nombre del archivo JPG o PNG";
        imagen.MaxLength = 120;
        
        etiquetaCodigo.Name = "etiquetaCodigo";
        etiquetaCodigo.Text = "Código";
        etiquetaCodigo.AutoSize = true;
        etiquetaCodigo.Anchor = AnchorStyles.Left;
        etiquetaCodigo.Margin = new Padding(3, 8, 8, 7);
        
        codigo.Name = "codigo";
        codigo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        codigo.MaxLength = 20;
        
        etiquetaNombre.Name = "etiquetaNombre";
        etiquetaNombre.Text = "Nombre";
        etiquetaNombre.AutoSize = true;
        etiquetaNombre.Anchor = AnchorStyles.Left;
        etiquetaNombre.Margin = new Padding(3, 8, 8, 7);
        
        nombre.Name = "nombre";
        nombre.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nombre.MaxLength = 100;
        
        etiquetaCategoria.Name = "etiquetaCategoria";
        etiquetaCategoria.Text = "Categoría";
        etiquetaCategoria.AutoSize = true;
        etiquetaCategoria.Anchor = AnchorStyles.Left;
        etiquetaCategoria.Margin = new Padding(3, 8, 8, 7);
        
        categoria.Name = "categoria";
        categoria.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        categoria.DropDownStyle = ComboBoxStyle.DropDownList;
        
        etiquetaDescripcion.Name = "etiquetaDescripcion";
        etiquetaDescripcion.Text = "Descripción";
        etiquetaDescripcion.AutoSize = true;
        etiquetaDescripcion.Anchor = AnchorStyles.Left;
        etiquetaDescripcion.Margin = new Padding(3, 8, 8, 7);
        
        descripcion.Name = "descripcion";
        descripcion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        descripcion.MaxLength = 500;
        
        etiquetaPrecio.Name = "etiquetaPrecio";
        etiquetaPrecio.Text = "Precio";
        etiquetaPrecio.AutoSize = true;
        etiquetaPrecio.Anchor = AnchorStyles.Left;
        etiquetaPrecio.Margin = new Padding(3, 8, 8, 7);
        
        precio.Name = "precio";
        precio.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        precio.DecimalPlaces = 2;
        precio.Minimum = 0M;
        precio.Maximum = 99999999.99M;
        precio.Value = 0M;
        precio.ThousandsSeparator = true;
        
        etiquetaMinimo.Name = "etiquetaMinimo";
        etiquetaMinimo.Text = "Stock mínimo";
        etiquetaMinimo.AutoSize = true;
        etiquetaMinimo.Anchor = AnchorStyles.Left;
        etiquetaMinimo.Margin = new Padding(3, 8, 8, 7);
        
        minimo.Name = "minimo";
        minimo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        minimo.DecimalPlaces = 0;
        minimo.Minimum = 0M;
        minimo.Maximum = 2147483647M;
        minimo.Value = 0M;
        minimo.ThousandsSeparator = true;
        
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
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
        Name = "CamposProducto";
        Controls.Add(tabla);
        tabla.ResumeLayout(false);
        tabla.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
