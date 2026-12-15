using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public enum CampoPedido { Modalidad, Pago, Cliente, Telefono, Direccion, Observaciones }

public sealed class CampoPedidoException(CampoPedido campo, string mensaje) : ReglaException(mensaje)
{
    public CampoPedido Campo { get; } = campo;
}

public static class DatosEntrega
{
    private const string Cabecera = "[Datos del pedido]\n";
    private const string Notas = "\n[Observaciones]\n";

    public static DatosClientePedido Validar(DatosClientePedido? datos, string modalidad)
    {
        datos ??= new();
        datos = datos with { Nombre = datos.Nombre.Trim(), Telefono = datos.Telefono.Trim(), Direccion = datos.Direccion.Trim() };
        ValidarLinea(datos.Nombre, 100, CampoPedido.Cliente, "el nombre del cliente");
        ValidarLinea(datos.Telefono, 25, CampoPedido.Telefono, "el teléfono");
        if (modalidad == "Delivery")
        {
            ValidarLinea(datos.Direccion, 250, CampoPedido.Direccion, "la dirección");
            if (datos.Telefono.Length == 0)
                throw new CampoPedidoException(CampoPedido.Telefono, "Para Delivery, escribe un teléfono de contacto.");
            if (datos.Direccion.Length == 0)
                throw new CampoPedidoException(CampoPedido.Direccion, "Para Delivery, escribe la dirección de entrega.");
        }
        if (datos.Telefono.Length > 0 && (datos.Telefono.Count(char.IsDigit) < 7 ||
            datos.Telefono.Any(c => !char.IsDigit(c) && !"+ ()-.".Contains(c))))
            throw new CampoPedidoException(CampoPedido.Telefono, "Introduce un teléfono válido con al menos 7 dígitos.");
        return modalidad == "Delivery" ? datos : datos with { Direccion = "" };
    }

    private static void ValidarLinea(string texto, int maximo, CampoPedido campo, string etiqueta)
    {
        if (texto.Length > maximo || texto.Any(char.IsControl))
            throw new CampoPedidoException(campo, $"Escribe {etiqueta} en una sola línea de hasta {maximo} caracteres.");
    }

    // Se conserva el contrato remoto existente: los datos viajan en Observaciones.
    public static string ParaObservaciones(string observaciones, DatosClientePedido datos)
    {
        if (observaciones.Length > 500)
            throw new CampoPedidoException(CampoPedido.Observaciones, "Las observaciones admiten hasta 500 caracteres.");
        if (datos == new DatosClientePedido()) return observaciones;
        string texto = $"{Cabecera}Cliente: {datos.Nombre}\nTeléfono: {datos.Telefono}\nDirección: {datos.Direccion}{Notas}{observaciones}";
        if (texto.Length > 500)
            throw new CampoPedidoException(CampoPedido.Observaciones,
                "Los datos del pedido son demasiado largos. Acorta las observaciones o la dirección.");
        return texto;
    }

    public static Pedido Recuperar(Pedido pedido)
    {
        if (!pedido.Observaciones.StartsWith(Cabecera, StringComparison.Ordinal)) return pedido;
        int fin = pedido.Observaciones.IndexOf(Notas, StringComparison.Ordinal);
        if (fin < 0) return pedido;
        var lineas = pedido.Observaciones[Cabecera.Length..fin].Split('\n');
        if (lineas.Length != 3 || !lineas[0].StartsWith("Cliente: ") || !lineas[1].StartsWith("Teléfono: ") || !lineas[2].StartsWith("Dirección: ")) return pedido;
        return pedido with { Cliente = lineas[0][9..], Telefono = lineas[1][10..], Direccion = lineas[2][11..],
            Observaciones = pedido.Observaciones[(fin + Notas.Length)..] };
    }
}
