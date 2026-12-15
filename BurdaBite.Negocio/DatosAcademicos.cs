using System.Security.Cryptography;
using System.Text;
using BurdaBite.Datos;
using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public sealed partial class Administracion
{
    private const string PrefijoEscenarioComercial = "Escenario comercial BurdaBite";
    private const string VentaAcademicaAnterior = "Venta histórica académica";

    private static readonly string[] CategoriasComerciales =
    [
        "Hamburguesas", "Pepitos", "Perros calientes", "Salchipapas", "Combos", "Bebidas", "Adicionales"
    ];

    private static readonly (string Codigo, string Categoria, string Nombre, string Descripcion, decimal Precio)[] OfertaComercial =
    [
        ("DEMO-01", "Hamburguesas", "Hamburguesa clásica", "Carne, queso, vegetales y salsa de la casa.", 6.50m),
        ("DEMO-02", "Pepitos", "Pepito de pollo", "Pan tostado, pollo, papas y salsa.", 7.25m),
        ("DEMO-03", "Perros calientes", "Perro venezolano", "Salchicha, repollo, papas y salsas.", 4.25m),
        ("DEMO-04", "Salchipapas", "Salchipapas", "Papas doradas, salchicha y salsa.", 5.50m),
        ("DEMO-05", "Bebidas", "Limonada", "Bebida de limón.", 2m),
        ("DEMO-06", "Combos", "Combo BurdaBite", "Hamburguesa, papas y bebida.", 9.50m),
        ("DEMO-07", "Adicionales", "Papas adicionales", "Porción de papas fritas.", 2.50m),
        ("DEMO-08", "Hamburguesas", "Hamburguesa doble", "Doble carne, doble queso, vegetales y salsa de la casa.", 8.75m),
        ("DEMO-09", "Hamburguesas", "Hamburguesa de pollo", "Pechuga de pollo, queso, lechuga y mayonesa.", 6.95m),
        ("DEMO-10", "Hamburguesas", "Hamburguesa vegetariana", "Medallón vegetal, queso, vegetales y salsa de yogur.", 6.75m),
        ("DEMO-11", "Hamburguesas", "Hamburguesa picante", "Carne, queso, jalapeños y salsa picante de la casa.", 7.25m),
        ("DEMO-12", "Pepitos", "Pepito de carne", "Pan tostado, carne, queso, papas y salsas.", 7.75m),
        ("DEMO-13", "Pepitos", "Pepito mixto", "Pan tostado, pollo, carne, queso y papas.", 8.75m),
        ("DEMO-14", "Pepitos", "Pepito de jamón y queso", "Pan tostado, jamón, queso fundido y vegetales.", 6.95m),
        ("DEMO-15", "Pepitos", "Pepito vegetariano", "Pan tostado, vegetales, queso, papas y salsa de yogur.", 6.75m),
        ("DEMO-16", "Perros calientes", "Perro gratinado", "Salchicha, queso gratinado, repollo y papas.", 4.75m),
        ("DEMO-17", "Perros calientes", "Perro doble", "Dos salchichas, queso, repollo, papas y salsas.", 5.75m),
        ("DEMO-18", "Perros calientes", "Perro crispy", "Salchicha, queso, cebolla crispy y salsa de la casa.", 5.25m),
        ("DEMO-19", "Perros calientes", "Perro de pollo", "Pollo, queso, repollo, papas y salsas.", 4.95m),
        ("DEMO-20", "Salchipapas", "Salchipapas familiar", "Porción familiar de papas, salchicha, queso y salsas.", 9m),
        ("DEMO-21", "Salchipapas", "Salchipapas gratinadas", "Papas, salchicha y abundante queso gratinado.", 6.50m),
        ("DEMO-22", "Salchipapas", "Salchipapas mixtas", "Papas, salchicha, pollo, carne y salsas.", 7.75m),
        ("DEMO-23", "Salchipapas", "Salchipapas picantes", "Papas, salchicha, jalapeños y salsa picante.", 6.25m),
        ("DEMO-24", "Combos", "Combo de pepito", "Pepito de pollo, papas y bebida.", 10.50m),
        ("DEMO-25", "Combos", "Combo de perro", "Perro venezolano, papas y bebida.", 7.50m),
        ("DEMO-26", "Combos", "Combo familiar", "Cuatro hamburguesas, dos porciones de papas y cuatro bebidas.", 22m),
        ("DEMO-27", "Combos", "Combo dúo", "Dos hamburguesas, una porción de papas y dos bebidas.", 17.50m),
        ("DEMO-28", "Bebidas", "Té frío", "Té frío de limón.", 2.25m),
        ("DEMO-29", "Bebidas", "Refresco", "Bebida carbonatada fría.", 1.75m),
        ("DEMO-30", "Bebidas", "Jugo de maracuyá", "Jugo frío de maracuyá.", 2.75m),
        ("DEMO-31", "Bebidas", "Malteada", "Malteada cremosa de vainilla o chocolate.", 3.75m),
        ("DEMO-32", "Adicionales", "Aros de cebolla", "Porción de aros de cebolla dorados.", 3m),
        ("DEMO-33", "Adicionales", "Queso adicional", "Porción adicional de queso fundido.", 1m),
        ("DEMO-34", "Adicionales", "Salsa de ajo", "Porción adicional de salsa de ajo.", .75m),
        ("DEMO-35", "Adicionales", "Tostones", "Porción de tostones con salsa de la casa.", 3.25m)
    ];

    public void CargarDatosAcademicos()
    {
        Autorizar();
        Reglas.Exigir(Demostracion, "Esta acción pertenece a la demostración local.");
        almacen!.Cambiar(d =>
        {
            // Cambiar agrega auditoría incluso si no hubo mutaciones; esta transacción local evita ese efecto al reejecutar.
            bool cambiado = CompletarEscenarioComercial(d);
            if (cambiado) d.Auditoria.Add(new EventoAuditoria(DateTime.UtcNow, nameof(CargarDatosAcademicos)));
            return true;
        });
    }

    private static bool CompletarEscenarioComercial(EstadoDemo d)
    {
        bool cambiado = false;
        var hoy = FechaPanama.Hoy;

        foreach (string nombre in CategoriasComerciales)
        {
            if (d.Categorias.Any(c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))) continue;
            d.Categorias.Add(new Categoria(Reglas.Id(d.Categorias, c => c.Id), nombre, "Categoría comercial de demostración"));
            cambiado = true;
        }

        foreach (var oferta in OfertaComercial)
        {
            var categoria = d.Categorias.Single(c => c.Nombre.Equals(oferta.Categoria, StringComparison.OrdinalIgnoreCase));
            var producto = d.Productos.Find(p => p.Codigo.Equals(oferta.Codigo, StringComparison.OrdinalIgnoreCase));
            if (producto is null)
            {
                GuardarProducto(d, new Producto(0, categoria.Id, oferta.Codigo, oferta.Nombre, oferta.Descripcion,
                    oferta.Precio, 0, 5, Imagen: ImagenComercial(oferta.Codigo)));
                cambiado = true;
                continue;
            }

            // Solo se completan campos vacíos: precios, nombres, stock y demás cambios posteriores se conservan.
            string descripcion = string.IsNullOrWhiteSpace(producto.Descripcion) ? oferta.Descripcion : producto.Descripcion;
            string imagen = producto.Imagen.Length == 0 ? ImagenComercial(oferta.Codigo) : producto.Imagen;
            if (descripcion == producto.Descripcion && imagen == producto.Imagen) continue;
            int indice = d.Productos.FindIndex(p => p.Id == producto.Id);
            d.Productos[indice] = producto with { Descripcion = descripcion, Imagen = imagen };
            cambiado = true;
        }

        for (int numero = 1; numero <= 30; numero++)
        {
            string nombre = NombreClienteComercial(numero);
            if (d.Clientes.Any(c => c.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))) continue;
            d.Clientes.Add(new Cliente(Reglas.Id(d.Clientes, c => c.Id), nombre,
                $"6000-{numero:0000}", $"cliente{numero:00}@demo.burdabite.invalid"));
            cambiado = true;
        }

        // Las 40 ventas de la versión anterior forman parte del mismo historial y nunca se vuelven a crear.
        int anteriores = Math.Min(200, d.Pedidos.Count(p => p.Observaciones == VentaAcademicaAnterior));
        var numeros = Enumerable.Range(anteriores + 1, 200 - anteriores)
            .Where(numero => d.Pedidos.All(p => p.Solicitud != SolicitudComercial(numero))).ToArray();
        var productos = OfertaComercial.ToDictionary(o => o.Codigo,
            o => d.Productos.Single(p => p.Codigo.Equals(o.Codigo, StringComparison.OrdinalIgnoreCase)),
            StringComparer.OrdinalIgnoreCase);
        var planes = numeros.Select(numero => CrearPlanComercial(numero, productos)).ToArray();
        cambiado |= PrepararInventarioComercial(d, planes, hoy);

        foreach (var plan in planes)
        {
            var lineas = new List<LineaPedido>();
            foreach (var item in plan.Lineas)
            {
                var producto = d.Productos.Single(p => p.Id == item.IdProducto);
                string categoria = d.Categorias.Find(c => c.Id == producto.IdCategoria)?.Nombre ?? item.Categoria;
                decimal descuento = plan.Cancelado || plan.Pendiente || plan.Numero % 9 != 0 || lineas.Count != 0
                    ? 0 : decimal.Round(producto.Precio * item.Cantidad * .10m, 2, MidpointRounding.AwayFromZero);
                lineas.Add(new LineaPedido(producto.Id, producto.Nombre, categoria, item.Cantidad, producto.Precio, descuento));
                MoverComercial(d, producto.Id, -item.Cantidad, "Salida",
                    $"{PrefijoEscenarioComercial} · Pedido {plan.Numero:000}", plan.Fecha);
            }

            if (plan.Cancelado)
            {
                foreach (var linea in lineas)
                    MoverComercial(d, linea.IdProducto, linea.Cantidad, "Devolucion",
                        $"{PrefijoEscenarioComercial} · Cancelación {plan.Numero:000}", plan.Fecha.AddMinutes(20));
            }

            decimal subtotal = lineas.Sum(l => l.Subtotal);
            decimal descuentoTotal = lineas.Sum(l => l.Descuento);
            var historial = HistorialComercial(plan);
            var pagos = PagoComercial(d, plan, subtotal - descuentoTotal);
            string observaciones = $"{PrefijoEscenarioComercial} · Pedido {plan.Numero:000} · {NombreClienteComercial(1 + (plan.Numero - 1) % 30)}";
            d.Pedidos.Add(new Pedido(Reglas.Id(d.Pedidos, p => p.Id), plan.Fecha,
                Tienda.Modalidades[(plan.Numero - 1) % Tienda.Modalidades.Count],
                plan.Cancelado ? "Cancelado" : plan.Pendiente ? "Pendiente" : "Entregado", observaciones,
                subtotal, descuentoTotal, [.. lineas], historial, pagos, TokenComercial(plan.Numero), SolicitudComercial(plan.Numero)));
            cambiado = true;
        }

        cambiado |= CompletarPromocionesComerciales(d, hoy);
        cambiado |= CompletarMetasComerciales(d, hoy);
        if (!d.DatosAcademicos)
        {
            d.DatosAcademicos = true;
            cambiado = true;
        }
        return cambiado;
    }

    private static string ImagenComercial(string codigo) => $"{codigo.ToLowerInvariant()}-comercial.png";

    private static string NombreClienteComercial(int numero) => $"Cliente ficticio {numero:00}";

    private static Guid SolicitudComercial(int numero) => new($"6f0b7b8d-0000-4000-8000-{numero:000000000000}");

    private static string TokenComercial(int numero) => Convert.ToHexString(SHA256.HashData(
        Encoding.UTF8.GetBytes($"BurdaBite · escenario comercial local · pedido {numero:000}")));

    private static PlanComercial CrearPlanComercial(int numero)
    {
        bool cancelado = numero % 19 == 0;
        bool pendiente = numero >= 193;
        int indice = (numero - 1) % OfertaComercial.Length;
        var items = new List<(int Indice, int Cantidad)> { (indice, 1 + numero % 3) };
        if (numero % 4 == 0)
            items.Add(((numero * 7 + 3) % OfertaComercial.Length, 1 + numero % 2));

        var lineas = new List<LineaComercial>();
        foreach (var item in items)
        {
            int actual = item.Indice;
            // Los dos productos destinados a quedar bajo/agotado no participan en cancelaciones.
            while (cancelado && actual is 32 or 33 || lineas.Any(l => l.Indice == actual))
                actual = (actual + 1) % OfertaComercial.Length;
            var oferta = OfertaComercial[actual];
            lineas.Add(new LineaComercial(actual, oferta.Codigo, oferta.Categoria, item.Cantidad));
        }

        DateTime fecha;
        if (pendiente)
        {
            int minutos = numero == 200 ? 35 : 180 - (numero - 193) * 20;
            fecha = DateTime.UtcNow.AddMinutes(-minutos);
        }
        else
        {
            // Las ventas cerradas terminan ayer; junto con hoy abarcan 90 días calendario de Panamá.
            int dia = (numero - 1) * 88 / 191;
            fecha = FechaPanama.Hoy.AddDays(-89 + dia)
                .AddHours(11 + numero * 3 % 10).AddMinutes(numero * 7 % 60).AddHours(5);
        }
        return new PlanComercial(numero, cancelado, pendiente, fecha, [.. lineas]);
    }

    private static bool PrepararInventarioComercial(EstadoDemo d, PlanComercial[] planes, DateTime hoy)
    {
        if (planes.Length == 0) return false;
        bool cambiado = false;
        var fecha = hoy.AddDays(-89).AddHours(5);
        string lote = $"Lote {planes[0].Numero:000}-{planes[^1].Numero:000}";
        foreach (var oferta in OfertaComercial)
        {
            var relacionados = planes.SelectMany(p => p.Lineas.Select(l => (Plan: p, Linea: l)))
                .Where(x => x.Linea.Codigo == oferta.Codigo).ToArray();
            if (relacionados.Length == 0) continue;
            int consumo = relacionados.Where(x => !x.Plan.Cancelado).Sum(x => x.Linea.Cantidad);
            int mayorCancelacion = relacionados.Where(x => x.Plan.Cancelado).Select(x => x.Linea.Cantidad)
                .DefaultIfEmpty().Max();
            int existenciaFinal = oferta.Codigo switch { "DEMO-33" => 3, "DEMO-34" => 0, _ => 12 };
            int requerido = consumo + mayorCancelacion + existenciaFinal;
            var producto = d.Productos.Single(p => p.Codigo.Equals(oferta.Codigo, StringComparison.OrdinalIgnoreCase));
            if (producto.Stock >= requerido) continue;
            MoverComercial(d, producto.Id, requerido - producto.Stock, "Entrada",
                $"{PrefijoEscenarioComercial} · {lote} · Inventario {oferta.Codigo}", fecha);
            cambiado = true;
        }
        return cambiado;
    }

    private static void MoverComercial(EstadoDemo d, int idProducto, int delta, string tipo, string motivo, DateTime fecha)
    {
        Reglas.Mover(d, idProducto, delta, tipo, motivo);
        d.Movimientos[^1] = d.Movimientos[^1] with { Fecha = fecha };
    }

    private static Historial[] HistorialComercial(PlanComercial plan)
    {
        if (plan.Pendiente) return [new Historial("Pendiente", plan.Fecha, "")];
        if (plan.Cancelado) return
        [
            new Historial("Pendiente", plan.Fecha, ""),
            new Historial("Cancelado", plan.Fecha.AddMinutes(20), "Cancelación ficticia del escenario comercial")
        ];
        return Tienda.Estados.Select((estado, paso) =>
            new Historial(estado, plan.Fecha.AddMinutes(paso * 7), "")).ToArray();
    }

    private static Pago[] PagoComercial(EstadoDemo d, PlanComercial plan, decimal total)
    {
        if (plan.Pendiente) return [];
        int id = Reglas.Id(d.Pedidos.SelectMany(p => p.Pagos), p => p.Id);
        string referencia = $"BC-{plan.Numero:0000}";
        if (plan.Cancelado)
            return [new Pago(id, Tienda.Metodos[(plan.Numero - 1) % Tienda.Metodos.Count], total, referencia,
                "Anulado", plan.Fecha.AddMinutes(10))];
        return [new Pago(id, Tienda.Metodos[(plan.Numero - 1) % Tienda.Metodos.Count], total, referencia,
            "Confirmado", plan.Fecha.AddMinutes(10), plan.Fecha.AddMinutes(15))];
    }

    private static bool CompletarPromocionesComerciales(EstadoDemo d, DateTime hoy)
    {
        bool cambiado = false;
        var definiciones = new (string Nombre, string Codigo, decimal Porcentaje, int DiasInicio, int DiasFin)[]
        {
            ("Promoción comercial · Clásica", "DEMO-01", 10m, -30, 15),
            ("Promoción comercial · Pepito", "DEMO-02", 12m, -21, 21),
            ("Promoción comercial · Combo", "DEMO-06", 8m, -14, 30),
            ("Promoción comercial · Bebida", "DEMO-28", 15m, -7, 7),
            ("Promoción comercial · Papas", "DEMO-07", 10m, -60, 10)
        };
        foreach (var definicion in definiciones)
        {
            if (d.Promociones.Any(p => p.Nombre.Equals(definicion.Nombre, StringComparison.OrdinalIgnoreCase))) continue;
            var producto = d.Productos.Single(p => p.Codigo.Equals(definicion.Codigo, StringComparison.OrdinalIgnoreCase));
            d.Promociones.Add(new Promocion(Reglas.Id(d.Promociones, p => p.Id), producto.Id, definicion.Nombre,
                definicion.Porcentaje, hoy.AddDays(definicion.DiasInicio).AddHours(5),
                hoy.AddDays(definicion.DiasFin).AddHours(5)));
            cambiado = true;
        }
        return cambiado;
    }

    private static bool CompletarMetasComerciales(EstadoDemo d, DateTime hoy)
    {
        bool cambiado = false;
        var inicioSemana = hoy.AddDays(-(int)hoy.DayOfWeek);
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
        var definiciones = new (string Nombre, string Tipo, decimal Objetivo, DateTime Inicio, DateTime Fin)[]
        {
            ("Meta comercial diaria", "Diaria", 250m, hoy, hoy),
            ("Meta comercial semanal", "Semanal", 1200m, inicioSemana, inicioSemana.AddDays(6)),
            ("Meta comercial mensual", "Mensual", 4500m, inicioMes, inicioMes.AddMonths(1).AddDays(-1)),
            ("Meta comercial 90 días", "Personalizada", 12000m, hoy.AddDays(-89), hoy)
        };
        foreach (var definicion in definiciones)
        {
            if (d.Metas.Any(m => m.Nombre.Equals(definicion.Nombre, StringComparison.OrdinalIgnoreCase))) continue;
            d.Metas.Add(new Meta(Reglas.Id(d.Metas, m => m.Id), definicion.Nombre, definicion.Tipo,
                definicion.Objetivo, definicion.Inicio, definicion.Fin));
            cambiado = true;
        }
        return cambiado;
    }

    private sealed record LineaComercial(int Indice, string Codigo, string Categoria, int Cantidad)
    {
        public int IdProducto { get; init; }
    }

    private sealed record PlanComercial(int Numero, bool Cancelado, bool Pendiente, DateTime Fecha, LineaComercial[] Lineas);

    private static PlanComercial CrearPlanComercial(int numero, IReadOnlyDictionary<string, Producto> productos)
    {
        var plan = CrearPlanComercial(numero);
        return plan with { Lineas = plan.Lineas.Select(l => l with { IdProducto = productos[l.Codigo].Id }).ToArray() };
    }
}
