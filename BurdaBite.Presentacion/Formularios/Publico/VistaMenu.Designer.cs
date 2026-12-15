#nullable enable

namespace BurdaBite.Formularios.Publico;

partial class VistaMenu
{
    internal FlowLayoutPanel tarjetas = null!;
    internal FlowLayoutPanel filtro = null!;
    internal Label carga = null!;
    private Label tituloMenu = null!;
    private Label descripcionMenu = null!;
    internal TextBox busqueda = null!;
    internal ComboBox categoria = null!;
    internal CheckBox verNoDisponibles = null!;

    private TableLayoutPanel cuerpo = null!;
    private FlowLayoutPanel panelPedido = null!;
    private Label tituloPedido = null!;
    internal Label resumenPedido = null!;
    internal Button continuar = null!;

    private void InitializeComponent()
    {
        tarjetas = new FlowLayoutPanel();
        filtro = new FlowLayoutPanel();
        carga = new Label();
        tituloMenu = new Label();
        descripcionMenu = new Label();
        busqueda = new TextBox();
        categoria = new ComboBox();
        verNoDisponibles = new CheckBox();
        cuerpo = new TableLayoutPanel();
        panelPedido = new FlowLayoutPanel();
        tituloPedido = new Label();
        resumenPedido = new Label();
        continuar = new Button();

        cuerpo.Name = "cuerpo";
        cuerpo.Dock = DockStyle.Fill;
        cuerpo.ColumnCount = 2;
        cuerpo.RowCount = 1;
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cuerpo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 248F));
        cuerpo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        cuerpo.Controls.Add(tarjetas, 0, 0);
        cuerpo.Controls.Add(panelPedido, 1, 0);

        panelPedido.Name = "panelPedido";
        panelPedido.Dock = DockStyle.Fill;
        panelPedido.BackColor = Color.FromArgb(17, 17, 17);
        panelPedido.ForeColor = Color.White;
        panelPedido.FlowDirection = FlowDirection.TopDown;
        panelPedido.WrapContents = false;
        panelPedido.AutoScroll = true;
        panelPedido.Padding = new Padding(18, 24, 14, 16);
        panelPedido.Controls.Add(tituloPedido);
        panelPedido.Controls.Add(resumenPedido);
        panelPedido.Controls.Add(continuar);

        tituloPedido.Name = "tituloPedido";
        tituloPedido.Text = "Tu pedido";
        tituloPedido.AutoSize = true;
        tituloPedido.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        resumenPedido.Name = "resumenPedido";
        resumenPedido.Text = "Elige un producto para empezar.";
        resumenPedido.AutoSize = true;
        resumenPedido.MaximumSize = new Size(200, 0);
        resumenPedido.Font = new Font("Segoe UI", 11F);
        resumenPedido.Margin = new Padding(4, 12, 4, 16);
        continuar.Name = "continuar";
        continuar.Text = "Ver carrito";
        continuar.MinimumSize = new Size(198, 44);
        continuar.AutoSize = true;
        continuar.FlatStyle = FlatStyle.Flat;
        continuar.FlatAppearance.BorderSize = 0;
        continuar.BackColor = Color.FromArgb(212, 175, 55);
        continuar.ForeColor = Color.FromArgb(17, 17, 17);
        continuar.UseVisualStyleBackColor = false;
        continuar.Enabled = false;

        SuspendLayout();
        filtro.SuspendLayout();
        
        tarjetas.Name = "tarjetas";
        tarjetas.FlowDirection = FlowDirection.LeftToRight;
        tarjetas.WrapContents = true;
        tarjetas.Dock = DockStyle.Fill;
        tarjetas.AutoScroll = true;
        tarjetas.Padding = new Padding(4, 14, 4, 4);
        
        filtro.Name = "filtro";
        filtro.FlowDirection = FlowDirection.LeftToRight;
        filtro.WrapContents = true;
        filtro.Padding = new Padding(4, 4, 8, 10);
        filtro.Dock = DockStyle.Top;
        filtro.AutoSize = true;
        filtro.Controls.Add(tituloMenu);
        filtro.Controls.Add(descripcionMenu);
        filtro.SetFlowBreak(tituloMenu, true);
        filtro.SetFlowBreak(descripcionMenu, true);
        filtro.Controls.Add(busqueda);
        filtro.Controls.Add(categoria);
        filtro.Controls.Add(verNoDisponibles);
        
        carga.Name = "carga";
        carga.Text = "";
        carga.AutoSize = true;
        carga.Dock = DockStyle.Top;
        
        tituloMenu.Name = "tituloMenu";
        tituloMenu.Text = "Menú";
        tituloMenu.AutoSize = true;
        tituloMenu.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        tituloMenu.ForeColor = Color.FromArgb(17, 17, 17);
        tituloMenu.Margin = new Padding(0, 0, 0, 4);

        descripcionMenu.Name = "descripcionMenu";
        descripcionMenu.Text = "Elige tus favoritos y arma tu pedido.";
        descripcionMenu.AutoSize = true;
        descripcionMenu.MaximumSize = new Size(360, 0);
        descripcionMenu.ForeColor = Color.FromArgb(75, 85, 99);
        descripcionMenu.Margin = new Padding(3, 2, 18, 8);
        
        busqueda.Name = "busqueda";
        busqueda.Size = new Size(240, 30);
        busqueda.Margin = new Padding(3, 6, 10, 4);
        busqueda.PlaceholderText = "Buscar por nombre o código";
        busqueda.AccessibleName = "Buscar por nombre o código";
        busqueda.TextChanged += EmitirAlFiltrarProductos;
        
        categoria.Name = "categoria";
        categoria.Width = 184;
        categoria.Margin = new Padding(3, 6, 3, 4);
        categoria.DropDownStyle = ComboBoxStyle.DropDownList;
        categoria.AccessibleName = "Filtrar por categoría";
        categoria.SelectedIndexChanged += EmitirAlFiltrarProductos;

        verNoDisponibles.Name = "verNoDisponibles";
        verNoDisponibles.Text = "Ver no disponibles";
        verNoDisponibles.AutoSize = true;
        verNoDisponibles.Checked = true;
        verNoDisponibles.Margin = new Padding(10, 8, 3, 4);
        verNoDisponibles.CheckedChanged += EmitirAlFiltrarProductos;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(1060, 600);
        Name = "VistaMenu";
        Controls.Add(cuerpo);
        Controls.Add(filtro);
        Controls.Add(carga);
        filtro.ResumeLayout(false);
        filtro.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
