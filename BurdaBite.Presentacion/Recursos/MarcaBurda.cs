namespace BurdaBite;

internal static class MarcaBurda
{
    internal static Image? Cargar(string archivo, string carpeta = "Marca")
    {
        string ruta = Path.Combine(AppContext.BaseDirectory, "Recursos", carpeta, archivo);
        try
        {
            using var original = Image.FromFile(ruta);
            return new Bitmap(original);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
    }

    internal static void Cubrir(Graphics grafico, Image imagen, Rectangle espacio)
    {
        if (espacio.Width <= 0 || espacio.Height <= 0) return;
        float escala = Math.Max((float)espacio.Width / imagen.Width, (float)espacio.Height / imagen.Height);
        float ancho = espacio.Width / escala, alto = espacio.Height / escala;
        grafico.DrawImage(imagen, espacio, new RectangleF((imagen.Width - ancho) / 2,
            (imagen.Height - alto) / 2, ancho, alto), GraphicsUnit.Pixel);
    }

    internal static void Dibujar(Graphics grafico, Image imagen, Rectangle espacio)
    {
        if (espacio.Width <= 0 || espacio.Height <= 0) return;
        float escala = Math.Min((float)espacio.Width / imagen.Width, (float)espacio.Height / imagen.Height);
        float ancho = imagen.Width * escala, alto = imagen.Height * escala;
        grafico.DrawImage(imagen, espacio.Left + (espacio.Width - ancho) / 2,
            espacio.Top + (espacio.Height - alto) / 2, ancho, alto);
    }
}
