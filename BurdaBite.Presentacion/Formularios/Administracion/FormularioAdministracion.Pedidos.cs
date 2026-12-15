using BurdaBite.Formularios.Cocina;
using System.Drawing.Printing;
using BurdaBite.Entidades;
using BurdaBite.Negocio;

namespace BurdaBite.Formularios.Administracion;

public sealed partial class FormularioAdministracion
{
    private FlowLayoutPanel? tablero;

    private void Pedidos() => ListaPedidos(false);
    private void Pagos() => ListaPedidos(true);

    private void ListaPedidos(bool pagos, bool archivados = false)
    {
        Encabezado(pagos ? "Pagos" : "Pedidos");
        var vista = new VistaPedidos();
        var pedidos = admin.Pedidos().Where(p => pagos || p.Archivado == archivados).ToArray();
        vista.archivados.Visible = vista.archivo.Visible = !pagos;
        vista.archivados.Checked = archivados;
        vista.archivo.Text = archivados ? "Restaurar" : "Archivar";
        vista.archivados.CheckedChanged += (_, _) => Seguro(() => ListaPedidos(false, vista.archivados.Checked));
        vista.archivo.Click += (_, _) => Seguro(() =>
        {
            var pedido = Seleccionado();
            if (MessageBox.Show(this, $"¿{vista.archivo.Text} el pedido #{pedido.Id}?", "Pedidos",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            admin.Archivar(pedido.Id, !archivados);
            ListaPedidos(false, archivados);
        });
        CargarOpciones(vista.estado, ["Todos los estados", .. Tienda.Estados, "Cancelado"]);
        var filas = pedidos.Select(p => new FilaPedido(p.Id, FechaPanama.Local(p.Fecha), p.Cliente, p.Modalidad, p.Estado,
            p.Total, p.Cobrado, Negocio.Administracion.Activo(p) ? Math.Max(0, (int)(DateTime.UtcNow - p.Fecha).TotalMinutes) : null)).ToArray();
        void Filtrar() => vista.tabla.DataSource = filas.Where(p =>
            (!vista.desde.Checked || p.FechaPanama.Date >= vista.desde.Value.Date)
            && (!vista.hasta.Checked || p.FechaPanama.Date <= vista.hasta.Value.Date)
            && (vista.estado.SelectedIndex == 0 || p.Estado == Valor(vista.estado))).ToArray();
        vista.estado.SelectedIndexChanged += (_, _) => Filtrar();
        vista.desde.ValueChanged += (_, _) => Filtrar();
        vista.hasta.ValueChanged += (_, _) => Filtrar();
        Filtrar();
        Pedido Seleccionado() => pedidos.FirstOrDefault(p => p.Id == Elegido<FilaPedido>(vista.tabla).Numero)
            ?? throw new ReglaException("El pedido seleccionado ya no está disponible.");
        vista.detalle.Text = pagos ? "Gestionar pagos" : vista.detalle.Text;
        vista.avanzar.Visible = !pagos;
        vista.cancelar.Visible = !pagos;
        vista.comprobante.Visible = !pagos;
        void ActualizarAcciones()
        {
            if (pagos) return;
            var fila = vista.tabla.CurrentRow?.DataBoundItem as FilaPedido;
            int paso = fila is null ? -1 : Tienda.Estados.ToList().IndexOf(fila.Estado);
            bool puedeAvanzar = paso >= 0 && paso < Tienda.Estados.Count - 1;
            vista.avanzar.Enabled = puedeAvanzar;
            vista.avanzar.Text = puedeAvanzar ? $"Avanzar a {Tienda.Estados[paso + 1]}" : "Pedido cerrado";
            vista.cancelar.Enabled = fila is not null && fila.Estado is not ("Entregado" or "Cancelado");
            vista.detalle.Enabled = vista.comprobante.Enabled = vista.archivo.Enabled = fila is not null;
        }
        vista.tabla.SelectionChanged += (_, _) => ActualizarAcciones();
        vista.Detalle += (_, _) => Seguro(() => Detalle(Seleccionado(), pagos));
        if (!pagos)
        {
            vista.Avanzar += (_, _) => Seguro(() => { Avanzar(Seleccionado()); Pedidos(); });
            vista.Cancelar += (_, _) => Seguro(() =>
            {
                var p = Seleccionado();
                var campos = new CamposCancelacion();
                using var e = new FormularioEditor($"Cancelar pedido #{p.Id}", campos);
                var motivo = campos.motivo;
                if (e.Abrir(this, () => admin.EstadoPedido(p.Id, p.Estado, "Cancelado", motivo.Text.Trim()))) Pedidos();
            });
            vista.Comprobante += (_, _) => Seguro(() => Comprobante(Seleccionado()));
        }
        Mostrar(vista);
        ActualizarAcciones();
    }

    private sealed record FilaPedido(int Numero, DateTime FechaPanama, string Cliente, string Modalidad, string Estado, decimal Total, decimal Cobrado, int? EsperaMinutos);

    private void Detalle(Pedido p, bool verPagos)
    {
        using var ventana = new FormularioDetallePedido();
        ventana.Text = $"Pedido #{p.Id} · {p.Estado}";
        ventana.lineas.Controls.Add(Tema.Tabla(p.Lineas));
        ventana.historial.Controls.Add(Tema.Tabla(p.Historial.Select(h => h with { Fecha = FechaPanama.Local(h.Fecha) }).ToArray()));
        var tablaPagos = Tema.Tabla(p.Pagos.Select(x => x with { Fecha = FechaPanama.Local(x.Fecha), FechaConfirmacion = x.FechaConfirmacion is DateTime fecha ? FechaPanama.Local(fecha) : null }).ToArray());
        ventana.pagos.Controls.Add(tablaPagos);
        ventana.tabs.SelectedTab = verPagos ? ventana.pagos : ventana.lineas;
        ventana.barra.Visible = verPagos;
        ActualizarNotas();
        if (verPagos)
        {
            ventana.Registrar += (_, _) => Seguro(() =>
            {
                var campos = new CamposPago();
                using var e = new FormularioEditor("Registrar pago pendiente", campos);
                var metodo = campos.metodo;
                CargarOpciones(metodo, Tienda.Metodos);
                var monto = campos.monto;
                monto.Maximum = p.Total;
                monto.Value = Math.Max(0, p.Total - p.Pagos.Where(x => x.Estado != "Anulado").Sum(x => x.Monto));
                var referencia = campos.referencia;
                if (e.Abrir(ventana, () => admin.RegistrarPago(p.Id, Valor(metodo), monto.Value, referencia.Text.Trim())))
                    ActualizarPagos();
            });
            ventana.Confirmar += (_, _) => CambiarPago("Confirmar", "Confirmado");
            ventana.Anular += (_, _) => CambiarPago("Anular", "Anulado");
        }
        ventana.ShowDialog(this);
        if (verPagos) Pagos();

        void ActualizarPagos()
        {
            p = admin.Pedidos().First(x => x.Id == p.Id);
            tablaPagos.DataSource = p.Pagos.Select(x => x with { Fecha = FechaPanama.Local(x.Fecha), FechaConfirmacion = x.FechaConfirmacion is DateTime fecha ? FechaPanama.Local(fecha) : null }).ToArray();
            ActualizarNotas();
        }

        void ActualizarNotas() => ventana.notas.Text = $"{(p.Cliente.Length > 0 ? p.Cliente + " · " : "")}{p.Modalidad} · {p.Telefono} · {p.Direccion}\n{p.Observaciones}\nTotal ${p.Total:F2} · Pagos confirmados ${p.Cobrado:F2}";
        void CambiarPago(string accion, string estado) => Seguro(() =>
        {
            var pago = Elegido<Pago>(tablaPagos);
            if (MessageBox.Show(ventana, $"¿{accion} el pago #{pago.Id}?", Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            admin.EstadoPago(p.Id, pago.Id, estado);
            ActualizarPagos();
        });
    }

    private void Avanzar(Pedido p)
    {
        int paso = Tienda.Estados.ToList().IndexOf(p.Estado);
        if (paso < 0 || paso == Tienda.Estados.Count - 1) throw new ReglaException("El pedido ya está cerrado.");
        admin.EstadoPedido(p.Id, p.Estado, Tienda.Estados[paso + 1]);
    }

    private void Cocina()
    {
        Encabezado("Cocina");
        var vista = new VistaCocina();
        tablero = vista.tarjetas;
        vista.Actualizar += AlActualizarCocina;
        Mostrar(vista);
        cocina.Start();
        _ = RefrescarCocina();
    }

    private async Task RefrescarCocina()
    {
        var panel = tablero;
        if (refrescandoCocina || panel is null || panel.IsDisposed) return;
        refrescandoCocina = true;
        try
        {
            var pedidos = await Task.Run(admin.Pedidos);
            if (panel.IsDisposed || panel != tablero) return;
            panel.SuspendLayout();
            try
            {
                Tema.Vaciar(panel);
                foreach (string estado in Tienda.Estados.Take(Tienda.Estados.Count - 1))
                {
                    var columna = Tema.Fila(true);
                    columna.MinimumSize = new Size(224, 0);
                    columna.Padding = new Padding(8);
                    columna.BackColor = Tema.GrisClaro;
                    var activos = pedidos.Where(p => p.Estado == estado).OrderBy(p => p.Fecha).ToArray();
                    columna.Controls.Add(new Label { Text = $"{estado} ({activos.Length})", AutoSize = true, Font = Tema.Subtitulo });
                    if (activos.Length == 0) columna.Controls.Add(Tema.Texto("Sin pedidos en esta etapa"));
                    foreach (var p in activos)
                    {
                        var bloque = Tema.Fila(true);
                        var minutos = Math.Max(0, (int)(DateTime.UtcNow - p.Fecha).TotalMinutes);
                        bloque.BackColor = minutos >= demoraMinutos ? Tema.Rosa : Color.White;
                        bloque.MinimumSize = new Size(196, 0);
                        bloque.Padding = new Padding(8);
                        bloque.Controls.Add(new Label { Text = $"Pedido #{p.Id}", AutoSize = true, Font = Tema.Subtitulo });
                        var descripcion = string.Join("\n", p.Lineas.Select(l => $"{l.Cantidad} × {l.Producto}"));
                        bloque.Controls.Add(new Label
                        {
                            Text = $"{p.Modalidad} · {minutos} min{(minutos >= demoraMinutos ? " · Demorado" : "")}\n{descripcion}\n{p.Observaciones}",
                            AutoSize = true, MaximumSize = new Size(184, 0)
                        });
                        var avanzar = Tema.Boton(Tienda.Estados[Tienda.Estados.ToList().IndexOf(estado) + 1]);
                        avanzar.Click += async (_, _) =>
                        {
                            if (!avanzar.Enabled) return;
                            avanzar.Enabled = false;
                            try
                            {
                                await Task.Run(() => Avanzar(p));
                            }
                            catch (Exception error)
                            {
                                string mensaje = error is ReglaException regla
                                    ? regla.Message
                                    : "No se pudo actualizar el pedido.";
                                if (error.InnerException is Microsoft.Data.SqlClient.SqlException sql)
                                    mensaje += $"\n\nCódigo SQL {sql.Number}. Detalles técnicos: {BurdaBite.Negocio.Diagnostico.RutaLog}";
                                else if (error is not ReglaException)
                                {
                                    BurdaBite.Negocio.Diagnostico.RegistrarError("Cocina.Avanzar", error);
                                    mensaje += $"\n\nDetalles técnicos: {BurdaBite.Negocio.Diagnostico.RutaLog}";
                                }
                                if (!IsDisposed) MessageBox.Show(this, mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                            finally { if (!avanzar.IsDisposed) avanzar.Enabled = true; }
                            try { await RefrescarCocina(); }
                            catch (Exception error) { BurdaBite.Negocio.Diagnostico.RegistrarError("Cocina.RefrescarCocina", error); }
                        };
                        avanzar.MinimumSize = new Size(144, 46);
                        bloque.Controls.Add(avanzar);
                        Tema.Estilizar(bloque);
                        columna.Controls.Add(bloque);
                    }
                    panel.Controls.Add(columna);
                }
                pie.Text = $"  Cocina · {admin.Origen} · Actualizado a las {DateTime.Now:HH:mm:ss}";
            }
            finally { panel.ResumeLayout(); }
        }
        catch (Exception error)
        {
            BurdaBite.Negocio.Diagnostico.RegistrarError("Cocina.RefrescarCocina", error);
            if (!IsDisposed) pie.Text = "  Cocina · Error al actualizar. Revisa el registro técnico.";
        }
        finally { refrescandoCocina = false; }
    }

    private void Comprobante(Pedido p) => ComprobanteDigital.Mostrar(this, p, admin.Demostracion, admin.Configuracion().Contacto);
}
