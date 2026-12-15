#nullable enable

namespace BurdaBite.Formularios.Reportes;

partial class VistaInformes
{
    internal TabControl tabs = null!;
    private FlowLayoutPanel filtros = null!;
    private Label desde = null!;
    internal DateTimePicker inicio = null!;
    private Label hasta = null!;
    internal DateTimePicker fin = null!;
    internal Label etiquetaGrupo = null!;
    internal ComboBox producto = null!;
    internal ComboBox categoria = null!;
    internal ComboBox agrupacion = null!;
    internal Button consultar = null!;
    internal Button exportar = null!;
    internal TabPage resumen = null!;
    internal TabPage grafico = null!;
    internal TabPage volumen = null!;
    internal TabPage cobros = null!;

    internal Label totales = null!;

    private void InitializeComponent()
    {
        tabs = new TabControl();
        filtros = new FlowLayoutPanel();
        desde = new Label();
        inicio = new DateTimePicker();
        hasta = new Label();
        fin = new DateTimePicker();
        etiquetaGrupo = new Label();
        agrupacion = new ComboBox();
        consultar = new Button();
        exportar = new Button();
        resumen = new TabPage();
        grafico = new TabPage();
        volumen = new TabPage();
        cobros = new TabPage();
        SuspendLayout();
        filtros.SuspendLayout();
        tabs.SuspendLayout();
        
        tabs.Name = "tabs";
        tabs.Dock = DockStyle.Fill;
        tabs.TabPages.Add(resumen);
        tabs.TabPages.Add(grafico);
        tabs.TabPages.Add(volumen);
        tabs.TabPages.Add(cobros);
        
        filtros.Name = "filtros";
        filtros.FlowDirection = FlowDirection.LeftToRight;
        filtros.WrapContents = true;
        filtros.Dock = DockStyle.Top;
        filtros.AutoSize = true;
        producto = new ComboBox { AccessibleName = "Producto", Width = 155, DropDownStyle = ComboBoxStyle.DropDownList };
        categoria = new ComboBox { AccessibleName = "Categoría", Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
        filtros.Controls.Add(producto);
        filtros.Controls.Add(categoria);
        filtros.Controls.Add(desde);
        filtros.Controls.Add(inicio);
        filtros.Controls.Add(hasta);
        filtros.Controls.Add(fin);
        filtros.Controls.Add(etiquetaGrupo);
        filtros.Controls.Add(agrupacion);
        filtros.Controls.Add(consultar);
        filtros.Controls.Add(exportar);
        
        desde.Name = "desde";
        desde.Text = "Desde";
        desde.AutoSize = true;
        
        inicio.Name = "inicio";
        inicio.Format = DateTimePickerFormat.Short;
        inicio.Width = 104;
        
        hasta.Name = "hasta";
        hasta.Text = "Hasta";
        hasta.AutoSize = true;
        
        fin.Name = "fin";
        fin.Format = DateTimePickerFormat.Short;
        fin.Width = 104;
        
        etiquetaGrupo.Name = "etiquetaGrupo";
        etiquetaGrupo.Text = "Agrupar por";
        etiquetaGrupo.AutoSize = true;
        
        agrupacion.Name = "agrupacion";
        agrupacion.Width = 150;
        agrupacion.DropDownStyle = ComboBoxStyle.DropDownList;
        
        consultar.Name = "consultar";
        consultar.Text = "Consultar";
        consultar.AutoSize = true;
        consultar.Size = new Size(125, 36);
        consultar.MinimumSize = new Size(45, 36);
        consultar.FlatStyle = FlatStyle.Flat;
        consultar.FlatAppearance.BorderSize = 0;
        consultar.BackColor = Color.FromArgb(212, 175, 55);
        consultar.ForeColor = Color.FromArgb(17, 17, 17);
        consultar.TextAlign = ContentAlignment.MiddleCenter;
        consultar.UseVisualStyleBackColor = false;
        consultar.Padding = new Padding(8, 0, 8, 0);
        consultar.Cursor = Cursors.Hand;
        consultar.Click += AlConsultar;
        
        exportar.Name = "exportar";
        exportar.Text = "Exportar CSV";
        exportar.AutoSize = true;
        exportar.Size = new Size(125, 36);
        exportar.MinimumSize = new Size(45, 36);
        exportar.FlatStyle = FlatStyle.Flat;
        exportar.FlatAppearance.BorderSize = 0;
        exportar.BackColor = Color.FromArgb(212, 175, 55);
        exportar.ForeColor = Color.FromArgb(17, 17, 17);
        exportar.TextAlign = ContentAlignment.MiddleCenter;
        exportar.UseVisualStyleBackColor = false;
        exportar.Padding = new Padding(8, 0, 8, 0);
        exportar.Cursor = Cursors.Hand;
        exportar.Click += AlExportar;
        
        resumen.Name = "resumen";
        resumen.Text = "Detalle";
        resumen.UseVisualStyleBackColor = true;
        
        grafico.Name = "grafico";
        grafico.Text = "Ventas netas por fecha";
        grafico.UseVisualStyleBackColor = true;
        
        volumen.Name = "volumen";
        volumen.Text = "Cantidad de pedidos";
        volumen.UseVisualStyleBackColor = true;
        
        cobros.Name = "cobros";
        cobros.Text = "Cobros confirmados";
        cobros.UseVisualStyleBackColor = true;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(930, 550);
        Name = "VistaInformes";
        totales = new Label();
        totales.Name = "totales";
        totales.Dock = DockStyle.Top;
        totales.Height = 45;
        totales.BackColor = Color.White;
        totales.Padding = new Padding(8);
        totales.AutoEllipsis = true;
        Controls.Add(tabs);
        Controls.Add(totales);
        Controls.Add(filtros);
        tabs.ResumeLayout(false);
        tabs.PerformLayout();
        filtros.ResumeLayout(false);
        filtros.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
