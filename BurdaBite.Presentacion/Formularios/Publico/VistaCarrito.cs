namespace BurdaBite.Formularios.Publico;

public sealed partial class VistaCarrito : UserControl
{
    public VistaCarrito()
    {
        InitializeComponent();
        SizeChanged += (_, _) => Ajustar();
        opcionesCarrito.SizeChanged += (_, _) => Ajustar();
        cierreCarrito.SizeChanged += (_, _) => Ajustar();
        lineasCarrito.SizeChanged += (_, _) => Ajustar();
    }

    internal void Ajustar()
    {
        if (opcionesCarrito.IsDisposed || lineasCarrito.IsDisposed) return;
        int anchoOpciones = Math.Max(180, opcionesCarrito.ClientSize.Width - opcionesCarrito.Padding.Horizontal - 8);
        foreach (Control control in opcionesCarrito.Controls)
        {
            if (control is Label { AutoSize: true } etiqueta) etiqueta.MaximumSize = new Size(anchoOpciones, 0);
            else control.Width = anchoOpciones;
            if (control is Button boton) boton.AutoSize = false;
        }
        subtotales.MaximumSize = new Size(anchoOpciones, 0);
        int anchoCierre = Math.Max(180, cierreCarrito.ClientSize.Width - cierreCarrito.Padding.Horizontal - 8);
        foreach (Control control in cierreCarrito.Controls)
        {
            if (control is Label etiqueta) etiqueta.MaximumSize = new Size(anchoCierre, 0);
            else control.Width = anchoCierre;
        }
        confirmar.AutoSize = false;
        confirmar.Height = 46;
        abandonar.AutoSize = false;
        abandonar.Height = 36;

        int anchoLineas = Math.Max(220, lineasCarrito.ClientSize.Width - lineasCarrito.Padding.Horizontal - 4);
        foreach (var fila in lineasCarrito.Controls.OfType<FlowLayoutPanel>())
        {
            fila.MinimumSize = new Size(anchoLineas, 0);
            fila.MaximumSize = new Size(anchoLineas, 0);
            fila.Margin = new Padding(0, 0, 0, 10);
            foreach (var etiqueta in fila.Controls.OfType<Label>())
                etiqueta.MaximumSize = new Size(Math.Max(160, anchoLineas - fila.Padding.Horizontal - 8), 0);
        }
    }

    internal event EventHandler? AlCambiarModalidad;
    private void EmitirAlCambiarModalidad(object? sender, EventArgs e) => AlCambiarModalidad?.Invoke(this, e);

    internal event EventHandler? AlCambiarNotas;
    private void EmitirAlCambiarNotas(object? sender, EventArgs e) => AlCambiarNotas?.Invoke(this, e);

    internal event EventHandler? AlVaciar;
    private void EmitirAlVaciar(object? sender, EventArgs e) => AlVaciar?.Invoke(this, e);

    internal event EventHandler? AlConfirmar;
    private void EmitirAlConfirmar(object? sender, EventArgs e) => AlConfirmar?.Invoke(this, e);

    internal event EventHandler? AlAbandonar;
    private void EmitirAlAbandonar(object? sender, EventArgs e) => AlAbandonar?.Invoke(this, e);
}
