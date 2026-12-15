namespace BurdaBite.Entidades;

public record Categoria(int Id, string Nombre, string Descripcion, bool Activo = true);
public record Producto(int Id, int IdCategoria, string Codigo, string Nombre, string Descripcion,
    decimal Precio, int Stock, int StockMinimo, bool Activo = true, string Imagen = "")
{
    public static bool NombreImagenValido(string nombre) => nombre.Length is > 0 and <= 120
        && !nombre.Contains("..", StringComparison.Ordinal)
        && nombre.All(c => char.IsLetterOrDigit(c) || c is '.' or '_' or '-' or ' ')
        && Path.GetExtension(nombre).ToLowerInvariant() is ".jpg" or ".jpeg" or ".png";
}
public record Cliente(int Id, string Nombre, string Telefono, string Correo, bool Activo = true);
public record ConfiguracionRestaurante(string Contacto = "", int ActualizacionCocinaSegundos = 15, int DemoraMinutos = 30);
public record PerfilComercial(string Version, string Nombre, string Eslogan, string Telefono, string TelefonoMostrar,
    string Horario, string HorarioFranja, string Ubicacion, string Instagram, string RedesUrl)
{
    public string Contacto => $"{TelefonoMostrar}\n{Horario}\n{Ubicacion} · {Instagram}";
}
public record ProductoComercial(string Codigo, string Categoria, string Nombre, string Descripcion, decimal Precio, string Imagen);
public record DatosClientePedido(string Nombre = "", string Telefono = "", string Direccion = "");
public record Promocion(int Id, int IdProducto, string Nombre, decimal Porcentaje,
    DateTime Inicio, DateTime Fin, bool Activo = true)
{
    // Proyecciones de solo lectura para evitar conversiones de celda entre DateTime y string.
    public string ProductoNombre { get; init; } = "";
    public string InicioPanama => FechaPanama.Local(Inicio).ToString("dd/MM/yyyy HH:mm");
    public string FinPanama => FechaPanama.Local(Fin).ToString("dd/MM/yyyy HH:mm");
}
public record Meta(int Id, string Nombre, string Tipo, decimal Objetivo, DateTime Inicio, DateTime Fin, bool Activo = true);
public record Articulo(Producto Producto, string Categoria, decimal DescuentoUnitario)
{
    public decimal PrecioFinal => Producto.Precio - DescuentoUnitario;
}
public record CantidadProducto(int IdProducto, int Cantidad);
public record LineaPedido(int IdProducto, string Producto, string Categoria, int Cantidad, decimal Precio, decimal Descuento)
{
    public decimal Subtotal => Precio * Cantidad;
    public bool DescuentoInformado { get; init; } = true;
}
public record Historial(string Estado, DateTime Fecha, string Observaciones);
public record Pago(int Id, string Metodo, decimal Monto, string Referencia, string Estado, DateTime Fecha, DateTime? FechaConfirmacion = null);
public record Movimiento(int IdProducto, string Tipo, int Cantidad, int Anterior, int Nuevo, string Motivo, DateTime Fecha);
public record Insumo(int Id, string Nombre, string Unidad, decimal Existencia, decimal Minimo, bool Activo)
{
    public string Estado => !Activo ? "Inactivo" : Existencia == 0 ? "Agotado" : Existencia <= Minimo ? "Stock bajo" : "Normal";
}
public record RecetaInsumo(int IdProducto, int IdInsumo, string Producto, string Insumo, decimal Cantidad, string Unidad, bool Estimacion);
public record MovimientoInsumo(string Insumo, string Tipo, decimal Anterior, decimal Nuevo, string Motivo, DateTime Fecha);
public record InventarioInsumos(Insumo[] Insumos, RecetaInsumo[] Recetas, MovimientoInsumo[] Movimientos);
public record Pedido(int Id, DateTime Fecha, string Modalidad, string Estado, string Observaciones,
    decimal Subtotal, decimal Descuento, LineaPedido[] Lineas, Historial[] Historial, Pago[] Pagos, string Token, Guid Solicitud,
    bool DescuentoPorLineaDisponible = true, int? IdCliente = null, string Cliente = "", string Telefono = "", string Direccion = "",
    string MetodoPagoElegido = "")
{
    public bool Archivado { get; init; }
    public decimal Total => Subtotal - Descuento;
    public decimal Cobrado => Pagos.Where(p => p.Estado == "Confirmado").Sum(p => p.Monto);
}
public record EventoAuditoria(DateTime Fecha, string Operacion);
public record Seguimiento(int Id, string Estado);
public record Credencial(byte[] UsuarioHash, byte[] ContrasenaHash, byte[] Sal);
public record Venta(string Grupo, int Pedidos, int Unidades, decimal Bruto, decimal Descuento, decimal Neto, decimal Cobrado);
public record Cumplimiento(Meta Meta, decimal Alcanzado)
{
    public decimal Pendiente => Math.Max(0, Meta.Objetivo - Alcanzado);
    public decimal Porcentaje => 100 * Alcanzado / Meta.Objetivo;
    public string Estado => !Meta.Activo ? "Inactiva" : Pendiente == 0 ? "Cumplida" :
        FechaPanama.Hoy > Meta.Fin.Date ? "Vencida" : FechaPanama.Hoy < Meta.Inicio.Date ? "Programada" : "En curso";
}
public static class FechaPanama
{
    public static DateTime Local(DateTime utc) => utc.AddHours(-5);
    public static DateTime Hoy => Local(DateTime.UtcNow).Date;
}
public class ReglaException(string mensaje, Exception? inner = null) : Exception(mensaje, inner);
public sealed class ConfirmacionInciertaException(Exception? inner = null) : ReglaException(
    "El pedido pudo haberse registrado. Reintenta la confirmación desde el carrito para recuperar el mismo pedido.", inner);
