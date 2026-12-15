using BurdaBite.Controles;
using BurdaBite.Formularios.Reportes;
using BurdaBite.Entidades;
using BurdaBite.Negocio;

namespace BurdaBite.Formularios.Administracion;

public sealed partial class FormularioAdministracion
{
    private async void Dashboard()
    {
        Encabezado("Inicio");
        var vista = new VistaDashboard();
        vista.Pedidos += (_, _) => Seguro(Pedidos);
        vista.Cocina += (_, _) => Seguro(Cocina);
        vista.Inventario += (_, _) => Seguro(Inventario);
        Mostrar(vista);
        vista.mejoresProductos.Text = "Cargando indicadores…";
        vista.resumenOperativo.Text = "Resumen operativo del día y accesos para continuar el trabajo.";
        var hoy = FechaPanama.Hoy;
        try
        {
            var (pedidos, ventas, mejor, stock, metas, estimado, incompleto) = await Task.Run(() => admin.Resumen(hoy));
            if (vista.IsDisposed) return;
            Insumo[]? insumos = [];
            if (!admin.Demostracion)
            {
                try { insumos = (await Task.Run(admin.Insumos)).Insumos; }
                catch (Exception error)
                {
                    Diagnostico.RegistrarError("Dashboard.Insumos", error);
                    insumos = null;
                }
            }
            if (vista.IsDisposed) return;
            int bajos = stock.Count(p => p.Stock > 0);
            int agotados = stock.Count(p => p.Stock == 0);
            int metasVigentes = metas.Count(m => m.Meta.Activo && hoy >= m.Meta.Inicio.Date && hoy <= m.Meta.Fin.Date);
            var ventaHoy = ventas.FirstOrDefault(v => v.Grupo == hoy.ToString("yyyy-MM-dd"));
            (string Etiqueta, string Valor)[] datos =
            [
                ("Ventas netas del día", $"${ventaHoy?.Neto ?? 0:F2}"),
                ("Entregados hoy", pedidos.Count(p => p.Estado == "Entregado" && p.Historial.Any(h =>
                    h.Estado == "Entregado" && FechaPanama.Local(h.Fecha).Date == hoy)).ToString()),
                ("Pedidos activos", pedidos.Count(Negocio.Administracion.Activo).ToString()),
                ("Stock bajo", (bajos + (insumos?.Count(i => i.Estado == "Stock bajo") ?? 0)).ToString()),
                ("Agotados", (agotados + (insumos?.Count(i => i.Estado == "Agotado") ?? 0)).ToString()),
                ("Metas vigentes", metasVigentes.ToString())
            ];
            Tema.Vaciar(vista.indicadores);
            foreach (var (etiqueta, valor) in datos)
            {
                var tarjeta = Tema.Fila(true);
                tarjeta.AutoSize = false;
                tarjeta.Size = new Size(168, 84);
                bool principal = etiqueta == "Ventas netas del día";
                tarjeta.BackColor = principal ? Tema.Carbon : Color.White;
                tarjeta.Margin = new Padding(4);
                tarjeta.Padding = new Padding(8, 4, 0, 0);
                var titulo = Tema.Texto(etiqueta);
                if (principal) titulo.ForeColor = Color.White;
                tarjeta.Controls.AddRange([titulo, new Label { Text = valor, Font = Tema.Precio, AutoSize = true,
                    ForeColor = principal ? Tema.Amarillo : Tema.Carbon }]);
                vista.indicadores.Controls.Add(tarjeta);
            }
            vista.AjustarVentas();
            Tema.Vaciar(vista.ventas);
            vista.ventas.Controls.Add(new GraficaLineal(hoy.AddDays(-6), hoy, ventas) { Dock = DockStyle.Fill });
            vista.mejoresProductos.Text = mejor.Length == 0 ? "No hay ventas con detalle en el período." :
                string.Join("\n", mejor.Select(x => $"{x.Grupo} · {x.Unidades} unidades · ${x.Neto:F2}"));
            if (estimado) vista.mejoresProductos.Text += "\nAlgunos importes por producto son brutos: el descuento histórico no se distribuyó.";
            if (incompleto) vista.mejoresProductos.Text += "\nAlgunos pedidos carecen de detalle conciliable.";
            vista.resumenOperativo.Text = ventas.Length == 0 ? "No hay ventas registradas en los últimos siete días."
                : "Ventas de los últimos siete días y accesos de administración.";
            var demorados = pedidos.Count(p => Negocio.Administracion.Activo(p) && DateTime.UtcNow - p.Fecha >= TimeSpan.FromMinutes(demoraMinutos));
            vista.alertasRecientes.Text = $"Alertas  ·  {demorados} pedidos demorados  ·  {stock.Length} productos por revisar"
                + (insumos is null ? "  ·  No se pudo consultar insumos" : $"  ·  {insumos.Count(i => i.Estado is "Stock bajo" or "Agotado")} insumos por revisar");
        }
        catch (Exception error)
        {
            if (!vista.IsDisposed)
            {
                vista.resumenOperativo.Text = "No se pudo actualizar el resumen. Vuelve a abrir Inicio para reintentar.";
                vista.mejoresProductos.Text = error is ReglaException ? error.Message : "No se pudieron cargar los indicadores.";
            }
        }
    }

