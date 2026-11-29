using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public sealed partial class Administracion
{
    public void CargarDatosAcademicos() => Cambiar(d =>
    {
        Reglas.Exigir(!d.DatosAcademicos, "Los datos académicos ya se cargaron.");
        var hoy = FechaPanama.Hoy;
        var fechas = Enumerable.Range(0, 40).Select(i => hoy.AddDays(-1 - i * 2).AddHours(17)).ToArray();
        var inicio = fechas.Min().Date;
        string[] categorias = ["Hamburguesas", "Pepitos", "Perros calientes", "Salchipapas", "Bebidas",
            "Combos", "Adicionales", "Postres", "Salsas", "Menú infantil"];
        var oferta = new (string Nombre, decimal Precio)[]
        {
            ("Burger de la casa", 7.50m), ("Pepito mixto", 8.75m), ("Perro gratinado", 4.75m),
            ("Salchipapas familiar", 9m), ("Té frío", 2.25m), ("Combo de pepito", 10.50m),
            ("Aros de cebolla", 3m), ("Churros", 3.25m), ("Salsa de ajo", .75m), ("Mini burger", 4.50m)
        };
        var catalogo = new List<Producto>();
        for (int i = 0; i < categorias.Length; i++)
        {
            string codigo = $"ACA-{i + 1:00}";
            var categoria = d.Categorias.Find(c => c.Nombre.Equals(categorias[i], StringComparison.OrdinalIgnoreCase));
            if (categoria is null)
            {
                categoria = new Categoria(Reglas.Id(d.Categorias, c => c.Id), categorias[i], "Categoría académica");
                d.Categorias.Add(categoria);
            }
            var producto = new Producto(0, categoria.Id, codigo, oferta[i].Nombre, "Producto académico", oferta[i].Precio, 0, 5);
            GuardarProducto(d, producto);
            producto = d.Productos[^1];
            catalogo.Add(producto);
            if (i != 0) Reglas.Mover(d, producto.Id, i == 1 ? 3 : 15, "Entrada", "Inventario al iniciar el escenario académico");
            d.Clientes.Add(new Cliente(Reglas.Id(d.Clientes, c => c.Id), $"Cliente académico {i + 1:00}", "", ""));
        }

        int idPedido = Reglas.Id(d.Pedidos, p => p.Id);
        int idPago = Reglas.Id(d.Pedidos.SelectMany(p => p.Pagos), p => p.Id);
        for (int i = 0; i < fechas.Length; i++)
        {
            int indice = i % catalogo.Count;
            var producto = catalogo[indice];
            int cantidad = 1 + i % 3;
            var fecha = fechas[i].AddHours(5);
            var linea = new LineaPedido(producto.Id, producto.Nombre, categorias[indice], cantidad, producto.Precio, 0);
            var historial = Tienda.Estados.Select((estado, paso) => new Historial(estado, fecha.AddMinutes(5 * paso), "")).ToArray();
            var pago = new Pago(idPago++, Tienda.Metodos[i % Tienda.Metodos.Count], linea.Subtotal, $"ACA-{i + 1:00}", "Confirmado",
                fecha.AddMinutes(20), fecha.AddMinutes(20));
            d.Pedidos.Add(new Pedido(idPedido++, fecha, Tienda.Modalidades[i % Tienda.Modalidades.Count],
                "Entregado", "Venta histórica académica", linea.Subtotal, 0, [linea], historial, [pago], "", Guid.NewGuid()));
        }

        var demora = DateTime.UtcNow.AddMinutes(-35);
        var item = catalogo[4];
        Reglas.Mover(d, item.Id, -1, "Salida", "Pedido académico pendiente");
        d.Pedidos.Add(new Pedido(idPedido, demora, "Local", "Pendiente", "Pedido académico demorado", item.Precio, 0,
            [new(item.Id, item.Nombre, categorias[4], 1, item.Precio, 0)], [new("Pendiente", demora, "")], [], "", Guid.NewGuid()));
        d.Metas.Add(new Meta(Reglas.Id(d.Metas, m => m.Id), "Meta académica", "Personalizada", 650m, inicio, hoy));
        d.DatosAcademicos = true;
    });
}
