using System.Globalization;
using System.Text.Json;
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

    await Caso("Carrito valida cada campo y admite las tres modalidades y cuatro métodos", () =>
    {
        var sql = new Tienda(ruta, Tienda.ConexionLocal);
        var cliente = new DatosClientePedido("Cliente académico", "60000000", "Dirección ficticia");
        foreach (string modo in Tienda.Modalidades)
        foreach (string metodo in Tienda.Metodos)
            sql.ValidarPedido(modo, "", cliente, metodo);
        foreach (var (modo, datos, nota, pago, campo) in new[]
        {
            ("", cliente, "", "Efectivo", CampoPedido.Modalidad),
            ("Local", cliente, "", "", CampoPedido.Pago),
            ("Local", cliente with { Nombre = "A\nB" }, "", "Efectivo", CampoPedido.Cliente),
            ("Delivery", cliente with { Telefono = "" }, "", "Efectivo", CampoPedido.Telefono),
            ("Delivery", cliente with { Direccion = "" }, "", "Efectivo", CampoPedido.Direccion),
            ("Delivery", cliente, new string('x', 500), "Efectivo", CampoPedido.Observaciones)
        })
        {
            try
            {
                sql.ValidarPedido(modo, nota, datos, pago);
                throw new InvalidOperationException($"Se esperaba una validación de {campo}.");
            }
            catch (CampoPedidoException error) { Afirmar(error.Campo == campo); }
        }
        return Task.CompletedTask;
    });

    await Caso("Informe histórico muestra bruto y unidades sin distribuir descuentos", () =>
    {
        string archivo = Path.Combine(carpeta, "descuentos.json");
        var historial = new Tienda(archivo).AbrirAdministracion();
        string clave = Guid.NewGuid().ToString("N");
        historial.Inicializar("Prueba de informe", clave);
        historial.Iniciar("Prueba de informe", clave);
        var fecha = DateTime.UtcNow;
        var lineas = new[]
        {
            new LineaPedido(2, "B", "Categoría B", 1, 10m, 0) { DescuentoInformado = false },
            new LineaPedido(1, "A", "Categoría A", 1, 10m, 0) { DescuentoInformado = false },
            new LineaPedido(3, "C", "Categoría A", 1, 10m, 0)
        };
        var pedido = new Pedido(501, fecha, "Local", "Entregado", "", 30m, 0.03m,
            lineas, [], [new Pago(501, "Efectivo", 29.97m, "", "Confirmado", fecha)], "", Guid.Empty,
            DescuentoPorLineaDisponible: false);
        new BurdaBite.Datos.AlmacenDemo(archivo).Cambiar(d =>
        {
            d.Pedidos.Clear();
            d.Pedidos.Add(pedido);
            return true;
        });
        var hoy = FechaPanama.Local(fecha).Date;
        var detalle = historial.VentasConDesglose(hoy, hoy, "Producto");
        Afirmar(detalle.Estimado && !detalle.Incompleto && detalle.Serie.Sum(v => v.Bruto) == pedido.Subtotal);
        Afirmar(detalle.Serie.All(v => v.Descuento == 0));
        Afirmar(historial.VentasConDesglose(hoy, hoy, "Categoría").Serie.Sum(v => v.Bruto) == pedido.Subtotal);
        var evolucionHistorica = historial.Evolucion(hoy, hoy, "Día", 1, "");
        Afirmar(evolucionHistorica.Estimado && evolucionHistorica.Serie.Single().Bruto == 10m
            && evolucionHistorica.Serie.Single().Unidades == 1);
        Afirmar(historial.Ventas(hoy, hoy, "Fecha").Single().Neto == pedido.Total);
        Afirmar(historial.Cobros(hoy, hoy).Single().Cobrado == 29.97m);
        string csvHistorico = Path.Combine(carpeta, "historico-sin-reparto.csv");
        historial.ExportarCsv(csvHistorico, detalle.Serie, true);
        string contenidoHistorico = File.ReadAllText(csvHistorico);
        Afirmar(contenidoHistorico.Contains("Observacion") && contenidoHistorico.Contains("no distribuido"));
        new BurdaBite.Datos.AlmacenDemo(archivo).Cambiar(d =>
        {
            d.Pedidos.Add(pedido with { Id = 502, Subtotal = 50m, Lineas = [] });
            return true;
        });
        detalle = historial.VentasConDesglose(hoy, hoy, "Producto");
        Afirmar(detalle.Incompleto && detalle.Serie.Single(v => v.Grupo == "Sin desglose conciliable").Neto == 49.97m);
        return Task.CompletedTask;
    });

    await Caso("Configuración de cuenta, hash y bloqueo", () =>
    {
        const string clave = "Prueba local exclusiva 2026";
        Afirmar(admin.RequiereConfiguracion());
        Rechaza(() => admin.Inicializar("Equipo", "abcd"));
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

    await Caso("Validación de acceso y diagnóstico local", async () =>
    {
        Afirmar(Administracion.ValidarCredenciales(" ", "Prueba local exclusiva 2026", true) is not null);
        Afirmar(Administracion.ValidarCredenciales(new string('a', 101), "Prueba local exclusiva 2026", true) is not null);
        Afirmar(Administracion.ValidarCredenciales("Equipo", "corta", true) is null);
        Afirmar(Administracion.ValidarCredenciales("Equipo", "Prueba local exclusiva 2026", true) is null);
        Afirmar(Administracion.ValidarCredenciales("Equipo", "abcd", true) is not null);
        Afirmar(Administracion.ValidarCredenciales("Equipo", "corta", true, 12) is not null);
        var accesoCorto = new Tienda(Path.Combine(carpeta, "clave-corta.json")).AbrirAdministracion();
        Rechaza(() => accesoCorto.Inicializar("Equipo", "corta"), "12");
        string claveAcademica = new('7', 5);
        accesoCorto.AprovisionarDemo("Equipo", claveAcademica);
        accesoCorto.Iniciar("Equipo", claveAcademica);
        Afirmar(accesoCorto.Productos().Length > 0);
        Afirmar(Administracion.ValidarCredenciales("Equipo", " ", false) is not null);
        Afirmar((await tienda.ProbarConexion()).Contains("Demostración JSON activa"));
    });

    await Caso("Destino SQL local aislado", () =>
    {
        const string local = @"Server=(localdb)\MSSQLLocalDB;Database=BurgerBite_Demo;Integrated Security=True;";
        Afirmar(BurdaBite.Datos.AzurePedidos.EsLocal(local));
        Afirmar(!BurdaBite.Datos.AzurePedidos.EsLocal(local.Replace("BurgerBite_Demo", "BurgerBite_Dev")));
        Afirmar(!BurdaBite.Datos.AzurePedidos.EsLocal(local.Replace("Integrated Security=True", "User ID=demo;Password=example")));
        Afirmar(new Tienda(Path.Combine(carpeta, "sql-local.json"), local, local).SqlLocal);
        return Task.CompletedTask;
    });

    await Caso("Aprovisionamiento académico aislado y hash con sal", () =>
    {
        const string usuario = "Cuenta ficticia";
        const string conexion = "Server=tcp:sql-hpa3-grupo1.database.windows.net,1433;Database=BurgerBite_Dev";
        string clave = new('0', 5);
        string primeraRuta = Path.Combine(carpeta, "academica-a.json");
        string segundaRuta = Path.Combine(carpeta, "academica-b.json");
        var local = new Tienda(primeraRuta).AbrirAdministracion();
        Rechaza(() => local.Inicializar(usuario, clave), "12");
        Rechaza(() => Administracion.AprovisionarAzure(conexion, usuario, clave), "12");
        var conectado = new Tienda(primeraRuta, conexion, conexion).AbrirAdministracion();
        Rechaza(() => conectado.AprovisionarDemo(usuario, clave), "Azure");
        Rechaza(() => local.AprovisionarDemo(usuario, "0000"), "cinco");
        Rechaza(() => local.AprovisionarDemo(usuario, "0000A"), "cinco");
        local.AprovisionarDemo(usuario, clave);
        Rechaza(() => local.AprovisionarDemo(usuario, clave), "ya existe");
        var segundo = new Tienda(segundaRuta).AbrirAdministracion();
        segundo.AprovisionarDemo(usuario, clave);

        string primerJson = File.ReadAllText(primeraRuta);
        Afirmar(!primerJson.Contains(usuario) && !primerJson.Contains(clave));
        using var primerDocumento = JsonDocument.Parse(primerJson);
        using var segundoDocumento = JsonDocument.Parse(File.ReadAllText(segundaRuta));
        var primera = primerDocumento.RootElement.GetProperty("Credencial");
        var segunda = segundoDocumento.RootElement.GetProperty("Credencial");
        byte[] primerHash = primera.GetProperty("ContrasenaHash").GetBytesFromBase64();
        byte[] segundoHash = segunda.GetProperty("ContrasenaHash").GetBytesFromBase64();
        byte[] primeraSal = primera.GetProperty("Sal").GetBytesFromBase64();
        byte[] segundaSal = segunda.GetProperty("Sal").GetBytesFromBase64();
        Afirmar(primera.GetProperty("UsuarioHash").GetBytesFromBase64().Length == 32
            && primerHash.Length == 32 && primeraSal.Length == 32);
        Afirmar(!primeraSal.SequenceEqual(segundaSal) && !primerHash.SequenceEqual(segundoHash));

        var acceso = new Tienda(primeraRuta).AbrirAdministracion();
        acceso.Iniciar(usuario, clave);
        Afirmar(acceso.Productos().Length == 7);
        acceso.Salir();
        Rechaza(() => acceso.Productos());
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
        var promocion = admin.Promociones().Single(x => x.Nombre == "Mayor");
        Afirmar(promocion.InicioPanama == FechaPanama.Local(inicio).ToString("dd/MM/yyyy HH:mm")
            && promocion.FinPanama == FechaPanama.Local(fin).ToString("dd/MM/yyyy HH:mm"));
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

    await Caso("Escenario comercial completo, idempotente y alertas de demora", () =>
    {
        var local = tienda.AbrirAdministracion();
        local.Iniciar("equipo", "Prueba local exclusiva 2026");
        local.CargarDatosAcademicos();
        string primeraCarga = File.ReadAllText(ruta);
        local.CargarDatosAcademicos();
        Afirmar(primeraCarga == File.ReadAllText(ruta));
        var comerciales = local.Pedidos().Where(p => p.Observaciones.StartsWith("Escenario comercial BurdaBite", StringComparison.Ordinal)).ToArray();
        var fechas = comerciales.Select(p => FechaPanama.Local(p.Fecha).Date).Distinct().ToArray();
        Afirmar(comerciales.Length == 200 && fechas.Length == 90
            && (fechas.Max() - fechas.Min()).TotalDays == 89);
        Afirmar(local.Categorias().Length == 7 && local.Productos().Count(p => p.Codigo.StartsWith("DEMO-")) == 35);
        Afirmar(local.Clientes().Count(c => c.Nombre.StartsWith("Cliente ficticio ")) == 30);
        Afirmar(local.Promociones().Count(p => p.Nombre.StartsWith("Promoción comercial · ")) == 5);
        Afirmar(local.Demorados().Any(p => p.Observaciones.StartsWith("Escenario comercial BurdaBite")));
        Afirmar(local.AlertasStock().Any(p => p.Codigo == "DEMO-34" && p.Stock == 0));
        Afirmar(local.Metas().Count(m => m.Meta.Nombre.StartsWith("Meta comercial ")) == 4
            && local.Metas().Single(m => m.Meta.Nombre == "Meta comercial 90 días").Alcanzado > 0);
        Afirmar(comerciales.Count(p => p.Estado == "Cancelado" && p.Pagos.All(x => x.Estado == "Anulado")) == 10
            && comerciales.Count(p => p.Estado == "Pendiente" && p.Pagos.Length == 0) == 8);
        return Task.CompletedTask;
    });
    await Caso("Escenario comercial conserva la hora de Panamá", () =>
    {
        var acceso = tienda.AbrirAdministracion();
        acceso.Iniciar("equipo", "Prueba local exclusiva 2026");
        var cerrados = acceso.Pedidos().Where(p => p.Observaciones.StartsWith("Escenario comercial BurdaBite")
            && p.Estado != "Pendiente").ToArray();
        Afirmar(cerrados.Length == 192 && cerrados.All(p => FechaPanama.Local(p.Fecha).Hour is >= 11 and <= 20)
            && cerrados.All(p => p.Historial.All(h => h.Fecha >= p.Fecha)));
        return Task.CompletedTask;
    });

    await Caso("Escenario comercial genera referencias de pago únicas", () =>
    {
        var acceso = tienda.AbrirAdministracion();
        acceso.Iniciar("equipo", "Prueba local exclusiva 2026");
        var pagos = acceso.Pedidos().Where(p => p.Observaciones.StartsWith("Escenario comercial BurdaBite"))
            .SelectMany(p => p.Pagos).ToArray();
        Afirmar(pagos.Length == 192 && pagos.All(p => p.Referencia.StartsWith("BC-", StringComparison.Ordinal))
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
        var pedidoDemorado = acceso.Demorados().Single(p => p.Observaciones.StartsWith("Escenario comercial BurdaBite")
            && p.Observaciones.EndsWith("Cliente ficticio 20"));
        int auditoria = acceso.Auditoria().Length;
        Rechaza(() => acceso.EstadoPedido(pedidoDemorado.Id, "Pendiente", "Confirmado", new string('x', 251)));
        Afirmar(acceso.Pedidos().Single(p => p.Id == pedidoDemorado.Id).Estado == "Pendiente"
            && acceso.Auditoria().Length == auditoria);
        return Task.CompletedTask;
    });

    await Caso("Diagnóstico y separación de conexiones", async () =>
    {
        const string invalida = "destino no válido";
        Afirmar((await BurdaBite.Datos.DiagnosticoAzure.Comprobar(invalida, false)).Contains("inválida"));
        Afirmar((await BurdaBite.Datos.DiagnosticoAzure.Comprobar(null, true)).Contains("sin configurar"));
        Afirmar(Tienda.Abrir().SqlLocal && Tienda.Abrir().Destino.Contains("BurgerBite_Demo"));
        var azureInvalido = new Tienda(ruta, invalida);
        Afirmar(!azureInvalido.Demostracion && !azureInvalido.SqlLocal && !azureInvalido.Destino.Contains(invalida));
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
        acceso.Guardar(new Cliente(0, "Cliente Demostración 01", "", ""));
        acceso.CargarClientesYPedidos();
        var clientes = acceso.Clientes();
        var pedidos = acceso.Pedidos();
        Afirmar(clientes.Length == 10 && pedidos.Length == 20);
        foreach (string nombre in new[] { "Cliente Demostración 01", "Cliente Demostración 02", "Cliente Demostración 03", "Cliente Demostración 04" })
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
            var reciente = historico.Pedidos().First(p => Administracion.Activo(p) && p.Fecha >= DateTime.UtcNow.AddMinutes(-55) && p.Fecha <= DateTime.UtcNow.AddMinutes(-10));
            Afirmar(historico.Demorados().All(p => p.Id != reciente.Id));
            acceso.GuardarConfiguracion(new("Contacto ficticio de prueba", 20, 5));
            Afirmar(historico.Demorados().Any(p => p.Id == reciente.Id));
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

    await Caso("Archivado reversible conserva pedido, pagos e informes", () =>
    {
        admin.Iniciar("Equipo", "Prueba local exclusiva 2026");
        var cerrado = admin.Pedidos().First(p => p.Estado == "Entregado");
        var abierto = admin.Pedidos().First(p => Administracion.Activo(p));
        Rechaza(() => admin.Archivar(abierto.Id, true));
        admin.Archivar(cerrado.Id, true);
        var archivado = admin.Pedidos().Single(p => p.Id == cerrado.Id);
        Afirmar(archivado.Archivado && archivado.Total == cerrado.Total && archivado.Cobrado == cerrado.Cobrado);
        admin.Archivar(cerrado.Id, false);
        Afirmar(!admin.Pedidos().Single(p => p.Id == cerrado.Id).Archivado);
        return Task.CompletedTask;
    });
    if (Environment.GetEnvironmentVariable("BURDABITE_QA_LOCAL") == "1")
    {
        await Caso("LocalDB: acceso, CRUD, siete herramientas, pedido y archivado", async () =>
        {
            string cadena = Environment.GetEnvironmentVariable("BURDABITE_QA_CONEXION")
                ?? @"Server=(localdb)\BurdaBiteQA1207;Database=BurgerBite_Demo;Integrated Security=True;Encrypt=False;";
            string usuario = Environment.GetEnvironmentVariable("BURDABITE_QA_USUARIO")
                ?? throw new InvalidOperationException("Define BURDABITE_QA_USUARIO para la prueba LocalDB.");
            string clave = Environment.GetEnvironmentVariable("BURDABITE_QA_CLAVE")
                ?? throw new InvalidOperationException("Define BURDABITE_QA_CLAVE para la prueba LocalDB.");
            if (Environment.GetEnvironmentVariable("BURDABITE_QA_PROVISIONAR") == "1")
                Administracion.AprovisionarAzure(cadena, usuario, clave);
            var sql = new Tienda(ruta, cadena, cadena);
            var fallido = sql.AbrirAdministracion();
            for (int i = 0; i < 3; i++) Rechaza(() => fallido.Iniciar(usuario, "Clave incorrecta"));
            Rechaza(() => fallido.Iniciar(usuario, clave), "Espera");
            var interno = sql.AbrirAdministracion();
            interno.Iniciar(usuario, clave);

            string sufijo = Guid.NewGuid().ToString("N")[..8];
            interno.Guardar(new Categoria(0, "QA " + sufijo, "Categoría temporal de integración"));
            var categoria = interno.Categorias().Single(c => c.Nombre == "QA " + sufijo);
            interno.Guardar(categoria with { Descripcion = "Actualizada y desactivada", Activo = false });
            Afirmar(!interno.Categorias().Single(c => c.Id == categoria.Id).Activo);
            interno.Guardar(categoria with { Descripcion = "Actualizada y reactivada", Activo = true });
            interno.Guardar(new Cliente(0, "Cliente QA " + sufijo, "60000000", $"qa-{sufijo}@example.com"));
            var cliente = interno.Clientes().Single(c => c.Nombre == "Cliente QA " + sufijo);
            interno.Guardar(cliente with { Telefono = "61111111", Activo = false });
            Afirmar(!interno.Clientes().Single(c => c.Id == cliente.Id).Activo);
            interno.Guardar(cliente with { Telefono = "61111111", Activo = true });
            interno.Guardar(new Producto(0, categoria.Id, "QA-" + sufijo, "Producto QA", "Alta SQL de integración", 3.50m, 0, 2));
            var importado = interno.Productos().Single(p => p.Codigo == "QA-" + sufijo);
            Rechaza(() => interno.Guardar(importado with { Precio = -1 }));
            interno.Guardar(importado with { Precio = 4.25m });
            interno.Inventario(importado.Id, "Entrada", 5, "Existencias QA");
            Afirmar(interno.Productos().Single(p => p.Id == importado.Id).Stock == 5);
            interno.Guardar(new Insumo(0, "Insumo QA " + sufijo, "kg", 0, 2, true));
            var insumo = interno.Insumos().Insumos.Single(i => i.Nombre == "Insumo QA " + sufijo);
            interno.MoverInsumo(insumo.Id, "Entrada", 3.125m, "Entrada QA");
            interno.MoverInsumo(insumo.Id, "Ajuste", 1.250m, "Ajuste QA");
            Rechaza(() => interno.MoverInsumo(insumo.Id, "Ajuste", -1, "Ajuste inválido"));
            interno.GuardarReceta(importado.Id, insumo.Id, 0.125m);
            var inventario = interno.Insumos();
            Afirmar(inventario.Insumos.Single(i => i.Id == insumo.Id).Estado == "Stock bajo");
            Afirmar(inventario.Recetas.Any(r => r.IdInsumo == insumo.Id && r.Cantidad == 0.125m && r.Estimacion));
            Afirmar(inventario.Movimientos.Count(m => m.Insumo == insumo.Nombre) == 2);
            interno.GuardarReceta(importado.Id, insumo.Id, 0);
            interno.Guardar(insumo with { Activo = false });
            Afirmar(interno.Insumos().Insumos.Single(i => i.Id == insumo.Id).Estado == "Inactivo");
            interno.Guardar(insumo);
            interno.Guardar(new Promocion(0, importado.Id, "Promoción QA", 10,
                DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(1)));

            string csv = Path.Combine(carpeta, "integracion.csv");
            string encabezado = "Codigo,Nombre,Categoria,Precio,Descripcion,StockMinimo\n";
            string fila = $"CSV-{sufijo},\"Producto, CSV\",{categoria.Nombre},2.50,Importación SQL,1\n";
            File.WriteAllText(csv, encabezado + fila + fila);
            Rechaza(() => interno.VistaPreviaCsv(csv));
            File.WriteAllText(csv, encabezado + fila);
            var vista = interno.VistaPreviaCsv(csv);
            interno.Importar(vista);
            Afirmar(interno.Productos().Any(p => p.Codigo == "CSV-" + sufijo && p.Stock == 0));
            Rechaza(() => interno.VistaPreviaCsv(csv));

            var hoy = FechaPanama.Hoy;
            var totales = interno.Ventas(hoy.AddDays(-110), hoy, "Fecha");
            Afirmar(interno.Ventas(hoy.AddDays(-110), hoy, "Producto").Sum(v => v.Unidades) == totales.Sum(v => v.Unidades)
                && interno.Ventas(hoy.AddDays(-110), hoy, "Categoría").Sum(v => v.Neto) == totales.Sum(v => v.Neto)
                && interno.Ventas(hoy.AddDays(-110), hoy, "Modalidad").Sum(v => v.Pedidos) == totales.Sum(v => v.Pedidos));
            Rechaza(() => interno.Ventas(hoy.AddDays(1), hoy, "Fecha"));
            interno.ExportarCsv(Path.Combine(carpeta, "informe-sql.csv"), totales);
            Afirmar(File.ReadAllText(Path.Combine(carpeta, "informe-sql.csv")).Contains("Grupo,Pedidos,Unidades"));
            interno.Guardar(new Meta(0, "Meta QA " + sufijo, "Personalizada", 1m, hoy.AddDays(-110), hoy));
            Afirmar(interno.Metas().Single(m => m.Meta.Nombre == "Meta QA " + sufijo).Alcanzado > 0);
            Afirmar(interno.AlertasStock().Any(p => p.Id == importado.Id || p.Stock <= p.StockMinimo));
            Afirmar(interno.Demorados().Length > 0);
            foreach (var agrupacion in new[] { "Día", "Semana", "Mes" })
            {
                var ventas = interno.Evolucion(hoy.AddDays(-110), hoy, agrupacion, 0, "");
                Afirmar(ventas.Serie.Sum(v => v.Neto) == totales.Sum(v => v.Neto));
                Afirmar(ventas.Serie.Sum(v => v.Unidades) == totales.Sum(v => v.Unidades));
            }
            var articulo = (await sql.Catalogo()).First(x => x.Producto.Stock > 2);
            var porProducto = interno.Evolucion(hoy.AddDays(-110), hoy, "Día", articulo.Producto.Id, "");
            var porCategoria = interno.Evolucion(hoy.AddDays(-110), hoy, "Día", 0, articulo.Categoria);
            Afirmar(porProducto.Serie.Sum(v => v.Unidades) > 0 && porCategoria.Serie.Sum(v => v.Unidades) >= porProducto.Serie.Sum(v => v.Unidades));
            await RechazaAsync(() => sql.Pedir(Guid.NewGuid(), "Local", "", [new(articulo.Producto.Id, 100_000)]));
            Guid solicitud = Guid.NewGuid();
            var orden = await sql.Pedir(solicitud, "Para llevar", "Prueba integral local", [new(articulo.Producto.Id, 1)], metodoPago: "Yappy");
            var reintento = await sql.Pedir(solicitud, "Para llevar", "", [new(articulo.Producto.Id, 1)], metodoPago: "Tarjeta");
            Afirmar(reintento.Id == orden.Id && reintento.MetodoPagoElegido == "Yappy");
            Afirmar((await sql.Seguir(orden.Token))?.Id == orden.Id);
            var doc = await new Tienda(ruta, cadena, cadena).Comprobante(orden.Token);
            Afirmar(doc.Lineas.Length == 1 && doc.Total == orden.Total && doc.MetodoPagoElegido == "Yappy" && doc.Cobrado == 0);
            Afirmar(interno.Pedidos().Single(x => x.Id == doc.Id).MetodoPagoElegido == "Yappy");
            await RechazaAsync(() => sql.Comprobante(new string('0', 64)));
            Rechaza(() => interno.RegistrarPago(doc.Id, "Efectivo", doc.Total + 0.01m, ""));
            Rechaza(() => interno.RegistrarPago(doc.Id, "Efectivo", -1m, ""));
            interno.RegistrarPago(doc.Id, "Efectivo", doc.Total, "");
            interno.EstadoPedido(doc.Id, "Pendiente", "Cancelado", "Fin de prueba local");
            interno.Archivar(doc.Id, true);
            Afirmar(interno.Pedidos().Single(x => x.Id == doc.Id).Archivado);
            interno.Archivar(doc.Id, false);
            Afirmar((await sql.Comprobante(orden.Token)).Pagos.Single().Estado == "Anulado");
            foreach (var (modo, metodo) in new[] { ("Local", "Efectivo"), ("Para llevar", "Yappy"),
                ("Delivery", "Tarjeta"), ("Delivery", "Transferencia") })
            {
                var datos = new DatosClientePedido("Cliente QA", "60000000", "Dirección académica ficticia");
                var compra = await sql.Pedir(Guid.NewGuid(), modo, "Prueba integral local",
                    [new(importado.Id, 1)], datos, metodo);
                Afirmar(compra.Descuento == 0.43m && compra.MetodoPagoElegido == metodo && compra.Modalidad == modo);
                Afirmar((await sql.Seguir(compra.Token))?.Estado == "Pendiente");
                var estados = Tienda.Estados;
                for (int i = 1; i < estados.Count - 1; i++)
                    interno.EstadoPedido(compra.Id, estados[i - 1], estados[i]);
                interno.RegistrarPago(compra.Id, metodo, compra.Total, $"QA-{sufijo}-{metodo}");
                var pago = (await sql.Comprobante(compra.Token)).Pagos.Single();
                interno.EstadoPago(compra.Id, pago.Id, "Confirmado");
                interno.EstadoPedido(compra.Id, "Listo", "Entregado");
                var recibo = await sql.Comprobante(compra.Token);
                Afirmar(recibo.Estado == "Entregado" && recibo.Cobrado == recibo.Total &&
                    recibo.Direccion == (modo == "Delivery" ? datos.Direccion : ""));
            }
            Afirmar(interno.Productos().Single(p => p.Id == importado.Id).Stock == 1);
        });
    }
    Console.WriteLine($"{aprobadas} pruebas aprobadas.");
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    Environment.ExitCode = 1;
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
