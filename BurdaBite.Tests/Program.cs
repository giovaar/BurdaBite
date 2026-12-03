using System.Globalization;
using BurdaBite.Entidades;
using BurdaBite.Negocio;

string carpeta = Path.Combine(Path.GetTempPath(), $"BurdaBite.Tests-{Guid.NewGuid():N}");
Directory.CreateDirectory(carpeta);
int aprobadas = 0;
try
{
    string ruta = Path.Combine(carpeta, "demo.json");
    var tienda = new Tienda(ruta);
    var admin = tienda.AbrirAdministracion();
    await Caso("Catálogo y separación de permisos", async () =>
    {
        Afirmar(tienda.Demostracion && (await tienda.Catalogo()).Count == 7);
        Rechaza(() => admin.Productos());
        Rechaza(() => admin.Guardar(new Categoria(0, "No autorizado", "")));
        Rechaza(() => new Tienda(ruta, "Server=localhost;Database=Otra").AbrirAdministracion());
        await RechazaAsync(() => new Tienda(ruta, "Server=localhost;Database=Otra").Catalogo());
    });

    await Caso("Configuración de cuenta, hash y bloqueo", () =>
    {
        const string clave = "Prueba local exclusiva 2026";
        Afirmar(admin.RequiereConfiguracion());
        Rechaza(() => admin.Inicializar("Equipo", "corta"));
        admin.Inicializar("Equipo", clave);
        Afirmar(!File.ReadAllText(ruta).Contains(clave));
        Rechaza(() => admin.Inicializar("Otro", clave));
        var acceso = tienda.AbrirAdministracion();
        for (int i = 0; i < 3; i++) Rechaza(() => acceso.Iniciar("Equipo", "clave equivocada"));
        Rechaza(() => acceso.Iniciar("Equipo", clave), "Espera");
        admin.Iniciar(" eQuiPo ", clave);
        Afirmar(admin.Productos().Length == 7);
        return Task.CompletedTask;
    });

    Pedido? pedido = null;
    await Caso("Promociones, stock, idempotencia y seguimiento", async () =>
    {
        var inicio = DateTime.UtcNow.AddDays(-1);
        var fin = inicio.AddDays(2);
        admin.Guardar(new Promocion(0, 1, "Menor", 10, inicio, fin));
        admin.Guardar(new Promocion(0, 1, "Mayor", 20, inicio, fin));
        admin.Guardar(new Promocion(0, 1, "Vencida", 50, inicio.AddDays(-1), inicio));
        var item = (await tienda.Catalogo()).Single(x => x.Producto.Id == 1);
        Afirmar(item.DescuentoUnitario == 1.30m);
        await RechazaAsync(() => tienda.Pedir(Guid.NewGuid(), "Local", "", []));
        await RechazaAsync(() => tienda.Pedir(Guid.NewGuid(), "Local", "", [new(1, 1), new(2, 10_000)]));
        Afirmar(admin.Productos().Single(p => p.Id == 1).Stock == 20 && admin.Movimientos().Length == 0);
        Guid solicitud = Guid.NewGuid();
        pedido = await tienda.Pedir(solicitud, "Para llevar", "Sin salsa", [new(1, 2)]);
        var doble = await tienda.Pedir(solicitud, "Para llevar", "Sin salsa", [new(1, 2)]);
        Afirmar(pedido.Subtotal == 13m && pedido.Descuento == 2.60m && pedido.Total == 10.40m);
        Afirmar(doble.Id == pedido.Id && doble.Token == pedido.Token && admin.Pedidos().Length == 1);
        Afirmar(admin.Productos().Single(p => p.Id == 1).Stock == 18);
        await RechazaAsync(() => tienda.Seguir(pedido.Id.ToString(CultureInfo.InvariantCulture)));
        Afirmar((await tienda.Seguir(pedido.Token.ToLowerInvariant()))?.Estado == "Pendiente");
        Afirmar(await tienda.Seguir(new string('0', 64)) is null);
    });

    await Caso("Pagos, cocina, informes y metas", async () =>
    {
        var p = pedido!;
        Rechaza(() => admin.EstadoPedido(p.Id, "Pendiente", "Listo"));
        Rechaza(() => admin.RegistrarPago(p.Id, "Yappy", p.Total + .01m, ""));
        admin.RegistrarPago(p.Id, "Yappy", 2.50m, "Referencia demo");
        int pago = admin.Pedidos().Single().Pagos.Single().Id;
        admin.EstadoPago(p.Id, pago, "Confirmado");
        Rechaza(() => admin.EstadoPago(p.Id, pago, "Anulado"));
        Rechaza(() => admin.EstadoPedido(p.Id, "Pendiente", "Cancelado", "Motivo"));
        var hoy = FechaPanama.Hoy;
        admin.Guardar(new Meta(0, "Primer día", "Diaria", 10m, hoy, hoy));
        Afirmar(admin.Metas().Single().Alcanzado == 2.50m && admin.Metas().Single().Porcentaje == 25m);
        var venta = admin.Ventas(hoy, hoy, "Categoría").Single();
        Afirmar(venta.Bruto == 13m && venta.Neto == 10.40m && venta.Unidades == 2 && venta.Pedidos == 1);
        Afirmar(admin.Cobros(hoy, hoy).Single().Cobrado == 2.50m);
        for (int i = 0; i < Tienda.Estados.Count - 1; i++)
            admin.EstadoPedido(p.Id, Tienda.Estados[i], Tienda.Estados[i + 1]);
        Afirmar((await tienda.Seguir(p.Token))?.Estado == "Entregado");
        Afirmar(admin.Pedidos().Single().Historial.Length == 5);
    });

    await Caso("Cancelación, devolución y alertas", async () =>
    {
        var p = await tienda.Pedir(Guid.NewGuid(), "Delivery", "", [new(2, 2)], new("", "60000000", "Dirección ficticia de prueba"));
        admin.RegistrarPago(p.Id, "Efectivo", p.Total, "");
        admin.EstadoPedido(p.Id, "Pendiente", "Cancelado", "Prueba de devolución");
        Afirmar(admin.Pedidos().Single(x => x.Id == p.Id).Pagos.Single().Estado == "Anulado");
        Afirmar(admin.Productos().Single(x => x.Id == 2).Stock == 20);
        Afirmar(admin.Movimientos().Any(m => m.IdProducto == 2 && m.Tipo == "Devolucion" && m.Cantidad == 2));
        admin.Inventario(2, "Salida", 20, "Prueba de alerta");
        Afirmar(admin.AlertasStock().Any(x => x.Id == 2 && x.Stock == 0));
        await RechazaAsync(() => tienda.Pedir(Guid.NewGuid(), "Local", "", [new(2, 1)]));
        var producto = admin.Productos().Single(x => x.Id == 2);
        admin.Guardar(producto with { Stock = 99, Activo = false });
        Afirmar(admin.Productos().Single(x => x.Id == 2).Stock == 0);
        Afirmar((await tienda.Catalogo()).All(x => x.Producto.Id != 2));
    });

    await Caso("Importación transaccional y exportación segura", () =>
    {
        string csv = Path.Combine(carpeta, "productos.csv");
        const string encabezado = "Codigo,Nombre,Categoria,Precio,Descripcion,StockMinimo\n";
        const string fila = "NUEVO,\"Agua, fría\",Bebidas,1.50,Sin azúcar,3\n";
        File.WriteAllText(csv, encabezado + fila + fila);
        Rechaza(() => admin.VistaPreviaCsv(csv));
        File.WriteAllText(csv, encabezado + fila);
        var productos = admin.VistaPreviaCsv(csv);
        Afirmar(productos.Single().Nombre == "Agua, fría");
        Rechaza(() => admin.Importar([productos[0], productos[0]]));
        Afirmar(admin.Productos().All(p => p.Codigo != "NUEVO"));
        admin.Importar(productos);
        Afirmar(admin.Productos().Single(p => p.Codigo == "NUEVO").Stock == 0);
        Rechaza(() => admin.VistaPreviaCsv(csv));
        admin.ExportarCsv(csv, [new(" =5+5", 1, 1, 10, 0, 10, 10)]);
        Afirmar(File.ReadAllText(csv).Contains("\"' =5+5\",1,1,10.00"));
        return Task.CompletedTask;
    });

    await Caso("Persistencia y cierre de sesión", () =>
    {
        admin.Salir();
        Rechaza(() => admin.Pedidos());
        var nueva = new Tienda(ruta).AbrirAdministracion();
        nueva.Iniciar("equipo", "Prueba local exclusiva 2026");
        Afirmar(nueva.Pedidos().Length == 2 && nueva.Productos().Length == 8);
        return Task.CompletedTask;
    });
    await Caso("Ajustes de inventario y auditoría persistente", () =>
    {
        var acceso = tienda.AbrirAdministracion();
        acceso.Iniciar("equipo", "Prueba local exclusiva 2026");
        int antes = acceso.Auditoria().Length;
        acceso.Inventario(3, "Ajuste", 0, "Conteo de existencias");
        Rechaza(() => acceso.Inventario(3, "Salida", 1, "Salida inválida"));
        acceso.Inventario(3, "Devolucion", 4, "Devolución");
        acceso.Guardar(acceso.Productos().Single(p => p.Id == 3) with { Imagen = "perro.png" });
        Rechaza(() => acceso.Guardar(acceso.Productos().Single(p => p.Id == 3) with { Imagen = "../no.png" }));
        Afirmar(acceso.Productos().Single(p => p.Id == 3) is { Stock: 4, Imagen: "perro.png" });
        Afirmar(acceso.Movimientos().Any(x => x.IdProducto == 3 && x.Tipo == "Ajuste" && x.Nuevo == 0));
        Afirmar(acceso.Auditoria().Length == antes + 3);
        acceso.Salir();
        Rechaza(() => acceso.Auditoria());
        return Task.CompletedTask;
    });

    await Caso("Pedidos simultáneos y referencia de pago única", async () =>
    {
        var acceso = tienda.AbrirAdministracion();
        acceso.Iniciar("equipo", "Prueba local exclusiva 2026");
        var id = Guid.NewGuid();
        var mismo = await Task.WhenAll(
            tienda.Pedir(id, "Local", "", [new(3, 3)]),
            new Tienda(ruta).Pedir(id, "Local", "", [new(3, 3)]));
        Afirmar(mismo[0].Id == mismo[1].Id && acceso.Productos().Single(p => p.Id == 3).Stock == 1);
        var otro = await tienda.Pedir(Guid.NewGuid(), "Local", "", [new(3, 1)]);
        await RechazaAsync(() => tienda.Pedir(Guid.NewGuid(), "Local", "", [new(3, 1)]));
        acceso.RegistrarPago(mismo[0].Id, "Yappy", 1m, "TX-ÚNICA");
        Rechaza(() => acceso.RegistrarPago(otro.Id, "Yappy", 1m, " tx-única "));
        Afirmar(acceso.Pedidos().Single(p => p.Id == otro.Id).Pagos.Length == 0);
    });

    await Caso("Escenario académico y alertas de demora", () =>
    {
        var local = tienda.AbrirAdministracion();
        local.Iniciar("equipo", "Prueba local exclusiva 2026");
        local.CargarDatosAcademicos();
        Rechaza(local.CargarDatosAcademicos);
        var pedidos = local.Pedidos();
        var historicos = pedidos.Where(p => p.Observaciones == "Venta histórica académica").ToArray();
        Afirmar(historicos.Length == 40 && (historicos.Max(p => p.Fecha) - historicos.Min(p => p.Fecha)).TotalDays == 78);
        Afirmar(local.Categorias().Length >= 10 && local.Clientes().Length >= 10);
        Afirmar(local.Demorados().Any(p => p.Observaciones == "Pedido académico demorado"));
        Afirmar(local.AlertasStock().Any(p => p.Codigo.StartsWith("ACA-") && p.Stock == 0));
        Afirmar(local.Metas().Any(m => m.Meta.Nombre == "Meta académica" && m.Alcanzado > 0));
        return Task.CompletedTask;
    });
    await Caso("Escenario académico conserva la hora de Panamá", () =>
    {
        var acceso = tienda.AbrirAdministracion();
        acceso.Iniciar("equipo", "Prueba local exclusiva 2026");
        var historicos = acceso.Pedidos().Where(p => p.Observaciones == "Venta histórica académica").ToArray();
        Afirmar(historicos.Length == 40 && historicos.All(p => FechaPanama.Local(p.Fecha).Hour == 17)
            && historicos.SelectMany(p => p.Historial).All(h => FechaPanama.Local(h.Fecha).Hour == 17)
            && historicos.SelectMany(p => p.Pagos).All(p => FechaPanama.Local(p.FechaConfirmacion ?? p.Fecha).Hour == 17));
        return Task.CompletedTask;
    });

    await Caso("Escenario académico genera referencias de pago únicas", () =>
    {
        var acceso = tienda.AbrirAdministracion();
        acceso.Iniciar("equipo", "Prueba local exclusiva 2026");
        var pagos = acceso.Pedidos().Where(p => p.Observaciones == "Venta histórica académica")
            .SelectMany(p => p.Pagos).ToArray();
        Afirmar(pagos.Length == 40 && pagos.All(p => p.Referencia.StartsWith("ACA-", StringComparison.Ordinal))
            && pagos.Select(p => $"{p.Metodo}\0{p.Referencia}").Distinct(StringComparer.OrdinalIgnoreCase).Count() == pagos.Length);
        return Task.CompletedTask;
    });

    await Caso("Informes rechazan agrupaciones desconocidas", () =>
    {
        var acceso = tienda.AbrirAdministracion();
        acceso.Iniciar("equipo", "Prueba local exclusiva 2026");
        var hoy = FechaPanama.Hoy;
        Rechaza(() => acceso.Ventas(hoy, hoy, "Proveedor"), "agrupación");
        return Task.CompletedTask;
    });

    await Caso("CSV con encabezado mal formado devuelve error de negocio", () =>
    {
        var acceso = tienda.AbrirAdministracion();
        acceso.Iniciar("equipo", "Prueba local exclusiva 2026");
        string csv = Path.Combine(carpeta, "encabezado-mal-formado.csv");
        File.WriteAllText(csv, "\"Codigo,Nombre,Categoria,Precio,Descripcion,StockMinimo\n");
        Rechaza(() => acceso.VistaPreviaCsv(csv), "CSV mal formado");
        return Task.CompletedTask;
    });

    await Caso("Transiciones de cocina validan el motivo sin persistir cambios", () =>
    {
        var acceso = tienda.AbrirAdministracion();
        acceso.Iniciar("equipo", "Prueba local exclusiva 2026");
        var pedidoDemorado = acceso.Pedidos().Single(p => p.Observaciones == "Pedido académico demorado");
        int auditoria = acceso.Auditoria().Length;
        Rechaza(() => acceso.EstadoPedido(pedidoDemorado.Id, "Pendiente", "Confirmado", new string('x', 251)));
        Afirmar(acceso.Pedidos().Single(p => p.Id == pedidoDemorado.Id).Estado == "Pendiente"
            && acceso.Auditoria().Length == auditoria);
        return Task.CompletedTask;
    });

    await Caso("Diagnóstico y separación de conexiones", async () =>
    {
        const string publico = "BURGERBITE_CONNECTION_STRING";
        const string privado = "BURGERBITE_ADMIN_CONNECTION_STRING";
        string? previoPublico = Environment.GetEnvironmentVariable(publico);
        string? previoPrivado = Environment.GetEnvironmentVariable(privado);
        try
        {
            Environment.SetEnvironmentVariable(publico, "destino no válido");
            Environment.SetEnvironmentVariable(privado, null);
            Afirmar((await Tienda.DiagnosticarAzure(false)).Contains("inválida"));
            Afirmar((await Tienda.DiagnosticarAzure(true)).Contains("sin configurar"));
            Afirmar(!Tienda.Abrir().Demostracion);
        }
        finally
        {
            Environment.SetEnvironmentVariable(publico, previoPublico);
            Environment.SetEnvironmentVariable(privado, previoPrivado);
        }
    });
    await Caso("Retirar, agotar, reactivar y reponer conserva los pedidos", async () =>
    {
        var local = new Tienda(Path.Combine(carpeta, "productos-demo.json"));
        var acceso = local.AbrirAdministracion();
        acceso.Inicializar("Equipo", "Prueba local exclusiva 2026");
        acceso.Iniciar("Equipo", "Prueba local exclusiva 2026");
        var venta = await local.Pedir(Guid.NewGuid(), "Local", "", [new(1, 2)]);
        var producto = acceso.Productos().Single(p => p.Id == 1);
        acceso.Guardar(producto with { Activo = false });
        Afirmar(acceso.Productos().Length == 7 && acceso.Productos().Single(p => p.Id == 1).Stock == 18);
        Afirmar((await local.Catalogo()).All(a => a.Producto.Id != 1));
        Afirmar(acceso.Pedidos().Single().Lineas.Single() == venta.Lineas.Single());
        acceso.Inventario(1, "Ajuste", 0, "Agotar para probar reposición");
        acceso.Guardar(acceso.Productos().Single(p => p.Id == 1) with { Activo = true });
        Afirmar((await local.Catalogo()).All(a => a.Producto.Id != 1));
        Afirmar(acceso.Productos().Any(p => p.Id == 1 && p.Activo && p.Stock == 0));
        await RechazaAsync(() => local.Pedir(Guid.NewGuid(), "Local", "", [new(1, 1)]));
        acceso.Inventario(1, "Entrada", 5, "Reposición de producto agotado");
        Afirmar((await local.Catalogo()).Single(a => a.Producto.Id == 1).Producto.Stock == 5);
        await local.Pedir(Guid.NewGuid(), "Local", "", [new(1, 1)]);
        Afirmar(acceso.Productos().Single(p => p.Id == 1).Stock == 4 && acceso.Pedidos().Length == 2);
        await local.Pedir(Guid.NewGuid(), "Local", "", [new(1, 4)]);
        Afirmar((await local.Catalogo()).All(a => a.Producto.Id != 1));
        foreach (var disponible in acceso.Productos().Where(p => p.Stock > 0))
            acceso.Inventario(disponible.Id, "Ajuste", 0, "Comprobar menú sin existencias");
        Afirmar((await local.Catalogo()).Count == 0 && acceso.Productos().Length == 7);
    });

    await Caso("Diez clientes con veinte pedidos, pagos e inventario coherentes", () =>
    {
        var acceso = new Tienda(Path.Combine(carpeta, "clientes-demo.json")).AbrirAdministracion();
        Rechaza(acceso.CargarClientesYPedidos);
        acceso.Inicializar("Equipo", "Prueba local exclusiva 2026");
        acceso.Iniciar("Equipo", "Prueba local exclusiva 2026");
        acceso.Guardar(new Cliente(0, "Nestor Martinez", "", ""));
        acceso.CargarClientesYPedidos();
        var clientes = acceso.Clientes();
        var pedidos = acceso.Pedidos();
        Afirmar(clientes.Length == 10 && pedidos.Length == 20);
        foreach (string nombre in new[] { "Nestor Martinez", "Giovanny Arpaia", "David Delgado", "Luis Chung" })
            Afirmar(clientes.Count(c => c.Nombre == nombre) == 1);
        Afirmar(clientes.All(c => pedidos.Count(p => p.IdCliente == c.Id && p.Cliente == c.Nombre) == 2));
        Afirmar(pedidos.All(p => p.Lineas.Length >= 2 && p.Subtotal == p.Lineas.Sum(l => l.Subtotal)
            && p.Descuento == p.Lineas.Sum(l => l.Descuento) && p.Pagos.Sum(x => x.Monto) <= p.Total));
        Afirmar(pedidos.All(p => p.Token.Length == 64) && pedidos.Select(p => p.Token).Distinct().Count() == 20);
        Afirmar(pedidos.Select(p => FechaPanama.Local(p.Fecha).Date).Distinct().Count() == 20);
        foreach (string estado in new[] { "Pendiente", "Confirmado", "Anulado" })
            Afirmar(pedidos.SelectMany(p => p.Pagos).Any(p => p.Estado == estado));
        foreach (var producto in acceso.Productos())
        {
            int vendido = pedidos.Where(p => p.Estado != "Cancelado").SelectMany(p => p.Lineas)
                .Where(l => l.IdProducto == producto.Id).Sum(l => l.Cantidad);
            Afirmar(producto.Stock == 120 - vendido);
        }
        var antes = File.ReadAllText(Path.Combine(carpeta, "clientes-demo.json"));
        Rechaza(acceso.CargarClientesYPedidos, "ya se cargaron");
        Afirmar(antes == File.ReadAllText(Path.Combine(carpeta, "clientes-demo.json")));
        var nueva = new Tienda(Path.Combine(carpeta, "clientes-demo.json")).AbrirAdministracion();
        nueva.Iniciar("Equipo", "Prueba local exclusiva 2026");
        Rechaza(nueva.CargarClientesYPedidos);
        Afirmar(nueva.Pedidos().All(p => clientes.Any(c => c.Id == p.IdCliente && c.Nombre == p.Cliente)));
        return Task.CompletedTask;
    });

    await Caso("Unidades por producto excluyen cancelados y conservan ventas de retirados", () =>
    {
        var acceso = new Tienda(Path.Combine(carpeta, "clientes-demo.json")).AbrirAdministracion();
        acceso.Iniciar("Equipo", "Prueba local exclusiva 2026");
        var hoy = FechaPanama.Hoy;
        var pedidos = acceso.Pedidos().Where(p => p.Estado != "Cancelado").ToArray();
        var producto = acceso.Productos()[0];
        acceso.Guardar(producto with { Activo = false });
        var ventas = acceso.Ventas(hoy.AddDays(-30), hoy, "Producto");
        Afirmar(ventas.Sum(v => v.Unidades) == pedidos.SelectMany(p => p.Lineas).Sum(l => l.Cantidad));
        Afirmar(ventas.Sum(v => v.Neto) == pedidos.Sum(p => p.Total));
        Afirmar(ventas.Single(v => v.Grupo == producto.Nombre).Unidades == pedidos.SelectMany(p => p.Lineas)
            .Where(l => l.IdProducto == producto.Id).Sum(l => l.Cantidad));
        Afirmar(acceso.Ventas(hoy.AddDays(1), hoy.AddDays(2), "Producto").Length == 0);
        return Task.CompletedTask;
    });

    await Caso("Factura conserva cliente, detalle, descuentos, total y datos históricos", () =>
    {
        var acceso = new Tienda(Path.Combine(carpeta, "clientes-demo.json")).AbrirAdministracion();
        acceso.Iniciar("Equipo", "Prueba local exclusiva 2026");
        var p = acceso.Pedidos().First(p => p.Descuento > 0);
        string texto = string.Join("\n", Facturacion.Lineas(p, true, "Contacto de prueba"));
        Afirmar(texto.Contains("Demostración local") && texto.Contains($"Pedido #{p.Id}")
            && texto.Contains(p.Cliente) && texto.Contains($"Total ${p.Total:F2}") && texto.Contains($"Descuentos ${p.Descuento:F2}"));
        Afirmar(p.Lineas.All(l => texto.Contains($"{l.Cantidad} × {l.Producto}") && texto.Contains($"${l.Precio:F2} c/u")));
        var anterior = p with { IdCliente = null, Cliente = "", DescuentoPorLineaDisponible = false, Pagos = [] };
        string historico = string.Join("\n", Facturacion.Lineas(anterior, false, ""));
        Afirmar(historico.Contains("Consumidor final") && historico.Contains("Descuento histórico") && historico.Contains("Sin pagos registrados"));
        string json = System.Text.Json.JsonSerializer.Serialize(anterior);
        var objeto = System.Text.Json.Nodes.JsonNode.Parse(json)!.AsObject();
        objeto.Remove("IdCliente");
        objeto.Remove("Cliente");
        var recuperado = System.Text.Json.JsonSerializer.Deserialize<Pedido>(objeto.ToJsonString())!;
        Afirmar(recuperado.IdCliente is null && recuperado.Cliente == "" && recuperado.Total == anterior.Total);
        return Task.CompletedTask;
    });

    await Caso("Configuración requiere sesión, persiste y modifica las alertas", () =>
    {
        var local = new Tienda(Path.Combine(carpeta, "clientes-demo.json"));
        var acceso = local.AbrirAdministracion();
        Rechaza(() => acceso.Configuracion());
        Rechaza(() => acceso.GuardarConfiguracion(new("No autorizado")));
        acceso.Iniciar("Equipo", "Prueba local exclusiva 2026");
        var anterior = acceso.Configuracion();
        try
        {
            Rechaza(() => acceso.GuardarConfiguracion(new("", 4, 30)));
            Rechaza(() => acceso.GuardarConfiguracion(new("", 15, 241)));
            acceso.GuardarConfiguracion(new("Contacto ficticio de prueba", 20, 60));
            Afirmar(new Tienda(Path.Combine(carpeta, "otra-instancia.json")).Configuracion() == new ConfiguracionRestaurante("Contacto ficticio de prueba", 20, 60));
            var historico = tienda.AbrirAdministracion();
            historico.Iniciar("Equipo", "Prueba local exclusiva 2026");
            Afirmar(historico.Demorados().All(p => p.Observaciones != "Pedido académico demorado"));
            acceso.GuardarConfiguracion(new("Contacto ficticio de prueba", 20, 5));
            Afirmar(historico.Demorados().Any(p => p.Observaciones == "Pedido académico demorado"));
        }
        finally { acceso.GuardarConfiguracion(anterior); }
        return Task.CompletedTask;
    });

    await Caso("Cliente opcional y Delivery completo sin duplicar en reintentos", async () =>
    {
        var local = new Tienda(Path.Combine(carpeta, "entregas-demo.json"));
        var acceso = local.AbrirAdministracion();
        acceso.Inicializar("Equipo", "Prueba local exclusiva 2026");
        acceso.Iniciar("Equipo", "Prueba local exclusiva 2026");
        await RechazaAsync(() => local.Pedir(Guid.NewGuid(), "Delivery", "", [new(1, 1)]));
        await RechazaAsync(() => local.Pedir(Guid.NewGuid(), "Delivery", "", [new(1, 1)], new("Cliente de prueba", "123", "Dirección ficticia")));
        Afirmar(acceso.Productos().Single(p => p.Id == 1).Stock == 20 && acceso.Clientes().Length == 0);
        acceso.Guardar(new Cliente(0, "Cliente de prueba", "", ""));
        Guid solicitudCliente = Guid.NewGuid();
        var datos = new DatosClientePedido("Cliente de prueba", "60000000", "Dirección ficticia de prueba");
        var p = await local.Pedir(solicitudCliente, "Delivery", "Sin salsa", [new(1, 1)], datos);
        var repetido = await local.Pedir(solicitudCliente, "Delivery", "Otras notas", [new(2, 1)], new("Otra persona", "61111111", "Otra dirección ficticia"));
        Afirmar(p.Id == repetido.Id && repetido.Cliente == datos.Nombre && repetido.Direccion == datos.Direccion);
        Afirmar(acceso.Clientes().Length == 1 && p.IdCliente == acceso.Clientes().Single().Id);
        Afirmar(acceso.Clientes().Single().Telefono == datos.Telefono);
        var siguiente = await local.Pedir(Guid.NewGuid(), "Local", "", [new(1, 1)], datos);
        Afirmar(siguiente.IdCliente == p.IdCliente && siguiente.Direccion == "" && acceso.Clientes().Length == 1);
        var consumidor = await local.Pedir(Guid.NewGuid(), "Para llevar", "", [new(2, 1)]);
        Afirmar(consumidor.IdCliente is null && consumidor.Cliente == "");
        var persistido = new Tienda(Path.Combine(carpeta, "entregas-demo.json")).AbrirAdministracion();
        persistido.Iniciar("Equipo", "Prueba local exclusiva 2026");
        var entrega = persistido.Pedidos().Single(x => x.Id == p.Id);
        Afirmar(entrega.Direccion == datos.Direccion && entrega.Telefono == datos.Telefono);
        var factura = string.Join("\n", Facturacion.Lineas(entrega, true, ""));
        Afirmar(factura.Contains(datos.Direccion) && factura.Contains(datos.Telefono));
    });

    await Caso("Datos de entrega conservan el contrato de observaciones y sus límites", () =>
    {
        var datos = DatosEntrega.Validar(new("Cliente de prueba", "60000000", "Dirección ficticia"), "Delivery");
        string notas = DatosEntrega.ParaObservaciones("Sin salsa\nLlamar al llegar", datos);
        var p = pedido! with { Observaciones = notas, Cliente = "", Telefono = "", Direccion = "" };
        var recuperado = DatosEntrega.Recuperar(p);
        Afirmar(recuperado.Cliente == datos.Nombre && recuperado.Telefono == datos.Telefono && recuperado.Direccion == datos.Direccion
            && recuperado.Observaciones == "Sin salsa\nLlamar al llegar");
        Rechaza(() => DatosEntrega.ParaObservaciones(new string('x', 500), datos), "demasiado largos");
        Rechaza(() => DatosEntrega.Validar(new("Nombre\nOtra línea"), "Local"));
        Afirmar(DatosEntrega.Recuperar(p with { Observaciones = "Texto anterior" }).Observaciones == "Texto anterior");
        return Task.CompletedTask;
    });

    await Caso("Menú presenta platos y combos antes que bebidas y adicionales", async () =>
    {
        var menu = await new Tienda(Path.Combine(carpeta, "menu-orden.json")).Catalogo();
        Afirmar(menu[0].Categoria == "Hamburguesas");
        int combo = menu.FindIndex(a => a.Categoria == "Combos");
        int bebida = menu.FindIndex(a => a.Categoria == "Bebidas");
        int adicional = menu.FindIndex(a => a.Categoria == "Adicionales");
        Afirmar(combo >= 0 && combo < bebida && bebida < adicional);
    });

    await Caso("Catálogo real conserva historial, crea respaldo y no repone stock al reiniciar", async () =>
    {
        string archivo = Path.Combine(carpeta, "catalogo-real.json");
        var local = new Tienda(archivo);
        var acceso = local.AbrirAdministracion();
        acceso.Inicializar("Equipo", "Prueba local exclusiva 2026");
        acceso.Iniciar("Equipo", "Prueba local exclusiva 2026");
        var anterior = await local.Pedir(Guid.NewGuid(), "Local", "Pedido anterior al catálogo", [new(1, 1)]);
        var ajustesPrevios = acceso.Configuracion();
        try
        {
            acceso.GuardarConfiguracion(new("Contacto anterior de prueba", 20, 45));
            string antes = File.ReadAllText(archivo);
            local.AplicarCatalogoAutorizado();
            var reales = acceso.Productos().Where(p => p.Codigo.StartsWith("BURDA-")).ToArray();
            Afirmar(reales.Length == 40 && reales.All(p => p.Stock == 20));
            Afirmar(acceso.Productos().Length == 47 && acceso.Productos().Where(p => p.Codigo.StartsWith("DEMO-")).All(p => !p.Activo));
            Afirmar((await local.Catalogo()).Count == 40);
            var conservado = acceso.Pedidos().Single();
            Afirmar(conservado.Total == anterior.Total && conservado.Lineas.Single() == anterior.Lineas.Single());
            var respaldos = Directory.GetFiles(carpeta, "catalogo-real.json.antes-catalogo-burda-*.bak");
            Afirmar(respaldos.Length == 1 && File.ReadAllText(respaldos[0]) == antes);
            Afirmar(acceso.Configuracion() == new ConfiguracionRestaurante(CatalogoBurda.Perfil.Contacto, 20, 45));
            var producto = reales.Single(p => p.Nombre == "BurdaBurger");
            await local.Pedir(Guid.NewGuid(), "Para llevar", "", [new(producto.Id, 1)]);
            acceso.GuardarConfiguracion(new("Contacto editado después", 20, 45));
            var otra = new Tienda(archivo);
            otra.AplicarCatalogoAutorizado();
            Afirmar(acceso.Productos().Single(p => p.Id == producto.Id).Stock == 19);
            Afirmar(Directory.GetFiles(carpeta, "catalogo-real.json.antes-catalogo-burda-*.bak").Length == 1);
            Afirmar(acceso.Configuracion().Contacto == "Contacto editado después");
            Afirmar(acceso.Movimientos().Count(m => m.Motivo.Contains("Stock ficticio autorizado")) == 40);
            Rechaza(() => new Tienda(archivo, "Server=localhost;Database=Otra").AplicarCatalogoAutorizado());
        }
        finally { acceso.GuardarConfiguracion(ajustesPrevios); }
    });

    await Caso("Perfil y precios comerciales coinciden con los datos autorizados", () =>
    {
        Afirmar(CatalogoBurda.Perfil.Nombre == "BURDABITES" && CatalogoBurda.Perfil.Telefono == "67971179");
        Afirmar(CatalogoBurda.Perfil.Horario == "Todos los días de 6:30 p. m. a 11:30 p. m.");
        Afirmar(CatalogoBurda.Productos.Count == 40 && CatalogoBurda.Productos.Count(p => p.Imagen.Length > 0) == 10);
        Afirmar(CatalogoBurda.Productos.Single(p => p.Nombre == "BurdaBurger").Precio == 10m);
        Afirmar(CatalogoBurda.Productos.Single(p => p.Nombre == "BurDog").Precio == 3.50m);
        Afirmar(CatalogoBurda.Productos.Single(p => p.Nombre == "Burda Crew").Precio == 27m);
        Afirmar(CatalogoBurda.Productos.All(p => p.Descripcion.Length <= 500 && p.Precio > 0));
        return Task.CompletedTask;
    });

    Console.WriteLine($"{aprobadas} pruebas aprobadas.");
}
finally
{
    foreach (string archivo in Directory.GetFiles(carpeta)) File.Delete(archivo);
    Directory.Delete(carpeta);
}

async Task Caso(string nombre, Func<Task> prueba)
{
    await prueba();
    aprobadas++;
    Console.WriteLine($"OK  {nombre}");
}

static void Afirmar(bool condicion)
{
    if (!condicion) throw new InvalidOperationException("La aserción de la prueba falló.");
}

static void Rechaza(Action accion, string? mensaje = null)
{
    try { accion(); }
    catch (ReglaException ex) when (mensaje is null || ex.Message.Contains(mensaje)) { return; }
    throw new InvalidOperationException("Se esperaba un rechazo de negocio.");
}

static async Task RechazaAsync(Func<Task> accion)
{
    try { await accion(); }
    catch (ReglaException) { return; }
    throw new InvalidOperationException("Se esperaba un rechazo de negocio.");
}
