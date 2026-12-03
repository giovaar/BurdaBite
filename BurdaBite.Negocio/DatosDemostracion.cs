using System.Security.Cryptography;
using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public sealed partial class Administracion
{
    public void CargarClientesYPedidos() => Cambiar(d =>
    {
        Reglas.Exigir(!d.DatosClientesPedidos, "Los clientes y sus 20 pedidos de demostración ya se cargaron.");
        var productos = d.Productos.Where(p => p.Activo && d.Categorias.Any(c => c.Id == p.IdCategoria && c.Activo))
            .Take(7).ToArray();
        Reglas.Exigir(productos.Length >= 2, "Se necesitan al menos dos productos activos con categorías activas.");
        string[] nombres = ["Nestor Martinez", "Giovanny Arpaia", "David Delgado", "Luis Chung",
            "Ana Torres", "Carlos Mendoza", "Maria Rojas", "Jose Castillo", "Sofia Perez", "Valeria Gonzalez"];
        var clientes = new List<Cliente>();
        for (int i = 0; i < nombres.Length; i++)
        {
            var cliente = d.Clientes.Find(c => c.Nombre.Equals(nombres[i], StringComparison.OrdinalIgnoreCase));
            if (cliente is null)
            {
                cliente = new Cliente(Reglas.Id(d.Clientes, c => c.Id), nombres[i], "", $"cliente.demo{i + 1:00}@example.com");
                d.Clientes.Add(cliente);
            }
            clientes.Add(cliente);
        }

        // Las entradas y salidas usan el mismo registro de inventario que los pedidos normales.
        foreach (var producto in productos)
            Reglas.Mover(d, producto.Id, 100, "Entrada", "Existencias para 20 pedidos de demostración");
        int idPedido = Reglas.Id(d.Pedidos, p => p.Id);
        int idPago = Reglas.Id(d.Pedidos.SelectMany(p => p.Pagos), p => p.Id);
        for (int i = 0; i < 20; i++)
        {
            var cliente = clientes[i % clientes.Count];
            var fecha = FechaPanama.Hoy.AddDays(-1 - i).AddHours(12 + i % 6).AddHours(5);
            var lineas = Enumerable.Range(0, Math.Min(productos.Length, 2 + i % 2)).Select(j =>
            {
                var producto = productos[(i + j) % productos.Length];
                int cantidad = 1 + (i + j) % 3;
                decimal descuento = i % 4 == 0 && j == 0 ? decimal.Round(producto.Precio * cantidad * .10m, 2) : 0;
                return new LineaPedido(producto.Id, producto.Nombre,
                    d.Categorias.Single(c => c.Id == producto.IdCategoria).Nombre, cantidad, producto.Precio, descuento);
            }).ToArray();
            bool cancelado = i % 7 == 6;
            string estado = cancelado ? "Cancelado" : i < 4 ? Tienda.Estados[i] : "Entregado";
            var historial = Tienda.Estados.Take(cancelado ? 1 : Tienda.Estados.ToList().IndexOf(estado) + 1)
                .Select((paso, j) => new Historial(paso, fecha.AddMinutes(j * 5), "Demostración local")).ToList();
            if (cancelado) historial.Add(new("Cancelado", fecha.AddMinutes(5), "Cancelación de demostración"));
            decimal subtotal = lineas.Sum(l => l.Subtotal), descuentoTotal = lineas.Sum(l => l.Descuento);
            string estadoPago = cancelado ? "Anulado" : i % 3 == 0 ? "Pendiente" : "Confirmado";
            var fechaPago = fecha.AddMinutes(5);
            Pago[] pagos = !cancelado && i % 5 == 2 ? [] :
                [new(idPago++, Tienda.Metodos[i % Tienda.Metodos.Count], subtotal - descuentoTotal,
                    $"DEMO-VENTA-{i + 1:00}", estadoPago, fechaPago, estadoPago == "Confirmado" ? fechaPago : null)];
            foreach (var linea in lineas)
            {
                Reglas.Mover(d, linea.IdProducto, -linea.Cantidad, "Salida", "Pedido de demostración");
                if (cancelado) Reglas.Mover(d, linea.IdProducto, linea.Cantidad, "Devolucion", "Cancelación de demostración");
            }
            d.Pedidos.Add(new Pedido(idPedido++, fecha, Tienda.Modalidades[i % Tienda.Modalidades.Count], estado,
                "Pedido ficticio de demostración", subtotal, descuentoTotal, lineas, historial.ToArray(), pagos,
                Convert.ToHexString(RandomNumberGenerator.GetBytes(32)), Guid.NewGuid(), IdCliente: cliente.Id, Cliente: cliente.Nombre));
        }
        d.DatosClientesPedidos = true;
    });
}
