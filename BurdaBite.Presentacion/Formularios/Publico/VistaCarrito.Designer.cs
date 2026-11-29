#nullable enable

namespace BurdaBite.Formularios.Publico;

partial class VistaCarrito
{
    private Label tituloCarrito = null!;
    private Label subtituloCarrito = null!;
    internal Label vacioCarrito = null!;
    internal FlowLayoutPanel lineasCarrito = null!;
    internal FlowLayoutPanel opcionesCarrito = null!;
    internal Label totalCarrito = null!;
    private Label etiquetaModalidad = null!;
    internal ComboBox modo = null!;
    private Label etiquetaNotas = null!;
    internal TextBox notas = null!;
    internal Button vaciar = null!;
    internal Button confirmar = null!;
    internal Button abandonar = null!;

    private TableLayoutPanel panel = null!;
    private Panel productos = null!;
    internal Label subtotales = null!;

    private void InitializeComponent()
    {
        tituloCarrito = new Label();
        subtituloCarrito = new Label();
        vacioCarrito = new Label();
        lineasCarrito = new FlowLayoutPanel();
        opcionesCarrito = new FlowLayoutPanel();
        totalCarrito = new Label();
        etiquetaModalidad = new Label();
        modo = new ComboBox();
        etiquetaNotas = new Label();
        notas = new TextBox();
        vaciar = new Button();
        confirmar = new Button();
        abandonar = new Button();
        panel = new TableLayoutPanel();
        productos = new Panel();
        subtotales = new Label();
        panel.SuspendLayout();
        SuspendLayout();
        opcionesCarrito.SuspendLayout();
        
        tituloCarrito.Name = "tituloCarrito";
        tituloCarrito.Text = "Tu carrito";
        tituloCarrito.AutoSize = true;
        tituloCarrito.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        tituloCarrito.ForeColor = Color.FromArgb(23, 23, 23);
        tituloCarrito.Margin = new Padding(0, 0, 0, 2);

        subtituloCarrito.Name = "subtituloCarrito";
        subtituloCarrito.Text = "Revisa las cantidades, elige la modalidad y confirma tu pedido.";
        subtituloCarrito.AutoSize = true;
        subtituloCarrito.ForeColor = Color.FromArgb(75, 85, 99);
        subtituloCarrito.Margin = new Padding(3, 0, 3, 12);
        
        vacioCarrito.Name = "vacioCarrito";
        vacioCarrito.Text = "Tu carrito está vacío.\nAbre el menú y agrega tu primer producto para comenzar.";
        vacioCarrito.Dock = DockStyle.Top;
        vacioCarrito.Padding = new Padding(24, 32, 24, 32);
        vacioCarrito.Margin = new Padding(12);
        vacioCarrito.BackColor = Color.White;
        vacioCarrito.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        vacioCarrito.AutoSize = true;
        
        lineasCarrito.Name = "lineasCarrito";
        lineasCarrito.FlowDirection = FlowDirection.TopDown;
        lineasCarrito.WrapContents = false;
        lineasCarrito.AutoScroll = true;
        lineasCarrito.Padding = new Padding(0, 0, 10, 0);
        lineasCarrito.Dock = DockStyle.Fill;
        
        opcionesCarrito.Name = "opcionesCarrito";
        opcionesCarrito.FlowDirection = FlowDirection.TopDown;
        opcionesCarrito.WrapContents = false;
        opcionesCarrito.Dock = DockStyle.Fill;
        opcionesCarrito.AutoScroll = true;
        opcionesCarrito.BackColor = Color.White;
        opcionesCarrito.Padding = new Padding(20, 22, 18, 18);
        opcionesCarrito.Controls.Add(subtotales);
        opcionesCarrito.Controls.Add(totalCarrito);
        subtotales.Name = "subtotales";
        subtotales.AutoSize = true;
        subtotales.MaximumSize = new Size(238, 0);
        subtotales.Margin = new Padding(4, 4, 4, 10);
        opcionesCarrito.Controls.Add(etiquetaModalidad);
        opcionesCarrito.Controls.Add(modo);
        opcionesCarrito.Controls.Add(etiquetaNotas);
        opcionesCarrito.Controls.Add(notas);
        opcionesCarrito.Controls.Add(vaciar);
        opcionesCarrito.Controls.Add(confirmar);
        opcionesCarrito.Controls.Add(abandonar);
        
        totalCarrito.Name = "totalCarrito";
        totalCarrito.Text = "Total estimado";
        totalCarrito.AutoSize = true;
        totalCarrito.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        totalCarrito.Margin = new Padding(4, 4, 4, 16);
        
        etiquetaModalidad.Name = "etiquetaModalidad";
        etiquetaModalidad.Text = "¿Cómo recibes tu pedido?";
        etiquetaModalidad.AutoSize = true;
        etiquetaModalidad.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        etiquetaModalidad.Margin = new Padding(3, 10, 3, 3);
        
        modo.Name = "modo";
        modo.Width = 238;
        modo.Margin = new Padding(3, 4, 3, 8);
        modo.DropDownStyle = ComboBoxStyle.DropDownList;
        modo.SelectedIndexChanged += EmitirAlCambiarModalidad;
        
        etiquetaNotas.Name = "etiquetaNotas";
        etiquetaNotas.Text = "Observaciones para cocina";
        etiquetaNotas.AutoSize = true;
        etiquetaNotas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        etiquetaNotas.Margin = new Padding(3, 8, 3, 3);
        
        notas.Name = "notas";
        notas.Size = new Size(238, 76);
        notas.Multiline = true;
        notas.ScrollBars = ScrollBars.Vertical;
        notas.Margin = new Padding(3, 4, 3, 12);
        notas.MaxLength = 500;
        notas.PlaceholderText = "Observaciones del pedido";
        notas.TextChanged += EmitirAlCambiarNotas;
        
        vaciar.Name = "vaciar";
        vaciar.Text = "Vaciar carrito";
        vaciar.AutoSize = true;
        vaciar.Size = new Size(125, 36);
        vaciar.MinimumSize = new Size(45, 36);
        vaciar.FlatStyle = FlatStyle.Flat;
        vaciar.FlatAppearance.BorderSize = 0;
        vaciar.BackColor = Color.FromArgb(255, 183, 3);
        vaciar.ForeColor = Color.FromArgb(23, 23, 23);
        vaciar.TextAlign = ContentAlignment.MiddleCenter;
        vaciar.UseVisualStyleBackColor = false;
        vaciar.Padding = new Padding(8, 0, 8, 0);
        vaciar.Cursor = Cursors.Hand;
        vaciar.Margin = new Padding(3, 4, 3, 8);
        vaciar.Click += EmitirAlVaciar;
        
        confirmar.Name = "confirmar";
        confirmar.Text = "Confirmar pedido";
        confirmar.AutoSize = true;
        confirmar.Size = new Size(125, 36);
        confirmar.MinimumSize = new Size(220, 46);
        confirmar.FlatStyle = FlatStyle.Flat;
        confirmar.FlatAppearance.BorderSize = 0;
        confirmar.BackColor = Color.FromArgb(255, 183, 3);
        confirmar.ForeColor = Color.FromArgb(23, 23, 23);
        confirmar.TextAlign = ContentAlignment.MiddleCenter;
        confirmar.UseVisualStyleBackColor = false;
        confirmar.Padding = new Padding(8, 0, 8, 0);
        confirmar.Cursor = Cursors.Hand;
        confirmar.Click += EmitirAlConfirmar;
        
        abandonar.Name = "abandonar";
        abandonar.Text = "Abandonar este intento";
        abandonar.AutoSize = true;
        abandonar.Size = new Size(125, 36);
        abandonar.MinimumSize = new Size(45, 36);
        abandonar.FlatStyle = FlatStyle.Flat;
        abandonar.FlatAppearance.BorderSize = 0;
        abandonar.BackColor = Color.FromArgb(255, 183, 3);
        abandonar.ForeColor = Color.FromArgb(23, 23, 23);
        abandonar.TextAlign = ContentAlignment.MiddleCenter;
        abandonar.UseVisualStyleBackColor = false;
        abandonar.Padding = new Padding(8, 0, 8, 0);
        abandonar.Cursor = Cursors.Hand;
        abandonar.Click += EmitirAlAbandonar;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(255, 248, 239);
        Size = new Size(1060, 600);
        Name = "VistaCarrito";
        panel.ColumnCount = 2;
        panel.RowCount = 3;
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 304F));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        panel.Padding = new Padding(12);
        panel.Controls.Add(tituloCarrito, 0, 0);
        panel.SetColumnSpan(tituloCarrito, 2);
        panel.Controls.Add(subtituloCarrito, 0, 1);
        panel.SetColumnSpan(subtituloCarrito, 2);
        productos.Name = "productos";
        productos.Dock = DockStyle.Fill;
        productos.Controls.Add(lineasCarrito);
        productos.Controls.Add(vacioCarrito);
        productos.Padding = new Padding(0, 0, 12, 0);
        panel.Controls.Add(productos, 0, 2);
        panel.Controls.Add(opcionesCarrito, 1, 2);
        opcionesCarrito.ResumeLayout(false);
        opcionesCarrito.PerformLayout();
        panel.Name = "panel";
        panel.Dock = DockStyle.Fill;
        panel.AutoScroll = false;
        Controls.Add(panel);
        panel.ResumeLayout(false);
        panel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
