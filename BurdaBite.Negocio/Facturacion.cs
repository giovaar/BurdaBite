using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public static class Facturacion
{
    public static string[] Lineas(Pedido pedido, bool demostracion, string contacto)
    {
        var texto = new List<string>
        {
            CatalogoBurda.Perfil.Nombre,
            CatalogoBurda.Perfil.Eslogan,
            demostracion ? "Factura / comprobante no fiscal · Demostración local" : "Factura / comprobante no fiscal",
            contacto,
            $"Pedido #{pedido.Id} | {FechaPanama.Local(pedido.Fecha):dd/MM/yyyy HH:mm} | {pedido.Modalidad}",
            $"Cliente: {(string.IsNullOrWhiteSpace(pedido.Cliente) ? "Consumidor final" : pedido.Cliente)}",
            $"Estado: {pedido.Estado}"
        };
        if (!string.IsNullOrWhiteSpace(pedido.Telefono)) texto.Add($"Teléfono: {pedido.Telefono}");
        if (!string.IsNullOrWhiteSpace(pedido.Direccion)) texto.Add($"Entrega: {pedido.Direccion}");
        texto.AddRange(["", "Productos"]);
        foreach (var linea in pedido.Lineas)
        {
            string detalle = $"{linea.Cantidad} × {linea.Producto} · ${linea.Precio:F2} c/u";
            texto.Add(pedido.DescuentoPorLineaDisponible
                ? $"{detalle} · Descuento ${linea.Descuento:F2} · Importe ${linea.Subtotal - linea.Descuento:F2}"
                : $"{detalle} · Bruto ${linea.Subtotal:F2}");
        }
        if (!pedido.DescuentoPorLineaDisponible) texto.Add("Descuento histórico disponible en el total del pedido.");
        texto.AddRange(["", $"Subtotal ${pedido.Subtotal:F2}", $"Descuentos ${pedido.Descuento:F2}",
            $"Total ${pedido.Total:F2}", "", "Pagos registrados"]);
        texto.AddRange(pedido.Pagos.Length == 0 ? ["Sin pagos registrados"] :
            pedido.Pagos.Select(p => $"{p.Metodo} · ${p.Monto:F2} · {p.Estado}"));
        return texto.ToArray();
    }
}
