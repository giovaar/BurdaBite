namespace BurdaBite.Formularios.Reportes;

public sealed partial class VistaMetas : UserControl
{
    public VistaMetas()
    {
        InitializeComponent();
        lista.SizeChanged += (_, _) => Ajustar();
    }

    internal void Ajustar()
    {
        if (lista.IsDisposed) return;
        int ancho = Math.Min(900, Math.Max(260, lista.ClientSize.Width - lista.Padding.Horizontal - 12));
        foreach (var fila in lista.Controls.OfType<FlowLayoutPanel>())
        {
            fila.Width = ancho;
            fila.MaximumSize = new Size(ancho, 0);
            foreach (Control control in fila.Controls)
            {
                if (control is Label etiqueta) etiqueta.MaximumSize = new Size(Math.Max(220, ancho - fila.Padding.Horizontal - 8), 0);
                if (control is ProgressBar progreso) progreso.Width = Math.Max(220, ancho - fila.Padding.Horizontal - 8);
            }
        }
    }

    internal event EventHandler? Nueva;
    private void AlNueva(object? sender, EventArgs e) => Nueva?.Invoke(this, e);
}
