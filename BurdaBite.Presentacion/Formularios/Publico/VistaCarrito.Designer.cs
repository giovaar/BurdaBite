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
    internal Panel resumenCarrito = null!;
    internal FlowLayoutPanel cierreCarrito = null!;
    internal ComboBox cliente = null!;
    internal TextBox telefono = null!;
    internal TextBox direccion = null!;
    internal Label etiquetaDireccion = null!;
    private Label etiquetaCliente = null!;
    private Label etiquetaTelefono = null!;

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
        resumenCarrito = new Panel();
        cierreCarrito = new FlowLayoutPanel();
        cliente = new ComboBox();
        telefono = new TextBox();
        direccion = new TextBox();
        etiquetaCliente = new Label();
        etiquetaTelefono = new Label();
        etiquetaDireccion = new Label();
        panel.SuspendLayout();
        SuspendLayout();
        opcionesCarrito.SuspendLayout();
        
        tituloCarrito.Name = "tituloCarrito";
        tituloCarrito.Text = "Tu carrito";
        tituloCarrito.AutoSize = true;
        tituloCarrito.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        tituloCarrito.ForeColor = Color.FromArgb(17, 17, 17);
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
        opcionesCarrito.Padding = new Padding(14, 12, 14, 8);
        opcionesCarrito.Controls.Add(subtotales);
        subtotales.Name = "subtotales";
        subtotales.AutoSize = true;
        subtotales.MaximumSize = new Size(238, 0);
        subtotales.Margin = new Padding(4, 4, 4, 10);
        opcionesCarrito.Controls.Add(etiquetaModalidad);
        opcionesCarrito.Controls.Add(modo);
        opcionesCarrito.Controls.Add(etiquetaCliente);
        opcionesCarrito.Controls.Add(cliente);
        opcionesCarrito.Controls.Add(etiquetaTelefono);
        opcionesCarrito.Controls.Add(telefono);
        opcionesCarrito.Controls.Add(etiquetaDireccion);
        opcionesCarrito.Controls.Add(direccion);
        opcionesCarrito.Controls.Add(etiquetaNotas);
        opcionesCarrito.Controls.Add(notas);
        opcionesCarrito.Controls.Add(vaciar);

        resumenCarrito.Name = "resumenCarrito";
        resumenCarrito.Dock = DockStyle.Fill;
        resumenCarrito.BackColor = Color.White;
        resumenCarrito.Controls.Add(opcionesCarrito);
        resumenCarrito.Controls.Add(cierreCarrito);
        cierreCarrito.Name = "cierreCarrito";
        cierreCarrito.Dock = DockStyle.Bottom;
        cierreCarrito.AutoSize = true;
        cierreCarrito.FlowDirection = FlowDirection.TopDown;
        cierreCarrito.WrapContents = false;
        cierreCarrito.Padding = new Padding(12, 8, 12, 12);
        cierreCarrito.BackColor = Color.FromArgb(242, 237, 228);
        cierreCarrito.Controls.Add(totalCarrito);
        cierreCarrito.Controls.Add(confirmar);
        cierreCarrito.Controls.Add(abandonar);
        abandonar.Visible = false;

        etiquetaCliente.Name = "etiquetaCliente";
        etiquetaCliente.Text = "Cliente (opcional)";
        etiquetaCliente.AutoSize = true;
        cliente.Name = "cliente";
        cliente.DropDownStyle = ComboBoxStyle.DropDown;
        cliente.MaxLength = 100;
        cliente.AccessibleName = "Nombre del cliente o Consumidor final";
        etiquetaTelefono.Name = "etiquetaTelefono";
        etiquetaTelefono.Text = "Teléfono (obligatorio para Delivery)";
        etiquetaTelefono.AutoSize = true;
        telefono.Name = "telefono";
        telefono.MaxLength = 25;
        telefono.AccessibleName = "Teléfono del pedido";
        etiquetaDireccion.Name = "etiquetaDireccion";
        etiquetaDireccion.Text = "Dirección de entrega";
        etiquetaDireccion.AutoSize = true;
        etiquetaDireccion.Visible = false;
        direccion.Name = "direccion";
        direccion.MaxLength = 250;
        direccion.AccessibleName = "Dirección de entrega";
        direccion.Visible = false;
        
        totalCarrito.Name = "totalCarrito";
        totalCarrito.Text = "Total estimado";
        totalCarrito.AutoSize = true;
        totalCarrito.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        totalCarrito.Margin = new Padding(3, 0, 3, 6);
        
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
        notas.Size = new Size(238, 54);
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
        vaciar.BackColor = Color.FromArgb(212, 175, 55);
        vaciar.ForeColor = Color.FromArgb(17, 17, 17);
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
        confirmar.BackColor = Color.FromArgb(212, 175, 55);
        confirmar.ForeColor = Color.FromArgb(17, 17, 17);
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
        abandonar.BackColor = Color.FromArgb(212, 175, 55);
        abandonar.ForeColor = Color.FromArgb(17, 17, 17);
        abandonar.TextAlign = ContentAlignment.MiddleCenter;
        abandonar.UseVisualStyleBackColor = false;
        abandonar.Padding = new Padding(8, 0, 8, 0);
        abandonar.Cursor = Cursors.Hand;
        abandonar.Click += EmitirAlAbandonar;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(1060, 600);
        Name = "VistaCarrito";
        panel.ColumnCount = 2;
        panel.RowCount = 3;
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 324F));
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
        panel.Controls.Add(resumenCarrito, 1, 2);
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
