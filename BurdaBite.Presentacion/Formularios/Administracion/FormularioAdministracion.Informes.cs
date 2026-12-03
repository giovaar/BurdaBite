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
        var hoy = FechaPanama.Hoy;
        try
        {
            var (pedidos, ventas, mejor, stock, metas, desglose) = await Task.Run(() => admin.Resumen(hoy));
            if (vista.IsDisposed) return;
            var ventaHoy = ventas.FirstOrDefault(v => v.Grupo == hoy.ToString("yyyy-MM-dd"));
            (string Etiqueta, string Valor)[] datos =
            [
                ("Ventas netas del día", $"${ventaHoy?.Neto ?? 0:F2}"),
                ("Entregados hoy", pedidos.Count(p => p.Estado == "Entregado" && p.Historial.Any(h =>
                    h.Estado == "Entregado" && FechaPanama.Local(h.Fecha).Date == hoy)).ToString()),
                ("Pedidos activos", pedidos.Count(Negocio.Administracion.Activo).ToString()),
                ("Stock bajo", stock.Count(p => p.Stock > 0).ToString()),
                ("Agotados", stock.Count(p => p.Stock == 0).ToString()),
                ("Metas vigentes", metas.Any(m => m.Meta.Activo && hoy >= m.Meta.Inicio && hoy <= m.Meta.Fin)
                    ? $"{metas.Count(m => m.Estado == "Cumplida" && hoy >= m.Meta.Inicio && hoy <= m.Meta.Fin)} cumplidas"
                    : "Sin metas")
            ];
            Tema.Vaciar(vista.indicadores);
            foreach (var (etiqueta, valor) in datos)
            {
                var tarjeta = Tema.Fila(true);
                tarjeta.AutoSize = false;
                tarjeta.Size = new Size(168, 84);
                tarjeta.BackColor = Color.White;
                tarjeta.Margin = new Padding(4);
                tarjeta.Padding = new Padding(8, 4, 0, 0);
                tarjeta.Controls.AddRange([Tema.Texto(etiqueta), new Label { Text = valor, Font = Tema.Precio, AutoSize = true }]);
                vista.indicadores.Controls.Add(tarjeta);
            }
            vista.ventas.Controls.Add(new Barras(ventas, v => v.Neto, "USD") { Dock = DockStyle.Fill });
            vista.mejoresProductos.Text = !desglose ? "Hay descuentos históricos sin desglose por producto." :
                mejor.Length == 0 ? "No hay ventas en el periodo." :
                string.Join("\n", mejor.Select(x => $"{x.Grupo} · {x.Unidades} unidades · ${x.Neto:F2}"));
            var demorados = pedidos.Count(p => Negocio.Administracion.Activo(p) && DateTime.UtcNow - p.Fecha >= TimeSpan.FromMinutes(demoraMinutos));
            vista.alertasRecientes.Text = $"Alertas  ·  {demorados} pedidos demorados  ·  {stock.Length} productos por revisar";
        }
        catch (Exception error)
        {
            if (!vista.IsDisposed)
                vista.mejoresProductos.Text = error is ReglaException ? error.Message : "No se pudieron cargar los indicadores.";
        }
    }

    private void Informes(bool estadisticas)
    {
        Encabezado(estadisticas ? "Estadísticas" : "Informes y evolución");
        var vista = new VistaInformes();
        var hoy = FechaPanama.Hoy;
        vista.inicio.Value = hoy.AddDays(-30);
        vista.fin.Value = hoy;
        vista.etiquetaGrupo.Visible = estadisticas;
        vista.agrupacion.Visible = estadisticas;
        vista.agrupacion.Items.AddRange(estadisticas ? ["Producto", "Categoría", "Modalidad"] : ["Fecha"]);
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
        vista.Consultar += async (_, _) => await Cargar();
        vista.Exportar += (_, _) => Seguro(() =>
        {
            using var archivo = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "burger-bite-ventas.csv" };
            if (archivo.ShowDialog(this) == DialogResult.OK) admin.ExportarCsv(archivo.FileName, datos);
        });
        Mostrar(vista);
        _ = Cargar();

        async Task Cargar()
        {
            if (!vista.consultar.Enabled) return;
            string grupo = Valor(vista.agrupacion);
            DateTime desde = vista.inicio.Value.Date, hasta = vista.fin.Value.Date;
            vista.consultar.Enabled = vista.exportar.Enabled = false;
            vista.totales.Text = "Consultando el período…";
            Tema.Vaciar(vista.resumen);
            Tema.Vaciar(vista.grafico);
            Tema.Vaciar(vista.volumen);
            if (!estadisticas) Tema.Vaciar(vista.cobros);
            try
            {
                var resultado = await Task.Run(() => (Ventas: admin.Ventas(desde, hasta, grupo),
                    Cobros: estadisticas ? Array.Empty<Venta>() : admin.Cobros(desde, hasta)));
                if (vista.IsDisposed) return;
                datos = resultado.Ventas;
                vista.totales.Text = $"{desde:dd/MM/yyyy} — {hasta:dd/MM/yyyy}   |   Unidades: {datos.Sum(v => v.Unidades):N0}   |   Neto: ${datos.Sum(v => v.Neto):N2}";
                if (datos.Length == 0) vista.resumen.Controls.Add(Tema.Texto("No hay ventas en el periodo."));
                else if (grupo is "Producto" or "Categoría")
                    vista.resumen.Controls.Add(Tema.Tabla(datos.Select(v => new { v.Grupo, v.Pedidos, v.Unidades, v.Bruto, v.Descuento, v.Neto }).ToArray()));
                else vista.resumen.Controls.Add(Tema.Tabla(datos));
                vista.grafico.Controls.Add(Grafico(datos, v => v.Neto, "USD"));
                vista.volumen.Controls.Add(estadisticas
                    ? Grafico(datos.OrderByDescending(v => v.Unidades).ToArray(), v => v.Unidades, "unidades")
                    : Grafico(datos, v => v.Pedidos, "pedidos"));
                if (!estadisticas)
                    vista.cobros.Controls.Add(Grafico(resultado.Cobros, v => v.Cobrado, "USD"));
                vista.exportar.Enabled = datos.Length > 0;
            }
            catch (Exception error)
            {
                if (!vista.IsDisposed)
                    vista.totales.Text = error is ReglaException ? error.Message : "No se pudo consultar el período.";
            }
            finally
            {
                if (!vista.IsDisposed)
                {
                    vista.consultar.Enabled = true;
                    vista.exportar.Enabled = datos.Length > 0;
                }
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
        var barras = new Barras(datos, valor, unidad) { Height = Math.Max(60, datos.Length * 24 + 28), Dock = DockStyle.Top };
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
        var productos = admin.AlertasStock().Select(p => new { p.Codigo, p.Nombre, p.Stock, p.StockMinimo,
            Estado = p.Stock == 0 ? "Agotado" : "Stock bajo" }).ToArray();
        var demora = admin.Demorados().Select(p => new
        {
            Numero = p.Id, p.Estado, p.Modalidad, Minutos = (int)(DateTime.UtcNow - p.Fecha).TotalMinutes
        }).ToArray();
        vista.stock.Controls.Add(productos.Length == 0 ? Tema.Texto("Sin alertas de stock.") : Tema.Tabla(productos));
        vista.pedidos.Controls.Add(demora.Length == 0 ? Tema.Texto("Sin pedidos demorados.") : Tema.Tabla(demora));
        Mostrar(vista);
    }

    private void ImportarCsv()
    {
        using var archivo = new OpenFileDialog { Filter = "CSV (*.csv)|*.csv" };
        if (archivo.ShowDialog(this) != DialogResult.OK) return;
        var productos = admin.VistaPreviaCsv(archivo.FileName);
        using var vista = new FormularioImportacion();
        vista.Text = "Importar productos";
        vista.descripcion.Text = $"{productos.Length:N0} productos válidos · Revisa la vista previa y confirma la importación.";
        vista.resultados.Controls.Add(Tema.Tabla(productos));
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

