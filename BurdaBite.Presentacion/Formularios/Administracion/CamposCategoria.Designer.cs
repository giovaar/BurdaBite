#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class CamposCategoria
{
    private TableLayoutPanel tabla = null!;
    private Label etiquetaNombre = null!;
    internal TextBox nombre = null!;
    private Label etiquetaDescripcion = null!;
    internal TextBox descripcion = null!;

    private void InitializeComponent()
    {
        tabla = new TableLayoutPanel();
        etiquetaNombre = new Label();
        nombre = new TextBox();
        etiquetaDescripcion = new Label();
        descripcion = new TextBox();
        SuspendLayout();
        tabla.SuspendLayout();
        
        tabla.Name = "tabla";
        tabla.Dock = DockStyle.Fill;
        tabla.AutoScroll = true;
        tabla.ColumnCount = 2;
        tabla.RowCount = 2;
        tabla.Padding = new Padding(14);
        tabla.Controls.Add(etiquetaNombre, 0, 0);
        tabla.Controls.Add(nombre, 1, 0);
        tabla.Controls.Add(etiquetaDescripcion, 0, 1);
        tabla.Controls.Add(descripcion, 1, 1);
        
        etiquetaNombre.Name = "etiquetaNombre";
        etiquetaNombre.Text = "Nombre";
        etiquetaNombre.AutoSize = true;
        etiquetaNombre.Anchor = AnchorStyles.Left;
        etiquetaNombre.Margin = new Padding(3, 8, 8, 7);
        
        nombre.Name = "nombre";
        nombre.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nombre.MaxLength = 80;
        
        etiquetaDescripcion.Name = "etiquetaDescripcion";
        etiquetaDescripcion.Text = "Descripción";
        etiquetaDescripcion.AutoSize = true;
        etiquetaDescripcion.Anchor = AnchorStyles.Left;
        etiquetaDescripcion.Margin = new Padding(3, 8, 8, 7);
        
        descripcion.Name = "descripcion";
        descripcion.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        descripcion.MaxLength = 250;
        
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(255, 248, 239);
        Size = new Size(590, 400);
        Name = "CamposCategoria";
        Controls.Add(tabla);
        tabla.ResumeLayout(false);
        tabla.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
