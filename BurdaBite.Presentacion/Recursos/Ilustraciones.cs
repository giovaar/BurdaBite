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
                case "botonDashboard" or "botonInicio":
                    g.DrawLines(trazo, [new Point(0, 7), new Point(7, 1), new Point(14, 7)]);
                    g.DrawLines(trazo, [new Point(3, 6), new Point(3, 13), new Point(11, 13), new Point(11, 6)]);
                    break;
                case "botonCarrito":
                    g.DrawLines(trazo,[new Point(0,1),new Point(2,1),new Point(4,10),new Point(12,10),new Point(14,4),new Point(3,4)]);
                    g.FillEllipse(trazo.Brush,4,12,2,2);
                    g.FillEllipse(trazo.Brush,10,12,2,2);
                    break;
                case "botonSeguimiento":
                    g.DrawEllipse(trazo,1,1,12,12);
                    g.DrawLines(trazo,[new Point(7,3),new Point(7,7),new Point(10,8)]);
                    break;
                case "botonAdministrar":
                    g.DrawEllipse(trazo,5,1,5,5);
                    g.DrawArc(trazo,2,7,11,9,180,180);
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

    internal static void DibujarMarca(Graphics g, Rectangle area, bool fondoOscuro = false)
    {
        if (area.Width < 16 || area.Height < 16) return;
        var estado = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float escala = Math.Min(area.Width, area.Height) / 48f;
            g.TranslateTransform(area.X + area.Width / 2f, area.Y + area.Height / 2f);
            g.ScaleTransform(escala, escala);
            using var fondo = new SolidBrush(Tema.Amarillo);
            using var tinta = new SolidBrush(Tema.Carbon);
            using var mordida = new SolidBrush(fondoOscuro ? Tema.Carbon : Tema.Crema);
            g.FillEllipse(fondo, -23, -23, 46, 46);
            g.FillPie(tinta, -15, -14, 30, 24, 180, 180);
            g.FillRectangle(tinta, -15, -2, 30, 5);
            g.FillPie(tinta, -15, 3, 30, 22, 0, 180);
            g.FillEllipse(mordida, 8, -18, 14, 14);
            g.FillEllipse(mordida, 13, -9, 10, 10);
        }
        finally { g.Restore(estado); }
    }

    /// <summary>Ilustración original de portada; no depende de archivos ni recursos externos.</summary>
    internal static void DibujarHeroe(Graphics g, Rectangle area)
    {
        if (area.Width < 80 || area.Height < 80) return;
        var estado = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float escala = Math.Min(area.Width / 480f, area.Height / 390f);
            g.TranslateTransform(area.X + area.Width / 2f, area.Y + area.Height / 2f);
            g.ScaleTransform(escala, escala);

            using var halo = new SolidBrush(Color.FromArgb(28, Tema.Amarillo));
            using var acento = new SolidBrush(Tema.Amarillo);
            using var naranja = new SolidBrush(Tema.Naranja);
            using var rojo = new SolidBrush(Tema.Rojo);
            using var crema = new SolidBrush(Tema.Crema);
            using var verde = new SolidBrush(Color.FromArgb(75, 148, 65));
            using var carne = new SolidBrush(Color.FromArgb(83, 40, 25));
            using var queso = new SolidBrush(Tema.Amarillo);
            using var contorno = new Pen(Color.FromArgb(80, Tema.Carbon), 2f) { LineJoin = LineJoin.Round };
            g.FillEllipse(halo, -205, -177, 410, 354);
            g.FillEllipse(acento, 145, -138, 13, 13);
            g.FillEllipse(naranja, -184, 82, 10, 10);
            g.FillEllipse(rojo, 176, 60, 8, 8);

            // Papas doradas detrás de la hamburguesa.
            for (int i = 0; i < 7; i++)
            {
                var papa = new Rectangle(69 + i * 13, -113 + Math.Abs(3 - i) * 8, 16, 137);
                g.FillRectangle(queso, papa);
                g.DrawRectangle(contorno, papa);
            }
            Point[] caja = [new(65, -13), new(169, -13), new(151, 107), new(83, 107)];
            g.FillPolygon(rojo, caja);
            g.DrawPolygon(contorno, caja);
            g.FillEllipse(crema, 91, 18, 52, 52);
            g.FillEllipse(rojo, 100, 27, 34, 34);

            // Sombra y plato.
            using var sombra = new SolidBrush(Color.FromArgb(75, 0, 0, 0));
            using var plato = new LinearGradientBrush(new Rectangle(-181, 93, 316, 55), Tema.Crema, Color.FromArgb(204, 194, 180), 90f);
            g.FillEllipse(sombra, -172, 111, 314, 47);
            g.FillEllipse(plato, -187, 90, 326, 52);
            g.DrawEllipse(contorno, -187, 90, 326, 52);

            // Pan inferior, carne, queso, vegetales y pan superior.
            using var panInferior = new LinearGradientBrush(new Rectangle(-137, 53, 245, 55), Color.FromArgb(244, 170, 59), Color.FromArgb(202, 108, 23), 90f);
            g.FillEllipse(panInferior, -137, 43, 245, 66);
            g.DrawEllipse(contorno, -137, 43, 245, 66);
            g.FillRectangle(verde, -142, 34, 253, 18);
            for (int i = 0; i < 8; i++) g.FillEllipse(verde, -143 + i * 32, 27 + i % 2 * 5, 43, 24);
            g.FillEllipse(carne, -136, 5, 246, 52);
            g.DrawEllipse(contorno, -136, 5, 246, 52);
            Point[] cheddar = [new(-128, 3), new(107, 3), new(93, 24), new(52, 17), new(18, 37), new(-14, 18), new(-63, 30), new(-111, 16)];
            g.FillPolygon(queso, cheddar);
            using var tomate = new SolidBrush(Color.FromArgb(214, 55, 48));
            g.FillEllipse(tomate, -127, -13, 238, 30);
            g.FillEllipse(crema, -105, -10, 76, 12);
            g.FillEllipse(crema, -5, -10, 76, 12);
            using var panSuperior = new LinearGradientBrush(new Rectangle(-145, -104, 258, 102), Color.FromArgb(255, 203, 99), Color.FromArgb(221, 126, 30), 90f);
            g.FillPie(panSuperior, -145, -109, 258, 177, 180, 180);
            g.DrawArc(contorno, -145, -109, 258, 177, 180, 180);
            g.DrawLine(contorno, -145, -20, 113, -20);
            for (int i = 0; i < 15; i++)
            {
                int x = -108 + (i * 37) % 192;
                int y = -79 + (i * 23) % 43;
                g.FillEllipse(crema, x, y, 10, 4);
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