    private void Informes(bool estadisticas)
    {
        Encabezado(estadisticas ? "Estadísticas" : "Informes y evolución");
        var vista = new VistaInformes();
        var hoy = FechaPanama.Hoy;
        vista.inicio.Value = hoy.AddDays(-30);
        vista.fin.Value = hoy;
        vista.producto.Visible = vista.categoria.Visible = !estadisticas;
        if (!estadisticas)
        {
            vista.producto.DisplayMember = "Nombre";
            vista.producto.ValueMember = "Id";
            vista.producto.DataSource = new[] { new { Id = 0, Nombre = "Todos los productos" } }
                .Concat(admin.Productos().Select(p => new { p.Id, p.Nombre })).ToArray();
            CargarOpciones(vista.categoria, ["Todas las categorías", .. admin.Categorias().Select(c => c.Nombre)]);
            vista.cobros.Text = "Cobros del período (todos los productos)";
            vista.grafico.Text = "Evolución por producto";
            vista.volumen.Text = "Unidades vendidas";
        }
        vista.etiquetaGrupo.Visible = true;
        vista.agrupacion.Visible = true;
        vista.agrupacion.Items.AddRange(estadisticas ? ["Producto", "Categoría", "Modalidad"] : ["Día", "Semana", "Mes"]);
        vista.agrupacion.SelectedIndex = 0;
        if (estadisticas)
        {
            vista.grafico.Text = "Ventas netas";
            vista.volumen.Text = "Unidades vendidas";
            vista.tabs.SelectedTab = vista.volumen;
            vista.tabs.TabPages.Remove(vista.cobros);
            vista.cobros.Dispose();
        }
        Venta[] datos = [];
        bool descuentosNoDistribuibles = false;
        vista.Consultar += async (_, _) => await Cargar();
        vista.Exportar += (_, _) => Seguro(() =>
        {
            using var archivo = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "burdabite-ventas.csv" };
            if (archivo.ShowDialog(this) != DialogResult.OK) return;
            admin.ExportarCsv(archivo.FileName, datos, descuentosNoDistribuibles);
            MessageBox.Show(this, $"Informe exportado correctamente en:\n{archivo.FileName}", Text);
        });
        Mostrar(vista);
        _ = Cargar();

