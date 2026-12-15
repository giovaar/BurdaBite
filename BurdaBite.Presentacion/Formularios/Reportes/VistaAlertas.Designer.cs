#nullable enable

namespace BurdaBite.Formularios.Reportes;

partial class VistaAlertas
{
    private TabControl pestanas = null!;
    private FlowLayoutPanel acciones = null!;
    internal ComboBox filtro = null!;
    internal Button inventario = null!, gestionar = null!;
    internal Button actualizar = null!;
    internal TabPage stock = null!;
    internal TabPage pedidos = null!;

    private void InitializeComponent()
    {
        pestanas = new TabControl();
        acciones = new FlowLayoutPanel();
        actualizar = new Button();
        stock = new TabPage();
        pedidos = new TabPage();
        SuspendLayout();
        acciones.SuspendLayout();
        pestanas.SuspendLayout();
        
        pestanas.Name = "pestanas";
        pestanas.Dock = DockStyle.Fill;
        pestanas.TabPages.Add(stock);
        pestanas.TabPages.Add(pedidos);
        
        acciones.Name = "acciones";
        acciones.FlowDirection = FlowDirection.LeftToRight;
        acciones.WrapContents = true;
        acciones.Dock = DockStyle.Top;
        acciones.AutoSize = true;
        filtro = new ComboBox { AccessibleName = "Disponibilidad", DropDownStyle = ComboBoxStyle.DropDownList };
        inventario = new Button { Text = "Ir a inventario", AutoSize = true };
        gestionar = new Button { Text = "Gestionar pedidos", AutoSize = true };
        acciones.Controls.Add(filtro);
        acciones.Controls.Add(inventario);
        acciones.Controls.Add(gestionar);
        acciones.Controls.Add(actualizar);
        
        actualizar.Name = "actualizar";
        actualizar.Text = "Actualizar";
        actualizar.AutoSize = true;
        actualizar.Size = new Size(125, 36);
        actualizar.MinimumSize = new Size(45, 36);
        actualizar.FlatStyle = FlatStyle.Flat;
        actualizar.FlatAppearance.BorderSize = 0;
        actualizar.BackColor = Color.FromArgb(212, 175, 55);
        actualizar.ForeColor = Color.FromArgb(17, 17, 17);
        actualizar.TextAlign = ContentAlignment.MiddleCenter;
        actualizar.UseVisualStyleBackColor = false;
        actualizar.Padding = new Padding(8, 0, 8, 0);
        actualizar.Cursor = Cursors.Hand;
        actualizar.Click += AlActualizar;
        
        stock.Name = "stock";
        stock.Text = "Agotados y stock bajo";
        stock.UseVisualStyleBackColor = true;
        
        pedidos.Name = "pedidos";
        pedidos.Text = "Pedidos demorados (30 min)";
        pedidos.UseVisualStyleBackColor = true;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(930, 550);
        Name = "VistaAlertas";
        Controls.Add(pestanas);
        Controls.Add(acciones);
        pestanas.ResumeLayout(false);
        pestanas.PerformLayout();
        acciones.ResumeLayout(false);
        acciones.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
