#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class CamposCliente
{
    private TableLayoutPanel tabla = null!;
    private Label etiquetaNombre = null!;
    internal TextBox nombre = null!;
    private Label etiquetaTelefono = null!;
    internal TextBox telefono = null!;
    private Label etiquetaCorreo = null!;
    internal TextBox correo = null!;

    private void InitializeComponent()
    {
        tabla = new TableLayoutPanel();
        etiquetaNombre = new Label();
        nombre = new TextBox();
        etiquetaTelefono = new Label();
        telefono = new TextBox();
        etiquetaCorreo = new Label();
        correo = new TextBox();
        SuspendLayout();
        tabla.SuspendLayout();
        
        tabla.Name = "tabla";
        tabla.Dock = DockStyle.Fill;
        tabla.AutoScroll = true;
        tabla.ColumnCount = 2;
        tabla.RowCount = 3;
        tabla.Padding = new Padding(14);
        tabla.Controls.Add(etiquetaNombre, 0, 0);
        tabla.Controls.Add(nombre, 1, 0);
        tabla.Controls.Add(etiquetaTelefono, 0, 1);
        tabla.Controls.Add(telefono, 1, 1);
        tabla.Controls.Add(etiquetaCorreo, 0, 2);
        tabla.Controls.Add(correo, 1, 2);
        
        etiquetaNombre.Name = "etiquetaNombre";
        etiquetaNombre.Text = "Nombre";
        etiquetaNombre.AutoSize = true;
        etiquetaNombre.Anchor = AnchorStyles.Left;
        etiquetaNombre.Margin = new Padding(3, 8, 8, 7);
        
        nombre.Name = "nombre";
        nombre.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nombre.MaxLength = 100;
        
        etiquetaTelefono.Name = "etiquetaTelefono";
        etiquetaTelefono.Text = "Teléfono";
        etiquetaTelefono.AutoSize = true;
        etiquetaTelefono.Anchor = AnchorStyles.Left;
        etiquetaTelefono.Margin = new Padding(3, 8, 8, 7);
        
        telefono.Name = "telefono";
        telefono.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        telefono.MaxLength = 25;
        
        etiquetaCorreo.Name = "etiquetaCorreo";
        etiquetaCorreo.Text = "Correo";
        etiquetaCorreo.AutoSize = true;
        etiquetaCorreo.Anchor = AnchorStyles.Left;
        etiquetaCorreo.Margin = new Padding(3, 8, 8, 7);
        
        correo.Name = "correo";
        correo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        correo.MaxLength = 150;
        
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
        Name = "CamposCliente";
        Controls.Add(tabla);
        tabla.ResumeLayout(false);
        tabla.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
