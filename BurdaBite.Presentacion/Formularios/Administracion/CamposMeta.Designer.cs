#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class CamposMeta
{
    private TableLayoutPanel tabla = null!;
    private Label etiquetaNombre = null!;
    internal TextBox nombre = null!;
    private Label etiquetaTipo = null!;
    internal ComboBox tipo = null!;
    private Label etiquetaObjetivo = null!;
    internal NumericUpDown objetivo = null!;
    private Label etiquetaInicio = null!;
    internal DateTimePicker inicio = null!;
    private Label etiquetaFin = null!;
    internal DateTimePicker fin = null!;
    private Label etiquetaActivo = null!;
    internal CheckBox activo = null!;

    private void InitializeComponent()
    {
        tabla = new TableLayoutPanel();
        etiquetaNombre = new Label();
        nombre = new TextBox();
        etiquetaTipo = new Label();
        tipo = new ComboBox();
        etiquetaObjetivo = new Label();
        objetivo = new NumericUpDown();
        etiquetaInicio = new Label();
        inicio = new DateTimePicker();
        etiquetaFin = new Label();
        fin = new DateTimePicker();
        etiquetaActivo = new Label();
        activo = new CheckBox();
        SuspendLayout();
        tabla.SuspendLayout();
        
        tabla.Name = "tabla";
        tabla.Dock = DockStyle.Fill;
        tabla.AutoScroll = true;
        tabla.ColumnCount = 2;
        tabla.RowCount = 6;
        tabla.Padding = new Padding(14);
        tabla.Controls.Add(etiquetaNombre, 0, 0);
        tabla.Controls.Add(nombre, 1, 0);
        tabla.Controls.Add(etiquetaTipo, 0, 1);
        tabla.Controls.Add(tipo, 1, 1);
        tabla.Controls.Add(etiquetaObjetivo, 0, 2);
        tabla.Controls.Add(objetivo, 1, 2);
        tabla.Controls.Add(etiquetaInicio, 0, 3);
        tabla.Controls.Add(inicio, 1, 3);
        tabla.Controls.Add(etiquetaFin, 0, 4);
        tabla.Controls.Add(fin, 1, 4);
        tabla.Controls.Add(etiquetaActivo, 0, 5);
        tabla.Controls.Add(activo, 1, 5);
        
        etiquetaNombre.Name = "etiquetaNombre";
        etiquetaNombre.Text = "Nombre";
        etiquetaNombre.AutoSize = true;
        etiquetaNombre.Anchor = AnchorStyles.Left;
        etiquetaNombre.Margin = new Padding(3, 8, 8, 7);
        
        nombre.Name = "nombre";
        nombre.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        nombre.MaxLength = 100;
        
        etiquetaTipo.Name = "etiquetaTipo";
        etiquetaTipo.Text = "Tipo";
        etiquetaTipo.AutoSize = true;
        etiquetaTipo.Anchor = AnchorStyles.Left;
        etiquetaTipo.Margin = new Padding(3, 8, 8, 7);
        
        tipo.Name = "tipo";
        tipo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        tipo.DropDownStyle = ComboBoxStyle.DropDownList;
        
        etiquetaObjetivo.Name = "etiquetaObjetivo";
        etiquetaObjetivo.Text = "Monto objetivo";
        etiquetaObjetivo.AutoSize = true;
        etiquetaObjetivo.Anchor = AnchorStyles.Left;
        etiquetaObjetivo.Margin = new Padding(3, 8, 8, 7);
        
        objetivo.Name = "objetivo";
        objetivo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        objetivo.DecimalPlaces = 2;
        objetivo.Minimum = 0M;
        objetivo.Maximum = 9999999999.99M;
        objetivo.Value = 0M;
        objetivo.ThousandsSeparator = true;
        
        etiquetaInicio.Name = "etiquetaInicio";
        etiquetaInicio.Text = "Inicio (Panamá)";
        etiquetaInicio.AutoSize = true;
        etiquetaInicio.Anchor = AnchorStyles.Left;
        etiquetaInicio.Margin = new Padding(3, 8, 8, 7);
        
        inicio.Name = "inicio";
        inicio.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        inicio.Format = DateTimePickerFormat.Short;
        
        etiquetaFin.Name = "etiquetaFin";
        etiquetaFin.Text = "Fin personalizado";
        etiquetaFin.AutoSize = true;
        etiquetaFin.Anchor = AnchorStyles.Left;
        etiquetaFin.Margin = new Padding(3, 8, 8, 7);
        
        fin.Name = "fin";
        fin.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fin.Format = DateTimePickerFormat.Short;
        
        etiquetaActivo.Name = "etiquetaActivo";
        etiquetaActivo.Text = "Activo";
        etiquetaActivo.AutoSize = true;
        etiquetaActivo.Anchor = AnchorStyles.Left;
        etiquetaActivo.Margin = new Padding(3, 8, 8, 7);
        
        activo.Name = "activo";
        activo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        activo.Checked = true;
        activo.AutoSize = true;
        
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
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(590, 400);
        Name = "CamposMeta";
        Controls.Add(tabla);
        tabla.ResumeLayout(false);
        tabla.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
