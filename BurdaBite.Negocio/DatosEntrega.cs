using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public static class DatosEntrega
{
    private const string Cabecera = "[Datos del pedido]\n";
    private const string Notas = "\n[Observaciones]\n";

    public static DatosClientePedido Validar(DatosClientePedido? datos, string modalidad)
    {
        datos ??= new();
        datos = datos with { Nombre = datos.Nombre.Trim(), Telefono = datos.Telefono.Trim(), Direccion = datos.Direccion.Trim() };
        Reglas.Texto(datos.Nombre, 100, false);
        Reglas.Texto(datos.Telefono, 25, false);
        Reglas.Texto(datos.Direccion, 250, false);
        Reglas.Exigir(!new[] { datos.Nombre, datos.Telefono, datos.Direccion }.Any(x => x.Contains('\n') || x.Contains('\r')),
            "Escribe el nombre, teléfono y dirección en una sola línea.");
        Reglas.Exigir(datos.Telefono.Length == 0 || datos.Telefono.Count(char.IsDigit) >= 7,
            "Introduce un teléfono válido con al menos 7 dígitos.");
        Reglas.Exigir(modalidad != "Delivery" || datos.Telefono.Length > 0 && datos.Direccion.Length > 0,
            "Para Delivery, indica teléfono y dirección de entrega.");
        return modalidad == "Delivery" ? datos : datos with { Direccion = "" };
    }

    // Se conserva el contrato remoto existente: los datos viajan en Observaciones.
    public static string ParaObservaciones(string observaciones, DatosClientePedido datos)
    {
        if (datos == new DatosClientePedido()) return observaciones;
        string texto = $"{Cabecera}Cliente: {datos.Nombre}\nTeléfono: {datos.Telefono}\nDirección: {datos.Direccion}{Notas}{observaciones}";
        Reglas.Exigir(texto.Length <= 500, "Los datos del pedido son demasiado largos. Acorta las observaciones o la dirección.");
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
