#nullable enable

namespace BurdaBite.Formularios.Reportes;

partial class FormularioImportacion
{
    internal Panel resultados = null!;
    private FlowLayoutPanel barra = null!;
    private Button importar = null!;

    internal Label descripcion = null!;
    private Button volver = null!;

    private void InitializeComponent()
    {
        resultados = new Panel();
        barra = new FlowLayoutPanel();
        importar = new Button();
        SuspendLayout();
        barra.SuspendLayout();
        
        resultados.Name = "resultados";
        resultados.Dock = DockStyle.Fill;
        
        barra.Name = "barra";
        barra.FlowDirection = FlowDirection.RightToLeft;
        barra.WrapContents = false;
        barra.Dock = DockStyle.Bottom;
        barra.Height = 50;
        barra.Controls.Add(importar);
        volver = new Button();
        volver.Name = "volver";
        volver.Text = "Cancelar";
        volver.AutoSize = true;
        volver.MinimumSize = new Size(105, 36);
        volver.DialogResult = DialogResult.Cancel;
        volver.FlatStyle = FlatStyle.Flat;
        volver.BackColor = Color.White;
        barra.Controls.Add(volver);
        AcceptButton = importar;
        CancelButton = volver;
        descripcion = new Label();
        descripcion.Name = "descripcion";
        descripcion.Text = "Vista previa · Revisa los productos antes de importar";
        descripcion.Dock = DockStyle.Top;
        descripcion.Height = 46;
        descripcion.Padding = new Padding(12);
        descripcion.BackColor = Color.White;
        
        importar.Name = "importar";
        importar.Text = "Importar todos";
        importar.AutoSize = true;
        importar.Size = new Size(125, 36);
        importar.MinimumSize = new Size(45, 36);
        importar.FlatStyle = FlatStyle.Flat;
        importar.FlatAppearance.BorderSize = 0;
        importar.BackColor = Color.FromArgb(212, 175, 55);
        importar.ForeColor = Color.FromArgb(17, 17, 17);
        importar.TextAlign = ContentAlignment.MiddleCenter;
        importar.UseVisualStyleBackColor = false;
        importar.Padding = new Padding(8, 0, 8, 0);
        importar.Cursor = Cursors.Hand;
        importar.Click += AlImportar;
        
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.FromArgb(242, 237, 228);
        ClientSize = new Size(850, 420);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Vista previa de importación";
        Name = "FormularioImportacion";
        Controls.Add(resultados);
        Controls.Add(barra);
        Controls.Add(descripcion);
        barra.ResumeLayout(false);
        barra.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