        async Task Cargar()
        {
            void EnInterfaz(Action accion)
            {
                if (vista.IsDisposed) return;
                if (vista.InvokeRequired) vista.Invoke(accion);
                else accion();
            }
            if (!vista.consultar.Enabled) return;
            string grupo = Valor(vista.agrupacion);
            DateTime desde = vista.inicio.Value.Date, hasta = vista.fin.Value.Date;
            vista.consultar.Enabled = vista.exportar.Enabled = false;
            datos = [];
            descuentosNoDistribuibles = false;
            bool consultaExitosa = false;
            vista.totales.Text = "Consultando el período…";
            Tema.Vaciar(vista.resumen);
            Tema.Vaciar(vista.grafico);
            Tema.Vaciar(vista.volumen);

            try
            {
                int producto = vista.producto.SelectedValue is int id ? id : 0;
                string categoria = vista.categoria.SelectedIndex > 0 ? Valor(vista.categoria) : "";
                var resultado = await Task.Run(() =>
                {
                    if (!estadisticas) return admin.Evolucion(desde, hasta, grupo, producto, categoria);
                    var ventas = admin.VentasConDesglose(desde, hasta, grupo);
                    return (ventas.Serie, NetoAnterior: 0m, ventas.Estimado, ventas.Incompleto);
                });
                Venta[] cobros = estadisticas ? [] : await Task.Run(() => admin.Cobros(desde, hasta));
                EnInterfaz(() =>
                {
                    datos = resultado.Item1;
                    descuentosNoDistribuibles = resultado.Estimado;
                    vista.totales.Text = $"{desde:dd/MM/yyyy} — {hasta:dd/MM/yyyy}   |   Unidades: {datos.Sum(v => v.Unidades):N0}   |   " +
                        $"Bruto: ${datos.Sum(v => v.Bruto):N2}";
                    if (!resultado.Estimado)
                        vista.totales.Text += $"   |   Descuentos: ${datos.Sum(v => v.Descuento):N2}   |   Neto: ${datos.Sum(v => v.Neto):N2}";
                    if (!estadisticas && !resultado.Estimado) vista.totales.Text += $"   |   Neto del período anterior: ${resultado.Item2:N2}";
                    if (resultado.Estimado) vista.totales.Text += "\nDescuento histórico sin detalle: se muestran ventas brutas y unidades; no se distribuye ni se presenta un neto por producto.";
                    if (resultado.Incompleto) vista.totales.Text += "\nHay pedidos sin detalle conciliable. Los totales completos están por fecha o modalidad.";
                    if (datos.Length == 0) vista.resumen.Controls.Add(Tema.Texto("No hay ventas en el periodo."));
                    else if (resultado.Estimado)
                        vista.resumen.Controls.Add(Tema.Tabla(datos.Select(v => new { v.Grupo, v.Pedidos, v.Unidades, v.Bruto }).ToArray()));
                    else if (grupo is "Producto" or "Categoría")
                        vista.resumen.Controls.Add(Tema.Tabla(datos.Select(v => new { v.Grupo, v.Pedidos, v.Unidades, v.Bruto, v.Descuento, v.Neto }).ToArray()));
                    else vista.resumen.Controls.Add(Tema.Tabla(datos));
                    vista.grafico.Text = resultado.Estimado ? "Ventas brutas por producto" : estadisticas ? "Ventas netas" : "Evolución por producto";
                    vista.grafico.Controls.Add(estadisticas
                        ? Grafico(datos, v => resultado.Estimado ? v.Bruto : v.Neto, resultado.Estimado ? "USD bruto" : "USD")
                        : new GraficaLineal(datos, resultado.Estimado) { Dock = DockStyle.Fill });
                    vista.volumen.Controls.Add(estadisticas
                        ? Grafico(datos.OrderByDescending(v => v.Unidades).ToArray(), v => v.Unidades, "unidades")
                        : Grafico(datos, v => v.Unidades, "unidades"));
                    if (!estadisticas)
                    {
                        Tema.Vaciar(vista.cobros);
                        vista.cobros.Controls.Add(Grafico(cobros, v => v.Cobrado, "USD"));
                    }
                    consultaExitosa = true;
                    vista.exportar.Enabled = datos.Length > 0;
                });
            }
            catch (Exception error)
            {
                if (error is not ReglaException)
                    BurdaBite.Negocio.Diagnostico.RegistrarError("Administracion.Informes", error);
                EnInterfaz(() =>
                    vista.totales.Text = error is ReglaException ? error.Message : "No se pudo consultar el período.");
            }
            finally
            {
                EnInterfaz(() =>
                {
                    vista.consultar.Enabled = true;
                    vista.exportar.Enabled = consultaExitosa && datos.Length > 0;
                });
            }
        }
    }

    private static Panel Grafico(Venta[] datos, Func<Venta, decimal> valor, string unidad)
    {
        var panel = new Panel { AutoScroll = true, Dock = DockStyle.Fill, BackColor = Color.White };
        if (datos.Length == 0)
        {
            panel.Controls.Add(Tema.Texto("No hay ventas en el período seleccionado."));
            return panel;
        }
        var barras = new Barras(datos, valor, unidad) { Dock = DockStyle.Top };
        barras.Height = barras.AlturaSugerida;
        panel.Controls.Add(barras);
        return panel;
    }

    private void Metas()
    {
        Encabezado("Metas comerciales");
        var vista = new VistaMetas();
        vista.Nueva += (_, _) => Seguro(() => Editar(null));
        var metas = admin.Metas();
        var lista = vista.lista;
        foreach (var dato in metas)
        {
            var fila = Tema.Fila(true);
            fila.BackColor = Color.White;
            fila.Padding = new Padding(12);
            fila.Margin = new Padding(4, 4, 4, 12);
            fila.Controls.Add(new Label { Text = $"{dato.Meta.Nombre} · {dato.Estado}", Font = Tema.Subtitulo, AutoSize = true });
            fila.Controls.Add(Tema.Texto($"{dato.Meta.Inicio:dd/MM/yyyy} – {dato.Meta.Fin:dd/MM/yyyy}"));
            fila.Controls.Add(Tema.Texto($"Objetivo ${dato.Meta.Objetivo:F2} · Alcanzado ${dato.Alcanzado:F2} · Pendiente ${dato.Pendiente:F2} · {dato.Porcentaje:F1}%"));
            fila.Controls.Add(new ProgressBar { Width = 365, Value = (int)Math.Clamp(dato.Porcentaje, 0, 100) });
            Accion(fila, "Editar", () => Editar(dato.Meta));
            lista.Controls.Add(fila);
        }
        if (metas.Length == 0) lista.Controls.Add(Tema.Texto("Aún no se han registrado metas."));
        Mostrar(vista);
        vista.Ajustar();

        void Editar(Meta? actual)
        {
            var campos = new CamposMeta();
            using var e = new FormularioEditor("Meta comercial", campos);
            var nombre = campos.nombre;
            nombre.Text = actual?.Nombre ?? "";
            var tipo = campos.tipo;
            CargarOpciones(tipo, ["Diaria", "Semanal", "Mensual", "Personalizada"], actual?.Tipo);
            var objetivo = campos.objetivo;
            objetivo.Value = actual?.Objetivo ?? 100;
            var inicio = campos.inicio;
            inicio.Value = actual?.Inicio ?? FechaPanama.Hoy;
            var fin = campos.fin;
            fin.Value = actual?.Fin ?? FechaPanama.Hoy;
            var activo = campos.activo;
            activo.Checked = actual?.Activo ?? true;
            fin.Enabled = Valor(tipo) == "Personalizada";
            tipo.SelectedIndexChanged += (_, _) => fin.Enabled = Valor(tipo) == "Personalizada";
            if (e.Abrir(this, () => admin.Guardar(new Meta(actual?.Id ?? 0, nombre.Text.Trim(), Valor(tipo), objetivo.Value,
                inicio.Value, fin.Value, activo.Checked)))) Metas();
        }
    }

    private void Alertas()
    {
        Encabezado("Alertas");
        var vista = new VistaAlertas();
        vista.Actualizar += (_, _) => Seguro(Alertas);
        var productos = admin.AlertasStock().Select(p => new { Tipo = "Producto", p.Nombre, Stock = (decimal)p.Stock,
            Minimo = (decimal)p.StockMinimo, Unidad = "unidad", Estado = p.Stock == 0 ? "Agotado" : "Stock bajo" });
        var insumos = admin.Demostracion ? [] : admin.Insumos().Insumos.Where(i => i.Activo && i.Existencia <= i.Minimo);
        var alertas = productos.Concat(insumos.Select(i => new { Tipo = "Insumo", i.Nombre, Stock = i.Existencia,
            i.Minimo, i.Unidad, i.Estado })).ToArray();
        var demora = admin.Demorados().Select(p => new
        {
            Numero = p.Id, p.Estado, p.Modalidad, Minutos = (int)(DateTime.UtcNow - p.Fecha).TotalMinutes
        }).ToArray();
        CargarOpciones(vista.filtro, ["Todo el stock", "Agotado", "Stock bajo"]);
        vista.inventario.Click += (_, _) => Seguro(Inventario);
        vista.gestionar.Click += (_, _) => Seguro(Pedidos);
        void FiltrarStock()
        {
            var filas = alertas.Where(p => vista.filtro.SelectedIndex == 0 || p.Estado == Valor(vista.filtro)).ToArray();
            Tema.Vaciar(vista.stock);
            vista.stock.Controls.Add(filas.Length == 0 ? Tema.Texto("Sin alertas de stock.") : Tema.Tabla(filas));
        }
        vista.filtro.SelectedIndexChanged += (_, _) => FiltrarStock();
        FiltrarStock();
        vista.pedidos.Controls.Add(demora.Length == 0 ? Tema.Texto("Sin pedidos demorados.") : Tema.Tabla(demora));
        Mostrar(vista);
    }

    private void ImportarCsv()
    {
        using var archivo = new OpenFileDialog { Filter = "CSV (*.csv)|*.csv" };
        if (archivo.ShowDialog(this) != DialogResult.OK) return;
        var productos = admin.VistaPreviaCsv(archivo.FileName);
        var categorias = admin.Categorias().ToDictionary(c => c.Id, c => c.Nombre);
        using var vista = new FormularioImportacion();
        vista.Text = "Importar productos";
        vista.descripcion.Text = $"{productos.Length:N0} productos válidos · Revisa la vista previa y confirma la importación.";
        vista.resultados.Controls.Add(Tema.Tabla(productos.Select(p => new
        {
            p.Codigo,
            p.Nombre,
            Categoria = categorias.GetValueOrDefault(p.IdCategoria, "Sin categoría"),
            p.Precio,
            p.Descripcion,
            p.StockMinimo
        }).ToArray()));
        vista.Importar += (_, _) => Seguro(() =>
        {
            admin.Importar(productos);
            vista.DialogResult = DialogResult.OK;
        });
        if (vista.ShowDialog(this) == DialogResult.OK)
        {
            Productos();
            MessageBox.Show(this, $"Importación completada. Se agregaron {productos.Length:N0} productos.", Text);
        }
    }
}

