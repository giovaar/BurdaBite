#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class VistaInventario
{
    private TabControl pestanas = null!;
    private FlowLayoutPanel acciones = null!;
    internal Button registrar = null!;
    internal Button insumos = null!;
    internal TabPage existencias = null!;
    internal TabPage movimientos = null!;
    internal DataGridView productos = null!;
    internal DataGridView historial = null!;

    private void InitializeComponent()
    {
        pestanas = new TabControl();
        acciones = new FlowLayoutPanel();
        registrar = new Button();
        insumos = new Button { Text = "Insumos y recetas", AutoSize = true };
        existencias = new TabPage();
        movimientos = new TabPage();
        productos = new DataGridView();
        historial = new DataGridView();
        SuspendLayout();
        acciones.SuspendLayout();
        pestanas.SuspendLayout();
        existencias.SuspendLayout();
        movimientos.SuspendLayout();
        
        pestanas.Name = "pestanas";
        pestanas.Dock = DockStyle.Fill;
        pestanas.TabPages.Add(existencias);
        pestanas.TabPages.Add(movimientos);
        
        acciones.Name = "acciones";
        acciones.FlowDirection = FlowDirection.LeftToRight;
        acciones.WrapContents = true;
        acciones.Dock = DockStyle.Top;
        acciones.AutoSize = true;
        acciones.Controls.Add(registrar);
        acciones.Controls.Add(insumos);
        
        registrar.Name = "registrar";
        registrar.Text = "Registrar movimiento";
        registrar.AutoSize = true;
        registrar.Size = new Size(125, 36);
        registrar.MinimumSize = new Size(45, 36);
        registrar.FlatStyle = FlatStyle.Flat;
        registrar.FlatAppearance.BorderSize = 0;
        registrar.BackColor = Color.FromArgb(212, 175, 55);
        registrar.ForeColor = Color.FromArgb(17, 17, 17);
        registrar.TextAlign = ContentAlignment.MiddleCenter;
        registrar.UseVisualStyleBackColor = false;
        registrar.Padding = new Padding(8, 0, 8, 0);
        registrar.Cursor = Cursors.Hand;
        registrar.Click += AlRegistrar;
        
        existencias.Name = "existencias";
        existencias.Text = "Existencias";
        existencias.UseVisualStyleBackColor = true;
        existencias.Controls.Add(productos);
        
        movimientos.Name = "movimientos";
        movimientos.Text = "Historial";
        movimientos.UseVisualStyleBackColor = true;
        movimientos.Controls.Add(historial);
        
        productos.Name = "productos";
        productos.Dock = DockStyle.Fill;
        productos.ReadOnly = true;
        productos.AllowUserToAddRows = false;
        productos.AllowUserToDeleteRows = false;
        productos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        productos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        productos.MultiSelect = false;
        productos.RowHeadersVisible = false;
        productos.BackgroundColor = Color.White;
        productos.BorderStyle = BorderStyle.None;
        
        historial.Name = "historial";
        historial.Dock = DockStyle.Fill;
        historial.ReadOnly = true;
        historial.AllowUserToAddRows = false;
        historial.AllowUserToDeleteRows = false;
        historial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        historial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        historial.MultiSelect = false;
        historial.RowHeadersVisible = false;
        historial.BackgroundColor = Color.White;
        historial.BorderStyle = BorderStyle.None;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(930, 550);
        Name = "VistaInventario";
        Controls.Add(pestanas);
        Controls.Add(acciones);
        movimientos.ResumeLayout(false);
        movimientos.PerformLayout();
        existencias.ResumeLayout(false);
        existencias.PerformLayout();
        pestanas.ResumeLayout(false);
        pestanas.PerformLayout();
        acciones.ResumeLayout(false);
        acciones.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
