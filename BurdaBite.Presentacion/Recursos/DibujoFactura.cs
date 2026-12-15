using System.Drawing.Printing;
using BurdaBite.Entidades;
using BurdaBite.Negocio;

namespace BurdaBite;

internal sealed class DibujoFactura
{
    private readonly Pedido pedido;
    private readonly bool demostracion;
    private readonly string contacto;
    private readonly Image? logo;
    private int lineaActual;
    private bool cabeceraProductosPendiente = true;
    private bool resumenPendiente = true;
    private bool pagosPendiente = true;
    private int pagina;

    public DibujoFactura(Pedido pedido, bool demostracion, string contacto, Image? logo)
    {
        this.pedido = pedido;
        this.demostracion = demostracion;
        this.contacto = string.IsNullOrWhiteSpace(contacto) ? CatalogoBurda.Perfil.Contacto : contacto;
        this.logo = logo;
    }

    public void Reiniciar()
    {
        lineaActual = 0;
        cabeceraProductosPendiente = true;
        resumenPendiente = true;
        pagosPendiente = true;
        pagina = 0;
    }

    public void DibujarPagina(PrintPageEventArgs e)
    {
        var g = e.Graphics!;
        var margen = e.MarginBounds;
        pagina++;

        using var fMarca = new Font("Segoe UI", 18, FontStyle.Bold);
        using var fTituloDoc = new Font("Segoe UI", 12, FontStyle.Bold);
        using var fSubtitulo = new Font("Segoe UI", 10, FontStyle.Bold);
        using var fNormal = new Font("Segoe UI", 9.5f);
        using var fPequena = new Font("Segoe UI", 8.5f);
        using var fTotal = new Font("Segoe UI", 12, FontStyle.Bold);

        using var bCarbon = new SolidBrush(Tema.Carbon);
        using var bSecundario = new SolidBrush(Tema.Secundario);
        using var bCrema = new SolidBrush(Color.FromArgb(248, 246, 241));
        using var bDorado = new SolidBrush(Tema.Amarillo);
        using var pBorde = new Pen(Color.FromArgb(215, 210, 200), 1f);
        using var pDorado = new Pen(Tema.Amarillo, 2f);

        float y = margen.Top;

        // Encabezado con logotipo, datos del establecimiento y bloque del comprobante
        float anchoIzq = margen.Width * 0.58f;
        float anchoDer = margen.Width - anchoIzq - 16f;
        float xDer = margen.Left + anchoIzq + 16f;

        int logoAncho = logo is not null ? 64 : 0;
        if (logo is not null)
            MarcaBurda.Dibujar(g, logo, new Rectangle(margen.Left, (int)y, 64, 68));

        float xTexto = margen.Left + logoAncho + (logo is not null ? 14f : 0f);
        float anchoTextoIzq = Math.Max(120f, anchoIzq - (xTexto - margen.Left));
        g.DrawString(CatalogoBurda.Perfil.Nombre, fMarca, bCarbon, xTexto, y);
        float yInfo = y + 28f;
        g.DrawString(CatalogoBurda.Perfil.Eslogan, fPequena, bSecundario, xTexto, yInfo);
        yInfo += 16f;
        var contactoRect = new RectangleF(xTexto, yInfo, anchoTextoIzq, 48f);
        float altoContacto = g.MeasureString(contacto, fPequena, (int)anchoTextoIzq).Height;
        g.DrawString(contacto, fPequena, bSecundario, contactoRect);
        yInfo += Math.Max(18f, altoContacto);

        // Caja derecha: número de pedido, fecha, estado y aviso no fiscal
        var cajaDoc = new RectangleF(xDer, y, anchoDer, 90f);
        g.FillRectangle(bCrema, cajaDoc);
        g.DrawRectangle(pBorde, cajaDoc.X, cajaDoc.Y, cajaDoc.Width, cajaDoc.Height);
        g.FillRectangle(bDorado, cajaDoc.X, cajaDoc.Y, cajaDoc.Width, 4f);

        using var sfDer = new StringFormat { Alignment = StringAlignment.Far };
        g.DrawString($"PEDIDO #{pedido.Id}", fTituloDoc, bCarbon, new RectangleF(cajaDoc.X + 8, cajaDoc.Y + 10, cajaDoc.Width - 16, 22), sfDer);
        g.DrawString(demostracion ? "COMPROBANTE NO FISCAL · DEMO" : "COMPROBANTE NO FISCAL",
            fPequena, bSecundario, new RectangleF(cajaDoc.X + 8, cajaDoc.Y + 32, cajaDoc.Width - 16, 16), sfDer);
        g.DrawString($"Fecha: {FechaPanama.Local(pedido.Fecha):dd/MM/yyyy HH:mm}",
            fPequena, bCarbon, new RectangleF(cajaDoc.X + 8, cajaDoc.Y + 50, cajaDoc.Width - 16, 16), sfDer);
        g.DrawString($"Estado: {pedido.Estado} · {pedido.Modalidad}",
            fPequena, bCarbon, new RectangleF(cajaDoc.X + 8, cajaDoc.Y + 66, cajaDoc.Width - 16, 16), sfDer);

        y = Math.Max(yInfo, cajaDoc.Bottom) + 12f;
        g.DrawLine(pDorado, margen.Left, y, margen.Right, y);
        y += 12f;

        // Datos del cliente únicamente en la primera página
        if (pagina == 1)
        {
            string nombreCliente = string.IsNullOrWhiteSpace(pedido.Cliente) ? "Consumidor final" : pedido.Cliente;
            var lineasCliente = new List<string> { $"Cliente: {nombreCliente}" };
            if (!string.IsNullOrWhiteSpace(pedido.MetodoPagoElegido))
                lineasCliente.Add($"Método elegido: {pedido.MetodoPagoElegido}");
            if (!string.IsNullOrWhiteSpace(pedido.Telefono)) lineasCliente.Add($"Teléfono: {pedido.Telefono}");
            if (!string.IsNullOrWhiteSpace(pedido.Direccion)) lineasCliente.Add($"Dirección de entrega: {pedido.Direccion}");
            if (!string.IsNullOrWhiteSpace(pedido.Observaciones)) lineasCliente.Add($"Observaciones: {pedido.Observaciones}");

            float altoCliente = 24f;
            foreach (var l in lineasCliente)
                altoCliente += g.MeasureString(l, fNormal, margen.Width - 20).Height + 2f;

            var cajaCliente = new RectangleF(margen.Left, y, margen.Width, altoCliente + 6f);
            g.FillRectangle(bCrema, cajaCliente);
            g.DrawRectangle(pBorde, cajaCliente.X, cajaCliente.Y, cajaCliente.Width, cajaCliente.Height);

            float yc = y + 8f;
            g.DrawString("DATOS DEL CLIENTE Y ENTREGA", fPequena, bSecundario, margen.Left + 10f, yc);
            yc += 16f;
            foreach (var l in lineasCliente)
            {
                float h = g.MeasureString(l, fNormal, margen.Width - 20).Height;
                g.DrawString(l, fNormal, bCarbon, new RectangleF(margen.Left + 10f, yc, margen.Width - 20f, h + 2f));
                yc += h + 2f;
            }
            y = cajaCliente.Bottom + 14f;
        }

        float pieReserva = 28f;
        float limiteY = margen.Bottom - pieReserva;

        // Columnas de la tabla de productos
        float wCant = 48f;
        float wPrecio = 76f;
        float wDesc = 76f;
        float wImp = 84f;
        float wProd = Math.Max(140f, margen.Width - wCant - wPrecio - wDesc - wImp);

        float xProd = margen.Left;
        float xCant = xProd + wProd;
        float xPrecio = xCant + wCant;
        float xDesc = xPrecio + wPrecio;
        float xImp = xDesc + wDesc;

        void DibujarCabeceraTabla()
        {
            var rectCab = new RectangleF(margen.Left, y, margen.Width, 26f);
            g.FillRectangle(bCarbon, rectCab);
            using var bBlanco = new SolidBrush(Color.White);
            using var sfCentro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var sfIzq = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
            using var sfDerTabla = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

            g.DrawString("Descripción", fPequena, bBlanco, new RectangleF(xProd + 8, y, wProd - 8, 26f), sfIzq);
            g.DrawString("Cant.", fPequena, bBlanco, new RectangleF(xCant, y, wCant, 26f), sfCentro);
            g.DrawString("P. Unit.", fPequena, bBlanco, new RectangleF(xPrecio, y, wPrecio - 6, 26f), sfDerTabla);
            g.DrawString("Desc.", fPequena, bBlanco, new RectangleF(xDesc, y, wDesc - 6, 26f), sfDerTabla);
            g.DrawString("Importe", fPequena, bBlanco, new RectangleF(xImp, y, wImp - 8, 26f), sfDerTabla);
            y += 26f;
            cabeceraProductosPendiente = false;
        }

        if (lineaActual < pedido.Lineas.Length)
        {
            if (cabeceraProductosPendiente || pagina > 1)
                DibujarCabeceraTabla();

            using var sfCentro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var sfDerTabla = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

            while (lineaActual < pedido.Lineas.Length)
            {
                var l = pedido.Lineas[lineaActual];
                float hNombre = g.MeasureString(l.Producto, fNormal, (int)wProd - 12).Height;
                float hFila = Math.Max(26f, hNombre + 10f);
                if (y + hFila > limiteY)
                {
                    DibujarPie(g, margen, pagina, fPequena, bSecundario);
                    e.HasMorePages = true;
                    return;
                }

                if (lineaActual % 2 == 1)
                    g.FillRectangle(bCrema, margen.Left, y, margen.Width, hFila);
                g.DrawLine(pBorde, margen.Left, y + hFila, margen.Right, y + hFila);

                g.DrawString(l.Producto, fNormal, bCarbon, new RectangleF(xProd + 8, y + 5, wProd - 12, hFila - 6));
                g.DrawString(l.Cantidad.ToString(), fNormal, bCarbon, new RectangleF(xCant, y, wCant, hFila), sfCentro);
                g.DrawString($"${l.Precio:F2}", fNormal, bCarbon, new RectangleF(xPrecio, y, wPrecio - 6, hFila), sfDerTabla);
                string descTexto = pedido.DescuentoPorLineaDisponible ? $"${l.Descuento:F2}" : "—";
                string impTexto = pedido.DescuentoPorLineaDisponible ? $"${l.Subtotal - l.Descuento:F2}" : $"${l.Subtotal:F2}";
                g.DrawString(descTexto, fNormal, bSecundario, new RectangleF(xDesc, y, wDesc - 6, hFila), sfDerTabla);
                g.DrawString(impTexto, fSubtitulo, bCarbon, new RectangleF(xImp, y, wImp - 8, hFila), sfDerTabla);

                y += hFila;
                lineaActual++;
            }
            if (!pedido.DescuentoPorLineaDisponible)
            {
                y += 6f;
                g.DrawString("* Descuento histórico aplicado sobre el total del pedido.", fPequena, bSecundario, margen.Left, y);
                y += 16f;
            }
            y += 14f;
        }

        // Totales
        if (resumenPendiente)
        {
            float altoTotales = 88f;
            if (y + altoTotales > limiteY)
            {
                DibujarPie(g, margen, pagina, fPequena, bSecundario);
                e.HasMorePages = true;
                return;
            }

            float wTot = 240f;
            float xTot = margen.Right - wTot;
            var cajaTot = new RectangleF(xTot, y, wTot, altoTotales);
            g.FillRectangle(bCrema, cajaTot);
            g.DrawRectangle(pBorde, cajaTot.X, cajaTot.Y, cajaTot.Width, cajaTot.Height);

            g.DrawString("Subtotal:", fNormal, bSecundario, xTot + 12, y + 10);
            g.DrawString($"${pedido.Subtotal:F2}", fNormal, bCarbon, new RectangleF(xTot, y + 10, wTot - 12, 20), sfDer);

            g.DrawString("Descuentos:", fNormal, bSecundario, xTot + 12, y + 32);
            g.DrawString($"-${pedido.Descuento:F2}", fNormal, bCarbon, new RectangleF(xTot, y + 32, wTot - 12, 20), sfDer);

            g.DrawLine(pDorado, xTot + 10, y + 56, xTot + wTot - 10, y + 56);
            g.DrawString("TOTAL A PAGAR:", fSubtitulo, bCarbon, xTot + 12, y + 62);
            g.DrawString($"${pedido.Total:F2}", fTotal, bCarbon, new RectangleF(xTot, y + 60, wTot - 12, 24), sfDer);

            y = cajaTot.Bottom + 16f;
            resumenPendiente = false;
        }

        // Pagos registrados
        if (pagosPendiente)
        {
            int filasPago = Math.Max(1, pedido.Pagos.Length);
            float altoPagos = 34f + filasPago * 22f;
            if (y + altoPagos > limiteY)
            {
                DibujarPie(g, margen, pagina, fPequena, bSecundario);
                e.HasMorePages = true;
                return;
            }

            g.DrawString("MÉTODOS DE PAGO Y PAGOS REGISTRADOS", fSubtitulo, bCarbon, margen.Left, y);
            y += 22f;
            g.DrawLine(pBorde, margen.Left, y, margen.Right, y);
            y += 6f;

            if (pedido.Pagos.Length == 0)
            {
                g.DrawString("Sin pagos registrados.", fNormal, bSecundario, margen.Left + 4, y);
            }
            else
            {
                foreach (var pago in pedido.Pagos)
                {
                    string refTexto = string.IsNullOrWhiteSpace(pago.Referencia) ? "" : $" · Ref: {pago.Referencia}";
                    g.DrawString($"{pago.Metodo}{refTexto}", fNormal, bCarbon, margen.Left + 4, y);
                    g.DrawString($"${pago.Monto:F2} · {pago.Estado}", fNormal, bCarbon,
                        new RectangleF(margen.Left, y, margen.Width - 4, 20), sfDer);
                    y += 22f;
                }
            }
            pagosPendiente = false;
        }

        DibujarPie(g, margen, pagina, fPequena, bSecundario);
        e.HasMorePages = false;
    }

    private static void DibujarPie(Graphics g, Rectangle margen, int pagina, Font fuente, Brush pincel)
    {
        using var pluma = new Pen(Color.FromArgb(220, 215, 205), 1f);
        float yPie = margen.Bottom - 20f;
        g.DrawLine(pluma, margen.Left, yPie - 4f, margen.Right, yPie - 4f);
        g.DrawString("Comprobante no fiscal · Documento informativo de pedido BURDABITES", fuente, pincel, margen.Left, yPie);
        using var sfDer = new StringFormat { Alignment = StringAlignment.Far };
        g.DrawString($"Página {pagina}", fuente, pincel, new RectangleF(margen.Left, yPie, margen.Width, 18f), sfDer);
    }
}
