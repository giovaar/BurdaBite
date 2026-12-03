#nullable enable

namespace BurdaBite.Formularios.Administracion;

partial class FormularioEditor
{
    private Panel contenido = null!;
    private FlowLayoutPanel acciones = null!;
    private Button aceptar = null!;
    private Button cancelar = null!;

    private void InitializeComponent()
    {
        contenido = new Panel();
        acciones = new FlowLayoutPanel();
        aceptar = new Button();
        SuspendLayout();
        acciones.SuspendLayout();
        
        contenido.Name = "contenido";
        contenido.Dock = DockStyle.Fill;
        
        acciones.Name = "acciones";
        acciones.FlowDirection = FlowDirection.RightToLeft;
        acciones.WrapContents = false;
        acciones.Dock = DockStyle.Bottom;
        acciones.Height = 54;
        acciones.Padding = new Padding(10, 4, 10, 4);
        acciones.Controls.Add(aceptar);
        
        aceptar.Name = "aceptar";
        aceptar.Text = "Guardar";
        aceptar.AutoSize = true;
        aceptar.Size = new Size(125, 36);
        aceptar.MinimumSize = new Size(45, 36);
        aceptar.FlatStyle = FlatStyle.Flat;
        aceptar.FlatAppearance.BorderSize = 0;
        aceptar.BackColor = Color.FromArgb(212, 175, 55);
        aceptar.ForeColor = Color.FromArgb(17, 17, 17);
        aceptar.TextAlign = ContentAlignment.MiddleCenter;
        aceptar.UseVisualStyleBackColor = false;
        aceptar.Padding = new Padding(8, 0, 8, 0);
        aceptar.Cursor = Cursors.Hand;
        aceptar.Click += AlGuardar;
        
        cancelar = new Button();
        cancelar.Name = "cancelar";
        cancelar.Text = "Cancelar";
        cancelar.AutoSize = true;
        cancelar.Size = new Size(125, 36);
        cancelar.MinimumSize = new Size(45, 36);
        cancelar.FlatStyle = FlatStyle.Flat;
        cancelar.FlatAppearance.BorderSize = 0;
        cancelar.BackColor = Color.FromArgb(255, 229, 232);
        cancelar.ForeColor = Color.FromArgb(124, 26, 36);
        cancelar.TextAlign = ContentAlignment.MiddleCenter;
        cancelar.UseVisualStyleBackColor = false;
        cancelar.Padding = new Padding(8, 0, 8, 0);
        cancelar.Cursor = Cursors.Hand;
        cancelar.DialogResult = DialogResult.Cancel;
        acciones.Controls.Add(cancelar);
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        ClientSize = new Size(590, 460);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Editar registro";
        MinimizeBox = false;
        AcceptButton = aceptar;
        Name = "FormularioEditor";
        Controls.Add(contenido);
        Controls.Add(acciones);
        acciones.ResumeLayout(false);
        acciones.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
