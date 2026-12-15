#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class VistaPedidos
{
    internal DataGridView tabla = null!;
    private FlowLayoutPanel acciones = null!;
    internal CheckBox archivados = null!;
    internal Button archivo = null!;
    internal Button detalle = null!;
    internal Button avanzar = null!;
    internal Button cancelar = null!;
    internal Button comprobante = null!;
    internal DateTimePicker desde = null!;
    internal DateTimePicker hasta = null!;
    internal ComboBox estado = null!;

    private void InitializeComponent()
    {
        tabla = new DataGridView();
        acciones = new FlowLayoutPanel();
        detalle = new Button();
        avanzar = new Button();
        cancelar = new Button();
        comprobante = new Button();
        desde = new DateTimePicker();
        hasta = new DateTimePicker();
        estado = new ComboBox();
        SuspendLayout();
        acciones.SuspendLayout();
        
        tabla.Name = "tabla";
        tabla.Dock = DockStyle.Fill;
        tabla.ReadOnly = true;
        tabla.AllowUserToAddRows = false;
        tabla.AllowUserToDeleteRows = false;
        tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        tabla.MultiSelect = false;
        tabla.RowHeadersVisible = false;
        tabla.BackgroundColor = Color.White;
        tabla.BorderStyle = BorderStyle.None;
        
        acciones.Name = "acciones";
        acciones.FlowDirection = FlowDirection.LeftToRight;
        acciones.WrapContents = true;
        acciones.Dock = DockStyle.Top;
        acciones.AutoSize = true;
        archivados = new CheckBox { Text = "Ver archivados", AutoSize = true };
        archivo = new Button { Text = "Archivar", AutoSize = true };
        acciones.Controls.Add(archivados);
        acciones.Controls.Add(archivo);
        acciones.Controls.Add(detalle);
        acciones.Controls.Add(avanzar);
        acciones.Controls.Add(cancelar);
        acciones.Controls.Add(comprobante);
        acciones.Controls.Add(desde);
        acciones.Controls.Add(hasta);
        acciones.Controls.Add(estado);

        desde.Name = "desde";
        desde.AccessibleName = "Fecha inicial";
        desde.Format = DateTimePickerFormat.Short;
        desde.ShowCheckBox = true;
        desde.Checked = false;
        desde.Width = 135;
        hasta.Name = "hasta";
        hasta.AccessibleName = "Fecha final";
        hasta.Format = DateTimePickerFormat.Short;
        hasta.ShowCheckBox = true;
        hasta.Checked = false;
        hasta.Width = 135;
        estado.Name = "estado";
        estado.AccessibleName = "Estado del pedido";
        estado.DropDownStyle = ComboBoxStyle.DropDownList;
        estado.Width = 155;
        
        detalle.Name = "detalle";
        detalle.Text = "Ver detalle";
        detalle.AutoSize = true;
        detalle.Size = new Size(125, 36);
        detalle.MinimumSize = new Size(45, 36);
        detalle.FlatStyle = FlatStyle.Flat;
        detalle.FlatAppearance.BorderSize = 0;
        detalle.BackColor = Color.FromArgb(212, 175, 55);
        detalle.ForeColor = Color.FromArgb(17, 17, 17);
        detalle.TextAlign = ContentAlignment.MiddleCenter;
        detalle.UseVisualStyleBackColor = false;
        detalle.Padding = new Padding(8, 0, 8, 0);
        detalle.Cursor = Cursors.Hand;
        detalle.Click += AlDetalle;
        
        avanzar.Name = "avanzar";
        avanzar.Text = "Avanzar";
        avanzar.AutoSize = true;
        avanzar.Size = new Size(125, 36);
        avanzar.MinimumSize = new Size(45, 36);
        avanzar.FlatStyle = FlatStyle.Flat;
        avanzar.FlatAppearance.BorderSize = 0;
        avanzar.BackColor = Color.FromArgb(212, 175, 55);
        avanzar.ForeColor = Color.FromArgb(17, 17, 17);
        avanzar.TextAlign = ContentAlignment.MiddleCenter;
        avanzar.UseVisualStyleBackColor = false;
        avanzar.Padding = new Padding(8, 0, 8, 0);
        avanzar.Cursor = Cursors.Hand;
        avanzar.Click += AlAvanzar;
        
        cancelar.Name = "cancelar";
        cancelar.Text = "Cancelar";
        cancelar.AutoSize = true;
        cancelar.Size = new Size(125, 36);
        cancelar.MinimumSize = new Size(45, 36);
        cancelar.FlatStyle = FlatStyle.Flat;
        cancelar.FlatAppearance.BorderSize = 0;
        cancelar.BackColor = Color.FromArgb(212, 175, 55);
        cancelar.ForeColor = Color.FromArgb(17, 17, 17);
        cancelar.TextAlign = ContentAlignment.MiddleCenter;
        cancelar.UseVisualStyleBackColor = false;
        cancelar.Padding = new Padding(8, 0, 8, 0);
        cancelar.Cursor = Cursors.Hand;
        cancelar.Click += AlCancelar;
        
        comprobante.Name = "comprobante";
        comprobante.Text = "Imprimir factura";
        comprobante.AutoSize = true;
        comprobante.Size = new Size(125, 36);
        comprobante.MinimumSize = new Size(45, 36);
        comprobante.FlatStyle = FlatStyle.Flat;
        comprobante.FlatAppearance.BorderSize = 0;
        comprobante.BackColor = Color.FromArgb(212, 175, 55);
        comprobante.ForeColor = Color.FromArgb(17, 17, 17);
        comprobante.TextAlign = ContentAlignment.MiddleCenter;
        comprobante.UseVisualStyleBackColor = false;
        comprobante.Padding = new Padding(8, 0, 8, 0);
        comprobante.Cursor = Cursors.Hand;
        comprobante.Click += AlComprobante;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(930, 550);
        Name = "VistaPedidos";
        Controls.Add(tabla);
        Controls.Add(acciones);
        acciones.ResumeLayout(false);
        acciones.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
