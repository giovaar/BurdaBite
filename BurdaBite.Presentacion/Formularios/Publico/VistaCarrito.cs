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

    private bool ajustando;

    internal void Ajustar()
    {
        if (ajustando || opcionesCarrito.IsDisposed || lineasCarrito.IsDisposed) return;
        ajustando = true;
        try
        {
            int anchoOpciones = Math.Max(1, opcionesCarrito.ClientSize.Width - opcionesCarrito.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 8);
            foreach (Control control in opcionesCarrito.Controls)
            {
                if (control is Label { AutoSize: true } etiqueta) etiqueta.MaximumSize = new Size(Math.Max(1, anchoOpciones - control.Margin.Horizontal), 0);
                else control.Width = Math.Max(1, anchoOpciones - control.Margin.Horizontal);
                if (control is Button boton) { boton.AutoSize = false; boton.MinimumSize = Size.Empty; boton.Height = Math.Max(boton.Height, boton.Font.Height + 14); }
            }
            int anchoCierre = Math.Max(1, cierreCarrito.ClientSize.Width - cierreCarrito.Padding.Horizontal - 8);
            foreach (Control control in cierreCarrito.Controls)
            {
                if (control is Label etiqueta) etiqueta.MaximumSize = new Size(Math.Max(1, anchoCierre - control.Margin.Horizontal), 0);
                else { control.MinimumSize = Size.Empty; control.Width = Math.Max(1, anchoCierre - control.Margin.Horizontal); }
            }
            confirmar.AutoSize = false;
            confirmar.Height = Math.Max((int)Math.Round(46 * DeviceDpi / 96.0), confirmar.Font.Height + 16);
            abandonar.AutoSize = false;
            abandonar.Height = Math.Max((int)Math.Round(36 * DeviceDpi / 96.0), abandonar.Font.Height + 12);

            int anchoLineas = Math.Max(1, lineasCarrito.ClientSize.Width - lineasCarrito.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 4);
            foreach (var fila in lineasCarrito.Controls.OfType<FlowLayoutPanel>())
            {
                fila.MinimumSize = Size.Empty;
                fila.MaximumSize = new Size(anchoLineas, 0);
                fila.MinimumSize = new Size(anchoLineas, 0);
                fila.Margin = new Padding(0, 0, 0, 10);
                var resumen = fila.Controls.OfType<FlowLayoutPanel>().FirstOrDefault();
                if (resumen is null) continue;
                int disponible = anchoLineas - fila.Padding.Horizontal - 12;
                var imagen = fila.Controls[0];
                imagen.Visible = disponible >= 300;
                if (imagen.Visible) disponible -= imagen.Width + imagen.Margin.Horizontal;
                resumen.MaximumSize = new Size(Math.Max(1, disponible), 0);
                foreach (var etiqueta in resumen.Controls.OfType<Label>())
                    etiqueta.MaximumSize = new Size(Math.Max(1, disponible - etiqueta.Margin.Horizontal), 0);
            }
        }
        finally { ajustando = false; }
    }

    internal event EventHandler? AlVolverMenu;
    private void EmitirAlVolverMenu(object? sender, EventArgs e) => AlVolverMenu?.Invoke(this, e);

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
