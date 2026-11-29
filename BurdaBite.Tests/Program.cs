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
        var p = await tienda.Pedir(Guid.NewGuid(), "Delivery", "", [new(2, 2)]);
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
