#nullable enable

namespace BurdaBite.Controles;

partial class VistaRegistros
{
    internal DataGridView tabla = null!;
    private FlowLayoutPanel filtros = null!;
    private Button botonnuevo = null!;
    private Button botoneditar = null!;
    internal Button botonestado = null!;
    internal Button botonextra = null!;
    internal Button reponer = null!;
    internal CheckBox desactivados = null!;
    internal TextBox entrada = null!;
    internal ComboBox categoria = null!;
    internal ComboBox disponibilidad = null!;

    private void InitializeComponent()
    {
        tabla = new DataGridView();
        filtros = new FlowLayoutPanel();
        botonnuevo = new Button();
        botoneditar = new Button();
        botonestado = new Button();
        botonextra = new Button();
        reponer = new Button();
        desactivados = new CheckBox();
        entrada = new TextBox();
        categoria = new ComboBox();
        disponibilidad = new ComboBox();
        SuspendLayout();
        filtros.SuspendLayout();
        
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
        
        filtros.Name = "filtros";
        filtros.FlowDirection = FlowDirection.LeftToRight;
        filtros.WrapContents = true;
        filtros.Dock = DockStyle.Top;
        filtros.AutoSize = true;
        filtros.Controls.Add(botonnuevo);
        filtros.Controls.Add(botoneditar);
        filtros.Controls.Add(botonestado);
        filtros.Controls.Add(botonextra);
        filtros.Controls.Add(reponer);
        filtros.Controls.Add(desactivados);
        filtros.Controls.Add(entrada);
        filtros.Controls.Add(categoria);
        filtros.Controls.Add(disponibilidad);

        reponer.Name = "reponer";
        reponer.Text = "Reponer existencias";
        reponer.AutoSize = true;
        reponer.MinimumSize = new Size(150, 36);
        reponer.Visible = false;

        disponibilidad.Name = "disponibilidad";
        disponibilidad.DropDownStyle = ComboBoxStyle.DropDownList;
        disponibilidad.Width = 180;
        disponibilidad.AccessibleName = "Disponibilidad del producto";
        disponibilidad.Visible = false;

        categoria.Name = "categoria";
        categoria.DropDownStyle = ComboBoxStyle.DropDownList;
        categoria.Width = 190;
        categoria.Visible = false;
        
        botonnuevo.Name = "botonnuevo";
        botonnuevo.Text = "Nuevo";
        botonnuevo.AutoSize = true;
        botonnuevo.Size = new Size(125, 36);
        botonnuevo.MinimumSize = new Size(45, 36);
        botonnuevo.FlatStyle = FlatStyle.Flat;
        botonnuevo.FlatAppearance.BorderSize = 0;
        botonnuevo.BackColor = Color.FromArgb(212, 175, 55);
        botonnuevo.ForeColor = Color.FromArgb(17, 17, 17);
        botonnuevo.TextAlign = ContentAlignment.MiddleCenter;
        botonnuevo.UseVisualStyleBackColor = false;
        botonnuevo.Padding = new Padding(8, 0, 8, 0);
        botonnuevo.Cursor = Cursors.Hand;
        botonnuevo.Click += Alnuevo;
        
        botoneditar.Name = "botoneditar";
        botoneditar.Text = "Editar";
        botoneditar.AutoSize = true;
        botoneditar.Size = new Size(125, 36);
        botoneditar.MinimumSize = new Size(45, 36);
        botoneditar.FlatStyle = FlatStyle.Flat;
        botoneditar.FlatAppearance.BorderSize = 0;
        botoneditar.BackColor = Color.FromArgb(212, 175, 55);
        botoneditar.ForeColor = Color.FromArgb(17, 17, 17);
        botoneditar.TextAlign = ContentAlignment.MiddleCenter;
        botoneditar.UseVisualStyleBackColor = false;
        botoneditar.Padding = new Padding(8, 0, 8, 0);
        botoneditar.Cursor = Cursors.Hand;
        botoneditar.Click += Aleditar;
        
        botonestado.Name = "botonestado";
        botonestado.Text = "Desactivar / Reactivar";
        botonestado.AutoSize = true;
        botonestado.Size = new Size(125, 36);
        botonestado.MinimumSize = new Size(45, 36);
        botonestado.FlatStyle = FlatStyle.Flat;
        botonestado.FlatAppearance.BorderSize = 0;
        botonestado.BackColor = Color.FromArgb(212, 175, 55);
        botonestado.ForeColor = Color.FromArgb(17, 17, 17);
        botonestado.TextAlign = ContentAlignment.MiddleCenter;
        botonestado.UseVisualStyleBackColor = false;
        botonestado.Padding = new Padding(8, 0, 8, 0);
        botonestado.Cursor = Cursors.Hand;
        botonestado.Click += Alestado;
        
        botonextra.Name = "botonextra";
        botonextra.Text = "Acción adicional";
        botonextra.AutoSize = true;
        botonextra.Size = new Size(125, 36);
        botonextra.MinimumSize = new Size(45, 36);
        botonextra.FlatStyle = FlatStyle.Flat;
        botonextra.FlatAppearance.BorderSize = 0;
        botonextra.BackColor = Color.FromArgb(212, 175, 55);
        botonextra.ForeColor = Color.FromArgb(17, 17, 17);
        botonextra.TextAlign = ContentAlignment.MiddleCenter;
        botonextra.UseVisualStyleBackColor = false;
        botonextra.Padding = new Padding(8, 0, 8, 0);
        botonextra.Cursor = Cursors.Hand;
        botonextra.Click += Alextra;
        
        desactivados.Name = "desactivados";
        desactivados.Text = "Mostrar desactivados";
        desactivados.AutoSize = true;
        desactivados.Margin = new Padding(8, 10, 3, 3);
        
        entrada.Name = "entrada";
        entrada.Size = new Size(135, 25);
        entrada.Margin = new Padding(10, 8, 3, 3);
        entrada.PlaceholderText = "Buscar";
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        Size = new Size(930, 550);
        Name = "VistaRegistros";
        Controls.Add(tabla);
        Controls.Add(filtros);
        filtros.ResumeLayout(false);
        filtros.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
