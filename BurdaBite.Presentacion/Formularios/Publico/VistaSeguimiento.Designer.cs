#nullable enable

namespace BurdaBite.Formularios.Publico;

partial class VistaSeguimiento
{
    internal Label tituloSeguimiento = null!;
    internal Label totalSeguimiento = null!;
    private Label etiquetaCodigo = null!;
    internal TextBox codigo = null!;
    internal Button comprobante = null!;
    internal Button imprimirComprobante = null!;
    internal Button actualizar = null!;
    internal Button copiarCodigo = null!;
    internal Button guardarPdf = null!;
    internal Label resumenProductos = null!;
    private Button consultar = null!;
    internal Label resultado = null!;
    internal FlowLayoutPanel estadosSeguimiento = null!;
    private Label descripcionSeguimiento = null!;

    private FlowLayoutPanel panel = null!;

    private void InitializeComponent()
    {
        tituloSeguimiento = new Label();
        totalSeguimiento = new Label();
        etiquetaCodigo = new Label();
        codigo = new TextBox();
        consultar = new Button();
        resultado = new Label();
        estadosSeguimiento = new FlowLayoutPanel();
        descripcionSeguimiento = new Label();
        panel = new FlowLayoutPanel();
        panel.SuspendLayout();
        SuspendLayout();
        
        tituloSeguimiento.Name = "tituloSeguimiento";
        tituloSeguimiento.Text = "Sigue tu pedido";
        tituloSeguimiento.AutoSize = true;
        tituloSeguimiento.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        tituloSeguimiento.ForeColor = Color.FromArgb(17, 17, 17);
        
        totalSeguimiento.Name = "totalSeguimiento";
        totalSeguimiento.Text = "";
        totalSeguimiento.AutoSize = true;

        descripcionSeguimiento.Name = "descripcionSeguimiento";
        descripcionSeguimiento.Text = "Ingresa el código entregado al confirmar para conocer el estado actual, sin crear una cuenta.";
        descripcionSeguimiento.AutoSize = true;
        descripcionSeguimiento.MaximumSize = new Size(680, 0);
        descripcionSeguimiento.ForeColor = Color.FromArgb(75, 85, 99);
        descripcionSeguimiento.Margin = new Padding(3, 2, 3, 14);
        
        etiquetaCodigo.Name = "etiquetaCodigo";
        etiquetaCodigo.Text = "Código privado";
        etiquetaCodigo.AutoSize = true;
        
        codigo.Name = "codigo";
        codigo.Size = new Size(510, 25);
        codigo.Font = new Font("Segoe UI", 11F);
        codigo.MaxLength = 64;
        codigo.PlaceholderText = "Código privado del pedido";
        codigo.Margin = new Padding(0, 4, 0, 10);
        
        consultar.Name = "consultar";
        consultar.Text = "Consultar estado";
        consultar.AutoSize = true;
        consultar.Size = new Size(125, 36);
        consultar.MinimumSize = new Size(150, 42);
        consultar.FlatStyle = FlatStyle.Flat;
        consultar.FlatAppearance.BorderSize = 0;
        consultar.BackColor = Color.FromArgb(212, 175, 55);
        consultar.ForeColor = Color.FromArgb(17, 17, 17);
        consultar.TextAlign = ContentAlignment.MiddleCenter;
        consultar.UseVisualStyleBackColor = false;
        consultar.Padding = new Padding(8, 0, 8, 0);
        consultar.Cursor = Cursors.Hand;
        consultar.Click += EmitirAlConsultar;
        
        resultado.Name = "resultado";
        resultado.Text = "";
        resultado.AutoSize = true;
        resultado.MaximumSize = new Size(520, 0);
        resultado.BackColor = Color.White;
        resultado.Padding = new Padding(16);
        resultado.Margin = new Padding(0, 16, 0, 10);
        resultado.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        resultado.Visible = false;

        estadosSeguimiento.Name = "estadosSeguimiento";
        estadosSeguimiento.AutoSize = true;
        estadosSeguimiento.WrapContents = true;
        estadosSeguimiento.FlowDirection = FlowDirection.LeftToRight;
        estadosSeguimiento.Margin = new Padding(0);
        estadosSeguimiento.Padding = new Padding(0);
        estadosSeguimiento.Visible = false;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(1060, 600);
        Name = "VistaSeguimiento";
        panel.Controls.Add(tituloSeguimiento);
        panel.Controls.Add(descripcionSeguimiento);
        panel.Controls.Add(totalSeguimiento);
        panel.Controls.Add(etiquetaCodigo);
        panel.Controls.Add(codigo);
        panel.Controls.Add(consultar);
        actualizar = new Button { Text = "Actualizar estado", AutoSize = true, Enabled = false };
        copiarCodigo = new Button { Text = "Copiar código", AutoSize = true, Enabled = false };
        comprobante = new Button { Text = "Ver comprobante", AutoSize = true, Enabled = false };
        imprimirComprobante = new Button { Text = "Imprimir comprobante", AutoSize = true, Enabled = false };
        guardarPdf = new Button { Text = "Guardar PDF", AutoSize = true, Enabled = false };
        var accionesComprobante = new FlowLayoutPanel { AutoSize = true, WrapContents = true, Dock = DockStyle.Fill };
        accionesComprobante.Controls.Add(actualizar);
        accionesComprobante.Controls.Add(copiarCodigo);
        accionesComprobante.Controls.Add(comprobante);
        accionesComprobante.Controls.Add(imprimirComprobante);
        accionesComprobante.Controls.Add(guardarPdf);
        panel.Controls.Add(accionesComprobante);
        panel.Controls.Add(resultado);
        resumenProductos = new Label
        {
            Name = "resumenProductos", Text = "", AutoSize = true, MaximumSize = new Size(680, 0),
            BackColor = Color.White, Padding = new Padding(16), Margin = new Padding(0, 0, 0, 12), Visible = false
        };
        panel.Controls.Add(resumenProductos);
        panel.Controls.Add(estadosSeguimiento);
        panel.Name = "panel";
        panel.Dock = DockStyle.Fill;
        panel.AutoScroll = true;
        panel.FlowDirection = FlowDirection.TopDown;
        panel.WrapContents = false;
        panel.Padding = new Padding(16);
        Controls.Add(panel);
        panel.ResumeLayout(false);
        panel.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
