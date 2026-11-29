using System.Drawing.Drawing2D;

namespace BurdaBite;

internal static class Ilustraciones
{
    internal static void IconoNavegacion(object? sender, PaintEventArgs e)
    {
        if (sender is not Button boton) return;
        var g = e.Graphics;
        var estado = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float escala = boton.DeviceDpi / 96f;
            g.TranslateTransform(10 * escala, (boton.ClientSize.Height - 14 * escala) / 2);
            g.ScaleTransform(escala, escala);
            Color color = boton.BackColor == Tema.Amarillo ? Tema.Carbon : Tema.Amarillo;
            using var trazo = new Pen(color, 1.5f) { LineJoin = LineJoin.Round };
            switch (boton.Name)
            {
                case "botonDashboard":
                    g.DrawLines(trazo, [new Point(0, 7), new Point(7, 1), new Point(14, 7)]);
                    g.DrawLines(trazo, [new Point(3, 6), new Point(3, 13), new Point(11, 13), new Point(11, 6)]);
                    break;
                case "botonCocina":
                    g.DrawArc(trazo, 2, 2, 10, 10, 180, 180);
                    g.DrawLine(trazo, 0, 9, 14, 9);
                    g.DrawLine(trazo, 3, 12, 11, 12);
                    break;
                case "botonInformes" or "botonEstadisticas" or "botonMetas":
                    g.DrawLine(trazo, 1, 13, 14, 13);
                    g.DrawLine(trazo, 3, 11, 3, 8);
                    g.DrawLine(trazo, 7, 11, 7, 4);
                    g.DrawLine(trazo, 11, 11, 11, 1);
                    break;
                case "botonAlertas":
                    g.DrawPolygon(trazo, [new Point(7, 1), new Point(14, 13), new Point(0, 13)]);
                    g.DrawLine(trazo, 7, 5, 7, 9);
                    g.DrawLine(trazo, 7, 10, 7, 11);
                    break;
                case "botonSalir":
                    g.DrawLines(trazo, [new Point(6, 1), new Point(1, 1), new Point(1, 13), new Point(6, 13)]);
                    g.DrawLine(trazo, 5, 7, 13, 7);
                    g.DrawLines(trazo, [new Point(10, 4), new Point(13, 7), new Point(10, 10)]);
                    break;
                default:
                    g.DrawRectangle(trazo, 1, 2, 12, 10);
                    g.DrawLine(trazo, 4, 5, 10, 5);
                    g.DrawLine(trazo, 4, 8, 10, 8);
                    break;
            }
        }
        finally { g.Restore(estado); }
    }

    internal static void Dibujar(Graphics g, Rectangle area, string categoria, bool portada = false)
    {
        var estado = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float escala = Math.Min(area.Width, area.Height) / 120f;
            g.TranslateTransform(area.X + area.Width / 2f, area.Y + area.Height / 2f);
            g.ScaleTransform(escala, escala);
            using var fondo = new SolidBrush(portada ? Tema.Amarillo : Color.FromArgb(255, 237, 206));
            using var pan = new SolidBrush(Tema.Naranja);
            using var queso = new SolidBrush(Tema.Amarillo);
            using var carne = new SolidBrush(Color.FromArgb(88, 45, 29));
            using var vegetal = new SolidBrush(Tema.Verde);
            using var salsa = new SolidBrush(Tema.Rojo);
            using var blanco = new SolidBrush(Tema.Crema);
            using var lapiz = new Pen(Tema.Carbon, 3) { LineJoin = LineJoin.Round };
            g.FillEllipse(fondo, -52, -52, 104, 104);
            switch (categoria)
            {
                case "Bebidas":
                    Point[] vaso = [new(-26, -24), new(26, -24), new(17, 35), new(-17, 35)];
                    g.FillPolygon(salsa, vaso);
                    g.DrawPolygon(lapiz, vaso);
                    g.DrawLine(lapiz, 2, -24, 10, -42);
                    g.DrawLine(lapiz, 10, -42, 25, -42);
                    g.FillRectangle(blanco, -11, -5, 22, 12);
                    break;
                case "Perros calientes":
                case "Pepitos":
                    g.FillEllipse(pan, -42, -24, 84, 53);
                    g.DrawEllipse(lapiz, -42, -24, 84, 53);
                    g.FillEllipse(carne, -34, -16, 68, 25);
                    g.FillEllipse(vegetal, -29, -6, 58, 12);
                    g.DrawBezier(lapiz, -25, 7, -10, 23, 12, -8, 27, 11);
                    break;
                case "Salchipapas":
                case "Adicionales":
                case "Complementos":
                    for (int i = 0; i < 5; i++)
                    {
                        var barra = new Rectangle(-29 + i * 12, -33 + i % 2 * 8, 10, 46);
                        g.FillRectangle(queso, barra);
                        g.DrawRectangle(lapiz, barra);
                    }
                    Point[] caja = [new(-34, -3), new(34, -3), new(25, 35), new(-25, 35)];
                    g.FillPolygon(salsa, caja);
                    g.DrawPolygon(lapiz, caja);
                    break;
                default:
                    g.FillPie(pan, -38, -33, 76, 54, 180, 180);
                    g.DrawArc(lapiz, -38, -33, 76, 54, 180, 180);
                    g.DrawLine(lapiz, -38, -6, 38, -6);
                    for (int i = 0; i < 4; i++) g.FillEllipse(blanco, -22 + i * 13, -19 - i % 2 * 6, 6, 3);
                    g.FillRectangle(vegetal, -38, -3, 76, 6);
                    g.FillRectangle(carne, -36, 5, 72, 10);
                    g.FillPolygon(queso, [new Point(-30, 9), new Point(34, 9), new Point(2, 21)]);
                    g.FillPie(pan, -38, 0, 76, 54, 0, 180);
                    g.DrawArc(lapiz, -38, 0, 76, 54, 0, 180);
                    break;
            }
        }
        finally { g.Restore(estado); }
    }
}
