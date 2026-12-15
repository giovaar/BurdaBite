using System.Drawing.Printing;
using BurdaBite.Entidades;
namespace BurdaBite;
internal static class ComprobanteDigital
{
    internal static void Mostrar(Form propietario, Pedido p, bool demo, string contacto)
    {
        using var documento = new PrintDocument { DocumentName = $"BURDABITES - Factura {p.Id}" };
        using var logo = MarcaBurda.Cargar("logo-original.jpg");
        if (!documento.PrinterSettings.IsValid)
            throw new ReglaException("Configura una impresora o Microsoft Print to PDF para ver e imprimir la factura.");
        var dibujo = new DibujoFactura(p, demo, contacto, logo);
        documento.BeginPrint += (_, _) => dibujo.Reiniciar();
        documento.PrintPage += (_, e) => dibujo.DibujarPagina(e);
        using var vista = new PrintPreviewDialog { Text = $"Factura del pedido #{p.Id} · Vista previa", Document = documento, Width = 960, Height = 740 };
        var barra = vista.Controls.OfType<ToolStrip>().FirstOrDefault();
        if (barra is not null)
        {
            var imprimir = new ToolStripButton("Elegir impresora e imprimir");
            imprimir.Click += (_, _) => Proteger(() =>
            {
                using var dialogo = new PrintDialog { Document = documento, UseEXDialog = true, AllowSomePages = false };
                if (dialogo.ShowDialog(vista) == DialogResult.OK) documento.Print();
            });
            barra.Items.Add(imprimir);
            barra.Items.Add("Guardar PDF", null, (_, _) => Proteger(() =>
            {
                using var destino = new SaveFileDialog { Filter = "Documento PDF|*.pdf", FileName = $"BurdaBite-pedido-{p.Id}.pdf" };
                if (destino.ShowDialog(vista) != DialogResult.OK) return;
                GuardarPdf(p, demo, contacto, destino.FileName);
            }));
            barra.Items.Add("Preparar correo", null, (_, _) => Proteger(() =>
            {
                string correo = Microsoft.VisualBasic.Interaction.InputBox("Correo opcional del destinatario. Adjunta el PDF y envía el borrador desde tu aplicación de correo.", "Comprobante digital");
                if (string.IsNullOrWhiteSpace(correo)) return;
                if (!System.Net.Mail.MailAddress.TryCreate(correo.Trim(), out var direccion) || direccion.Address != correo.Trim())
                    throw new ArgumentException("Revisa el correo del destinatario.");
                string asunto = Uri.EscapeDataString($"Comprobante BurdaBite del pedido #{p.Id}");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo($"mailto:{Uri.EscapeDataString(direccion.Address)}?subject={asunto}") { UseShellExecute = true });
            }));
        }
        vista.ShowDialog(propietario);
    }
    internal static void Imprimir(Form propietario, Pedido pedido, bool demo, string contacto)
    {
        using var documento = new PrintDocument { DocumentName = $"Comprobante BurdaBite {pedido.Id}" };
        using var logo = MarcaBurda.Cargar("logo-original.jpg");
        var dibujo = new DibujoFactura(pedido, demo, contacto, logo);
        documento.BeginPrint += (_, _) => dibujo.Reiniciar();
        documento.PrintPage += (_, e) => dibujo.DibujarPagina(e);
        using var dialogo = new PrintDialog { Document = documento, UseEXDialog = true, AllowSomePages = false };
        if (!documento.PrinterSettings.IsValid)
            throw new ReglaException("Configura una impresora o Microsoft Print to PDF para imprimir el comprobante.");
        if (dialogo.ShowDialog(propietario) == DialogResult.OK) documento.Print();
    }

    internal static void GuardarPdf(Pedido pedido, bool demo, string contacto, string ruta)
    {
        using var documento = new PrintDocument { DocumentName = $"Comprobante BurdaBite {pedido.Id}",
            PrintController = new StandardPrintController() };
        documento.PrinterSettings = new PrinterSettings { PrinterName = "Microsoft Print to PDF", PrintToFile = true, PrintFileName = ruta };
        if (!documento.PrinterSettings.IsValid) throw new InvalidOperationException("Activa Microsoft Print to PDF en Windows.");
        using var logo = MarcaBurda.Cargar("logo-original.jpg");
        var dibujo = new DibujoFactura(pedido, demo, contacto, logo);
        documento.BeginPrint += (_, _) => dibujo.Reiniciar();
        documento.PrintPage += (_, e) => dibujo.DibujarPagina(e);
        documento.Print();
    }

    private static void Proteger(Action accion)
    {
        try { accion(); }
        catch (Exception ex) { MessageBox.Show(ex is ArgumentException or InvalidOperationException ? ex.Message : "Revisa el archivo, la impresora o la aplicación de correo.", "Comprobante digital"); }
    }
}
