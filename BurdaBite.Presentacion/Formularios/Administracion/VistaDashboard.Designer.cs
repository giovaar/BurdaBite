#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class VistaDashboard
{
    private FlowLayoutPanel panel = null!;
    internal Label resumenOperativo = null!;
    private FlowLayoutPanel accesos = null!;
    internal Button irPedidos = null!;
    internal Button irCocina = null!;
    internal Button irInventario = null!;
    internal FlowLayoutPanel indicadores = null!;
    private Label tituloVentas = null!;
    internal Panel ventas = null!;
    private Label tituloProductos = null!;
    internal Label mejoresProductos = null!;

    internal Label alertasRecientes = null!;

    private void InitializeComponent()
    {
        panel = new FlowLayoutPanel();
        resumenOperativo = new Label();
        accesos = new FlowLayoutPanel();
        irPedidos = new Button();
        irCocina = new Button();
        irInventario = new Button();
        indicadores = new FlowLayoutPanel();
        tituloVentas = new Label();
        ventas = new Panel();
        tituloProductos = new Label();
        mejoresProductos = new Label();
        alertasRecientes = new Label();
        SuspendLayout();
        panel.SuspendLayout();
        accesos.SuspendLayout();
        
        panel.Name = "panel";
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;
        panel.Dock = DockStyle.Fill;
        panel.AutoScroll = true;
        panel.Controls.Add(resumenOperativo);
        panel.Controls.Add(accesos);
        panel.Controls.Add(indicadores);
        panel.Controls.Add(tituloVentas);
        panel.Controls.Add(ventas);
        panel.Controls.Add(tituloProductos);
        panel.Controls.Add(mejoresProductos);
        panel.Controls.Add(alertasRecientes);
        alertasRecientes.Name = "alertasRecientes";
        alertasRecientes.AutoSize = true;
        alertasRecientes.BackColor = Color.White;
        alertasRecientes.Padding = new Padding(12);
        alertasRecientes.Margin = new Padding(4, 12, 4, 12);

        resumenOperativo.Name = "resumenOperativo";
        resumenOperativo.Text = "Resumen operativo del día y accesos para continuar el trabajo.";
        resumenOperativo.AutoSize = true;
        resumenOperativo.ForeColor = Color.FromArgb(75, 85, 99);
        resumenOperativo.Margin = new Padding(3, 0, 3, 12);
        
        accesos.Name = "accesos";
        accesos.FlowDirection = FlowDirection.LeftToRight;
        accesos.WrapContents = true;
        accesos.AutoSize = true;
        accesos.Margin = new Padding(0, 0, 0, 14);
        accesos.Controls.Add(irPedidos);
        accesos.Controls.Add(irCocina);
        accesos.Controls.Add(irInventario);
        
        irPedidos.Name = "irPedidos";
        irPedidos.Text = "Revisar pedidos";
        irPedidos.AutoSize = true;
        irPedidos.Size = new Size(125, 36);
        irPedidos.MinimumSize = new Size(45, 36);
        irPedidos.FlatStyle = FlatStyle.Flat;
        irPedidos.FlatAppearance.BorderSize = 0;
        irPedidos.BackColor = Color.FromArgb(212, 175, 55);
        irPedidos.ForeColor = Color.FromArgb(17, 17, 17);
        irPedidos.TextAlign = ContentAlignment.MiddleCenter;
        irPedidos.UseVisualStyleBackColor = false;
        irPedidos.Padding = new Padding(8, 0, 8, 0);
        irPedidos.Cursor = Cursors.Hand;
        irPedidos.Click += AlPedidos;
        
        irCocina.Name = "irCocina";
        irCocina.Text = "Abrir cocina";
        irCocina.Visible = false;
        irCocina.AutoSize = true;
        irCocina.Size = new Size(125, 36);
        irCocina.MinimumSize = new Size(45, 36);
        irCocina.FlatStyle = FlatStyle.Flat;
        irCocina.FlatAppearance.BorderSize = 0;
        irCocina.BackColor = Color.FromArgb(212, 175, 55);
        irCocina.ForeColor = Color.FromArgb(17, 17, 17);
        irCocina.TextAlign = ContentAlignment.MiddleCenter;
        irCocina.UseVisualStyleBackColor = false;
        irCocina.Padding = new Padding(8, 0, 8, 0);
        irCocina.Cursor = Cursors.Hand;
        irCocina.Click += AlCocina;
        
        irInventario.Name = "irInventario";
        irInventario.Text = "Actualizar inventario";
        irInventario.AutoSize = true;
        irInventario.Size = new Size(125, 36);
        irInventario.MinimumSize = new Size(45, 36);
        irInventario.FlatStyle = FlatStyle.Flat;
        irInventario.FlatAppearance.BorderSize = 0;
        irInventario.BackColor = Color.FromArgb(212, 175, 55);
        irInventario.ForeColor = Color.FromArgb(17, 17, 17);
        irInventario.TextAlign = ContentAlignment.MiddleCenter;
        irInventario.UseVisualStyleBackColor = false;
        irInventario.Padding = new Padding(8, 0, 8, 0);
        irInventario.Cursor = Cursors.Hand;
        irInventario.Click += AlInventario;
        
        indicadores.Name = "indicadores";
        indicadores.FlowDirection = FlowDirection.LeftToRight;
        indicadores.WrapContents = true;
        indicadores.Size = new Size(850, 100);
        indicadores.AutoSize = true;
        indicadores.MaximumSize = new Size(850, 0);
        indicadores.Margin = new Padding(0, 0, 0, 12);
        
        tituloVentas.Name = "tituloVentas";
        tituloVentas.Text = "Ventas netas por día · Últimos 7 días";
        tituloVentas.AutoSize = true;
        tituloVentas.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        tituloVentas.Padding = new Padding(0, 0, 0, 4);
        tituloVentas.Margin = new Padding(3, 8, 3, 6);
        
        ventas.Name = "ventas";
        ventas.Dock = DockStyle.None;
        ventas.Size = new Size(850, 258);
        ventas.BackColor = Color.White;
        ventas.Margin = new Padding(3, 0, 3, 12);
        
        tituloProductos.Name = "tituloProductos";
        tituloProductos.Text = "Productos con mayor venta neta";
        tituloProductos.AutoSize = true;
        tituloProductos.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        tituloProductos.Margin = new Padding(3, 8, 3, 6);
        
        mejoresProductos.Name = "mejoresProductos";
        mejoresProductos.Text = "No hay ventas en el periodo.";
        mejoresProductos.AutoSize = true;
        mejoresProductos.BackColor = Color.White;
        mejoresProductos.Padding = new Padding(14);
        mejoresProductos.MaximumSize = new Size(850, 0);
        mejoresProductos.Margin = new Padding(4, 0, 4, 8);
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(930, 550);
        Name = "VistaDashboard";
        Controls.Add(panel);
        accesos.ResumeLayout(false);
        accesos.PerformLayout();
        panel.ResumeLayout(false);
        panel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
