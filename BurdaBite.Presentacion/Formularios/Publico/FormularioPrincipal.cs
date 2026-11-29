using BurdaBite.Formularios.Administracion;
using BurdaBite.Negocio;
using BurdaBite.Entidades;

namespace BurdaBite.Formularios.Publico;

public partial class FormularioPrincipal : Form
{
    private readonly Tienda tienda = null!;
    private readonly Dictionary<int, (Articulo Articulo, int Cantidad)> carrito = [];
    private Negocio.Administracion? administracion;
    private Guid solicitud = Guid.NewGuid();
    private bool intentoPendiente;
    private bool comprobando;
    private void AlPintarPortada(object? sender, PaintEventArgs e) =>
        Ilustraciones.Dibujar(e.Graphics, artePortada.ClientRectangle, "Hamburguesas", portada: true);
    private string modalidad = Tienda.Modalidades[0];
    private string observaciones = "";

    public FormularioPrincipal()
    {
        InitializeComponent();
        Load += (_, _) => Tema.Aplicar(this);
        foreach (var boton in new[] { botonInicio, botonMenu, botonCarrito, botonSeguimiento, botonAdministrar, botonReconectar })
        {
            boton.BackColor = Tema.Carbon;
            boton.ForeColor = Color.White;
            boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(58, 58, 58);
        }
        inicio.SizeChanged += (_, _) => AjustarInicio();
        vistaMenu.tarjetas.SizeChanged += (_, _) => AjustarTarjetas();
        AjustarInicio();
        MostrarVista(portada);
        ActualizarResumen();
        vistaMenu.continuar.Click += AlCarrito;
        vistaMenu.AlFiltrarProductos += AlFiltrarProductos;
        vistaCarrito.AlCambiarModalidad += AlCambiarModalidad;
        vistaCarrito.AlCambiarNotas += AlCambiarNotas;
        vistaCarrito.AlVaciar += AlVaciar;
        vistaCarrito.AlConfirmar += AlConfirmar;
        vistaCarrito.AlAbandonar += AlAbandonar;
        vistaSeguimiento.AlConsultar += AlConsultar;
    }

    public FormularioPrincipal(Tienda tienda) : this()
    {
        this.tienda = tienda;
        contacto.Text = Environment.GetEnvironmentVariable("BURGERBITE_CONTACTO") ?? contacto.Text;
    }

    private void AlMostrar(object? sender, EventArgs e)
    {
        conexion.Start();
        Ejecutar(Verificar);
    }

    private void AlVerificarConexion(object? sender, EventArgs e) => Ejecutar(Verificar);

    private void AlInicio(object? sender, EventArgs e) => Inicio();
    private void AlMenu(object? sender, EventArgs e) => Ejecutar(MostrarMenu);
    private void AlCarrito(object? sender, EventArgs e) => Carrito();
    private void AlSeguimiento(object? sender, EventArgs e) => Seguimiento();
    private void AlAdministrar(object? sender, EventArgs e) => Ejecutar(Administrar);
    private void AlReconectar(object? sender, EventArgs e) => Ejecutar(async () =>
    {
        await Verificar();
        if (!tienda.Demostracion) Aviso(await Tienda.DiagnosticarAzure(administracion: false));
    });

    protected override bool ProcessCmdKey(ref Message mensaje, Keys tecla)
    {
        switch (tecla)
        {
            case Keys.Control | Keys.M: Ejecutar(MostrarMenu); return true;
            case Keys.Control | Keys.K: Carrito(); return true;
            case Keys.Control | Keys.S: Seguimiento(); return true;
            default: return base.ProcessCmdKey(ref mensaje, tecla);
        }
    }

    private void Inicio() => MostrarVista(portada);

    private void AjustarInicio()
    {
        if (inicio.IsDisposed) return;
        int ancho = Math.Max(220, inicio.ClientSize.Width - inicio.Padding.Horizontal - 8);
        foreach (var etiqueta in new[] { subtitulo, descripcionInicio, publico, autores, atajos })
            etiqueta.MaximumSize = new Size(ancho, 0);
        accionesInicio.MaximumSize = new Size(ancho, 0);
    }

    private void AjustarTarjetas()
    {
        if (vistaMenu.tarjetas.IsDisposed) return;
        int disponible = Math.Max(224, vistaMenu.tarjetas.ClientSize.Width - vistaMenu.tarjetas.Padding.Horizontal);
        int columnas = Math.Max(1, disponible / 296);
        int ancho = Math.Max(224, (disponible - columnas * 16) / columnas);
        foreach (var tarjeta in vistaMenu.tarjetas.Controls.OfType<FlowLayoutPanel>())
        {
            tarjeta.Width = ancho;
            tarjeta.Height = 366;
            int contenidoAncho = Math.Max(184, ancho - tarjeta.Padding.Horizontal);
            foreach (Control control in tarjeta.Controls)
            {
                if (control is Label { AutoSize: true } etiqueta) etiqueta.MaximumSize = new Size(contenidoAncho, 0);
                else control.Width = contenidoAncho;
            }
        }
    }

    private async Task Verificar()
    {
        if (comprobando) return;
        comprobando = true;
        try
        {
            if (tienda.Demostracion) { estado.Text = "Demostración local · Datos de ejemplo"; conexion.Stop(); return; }
            estado.Text = "Comprobando conexión con Azure…";
            try { await tienda.Catalogo(); estado.Text = "Azure SQL · Catálogo disponible"; }
            catch (ReglaException) { estado.Text = "Azure SQL · Catálogo no disponible"; }
        }
        finally { comprobando = false; }
    }

    private async Task MostrarMenu()
    {
        MostrarVista(vistaMenu);
        vistaMenu.carga.Text = "Cargando el menú…";
        Tema.Vaciar(vistaMenu.tarjetas);
        vistaMenu.filtro.Visible = false;
        List<Articulo> menu;
        try { menu = await tienda.Catalogo(); }
        catch
        {
            vistaMenu.carga.Text = "Menú no disponible. Usa Reconectar y vuelve a abrirlo.";
            throw;
        }

        catalogo = menu;
        vistaMenu.categoria.Items.Clear();
        vistaMenu.categoria.Items.Add("Todas");
        vistaMenu.categoria.Items.AddRange(menu.Select(x => x.Categoria).Distinct().Cast<object>().ToArray());
        vistaMenu.busqueda.Clear();
        vistaMenu.categoria.SelectedIndex = 0;
        vistaMenu.filtro.Visible = true;
        vistaMenu.carga.Text = "";
        MostrarProductos();
    }

    private List<Articulo> catalogo = [];

    private void AlFiltrarProductos(object? sender, EventArgs e) => MostrarProductos();

    private void MostrarProductos()
    {
        if (vistaMenu.categoria.SelectedIndex < 0) return;
        Tema.Vaciar(vistaMenu.tarjetas);
        foreach (var item in catalogo.Where(x => (vistaMenu.categoria.SelectedIndex == 0 || x.Categoria == (string?)vistaMenu.categoria.SelectedItem)
            && (x.Producto.Nombre.Contains(vistaMenu.busqueda.Text, StringComparison.CurrentCultureIgnoreCase) ||
                x.Producto.Codigo.Contains(vistaMenu.busqueda.Text, StringComparison.OrdinalIgnoreCase))))
        {
            var p = item.Producto;
            var tarjeta = new FlowLayoutPanel
            {
                Width = 266, Height = 352, Margin = new Padding(0, 0, 14, 14), Padding = new Padding(12),
                FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.White
            };
            tarjeta.Controls.Add(VisualProducto(p, item.Categoria));
            tarjeta.Controls.Add(new Label { Text = item.Categoria.ToUpperInvariant(),
                ForeColor = Tema.Carbon, BackColor = Tema.Amarillo, Width = 232, Height = 25 });
            tarjeta.Controls.Add(new Label { Text = p.Nombre, Font = Tema.Subtitulo, Width = 232, Height = 42, AutoEllipsis = true });
            tarjeta.Controls.Add(new Label { Text = p.Descripcion, Width = 232, Height = 39, AutoEllipsis = true });
            var precio = Tema.Texto(item.DescuentoUnitario > 0 ? $"Promoción · ${item.PrecioFinal:F2} (antes ${p.Precio:F2})" : $"${p.Precio:F2}");
            if (item.DescuentoUnitario > 0) precio.BackColor = Tema.Naranja;
            tarjeta.Controls.Add(precio);
            var disponibilidad = Tema.Texto(p.Stock == 0 ? "Agotado" : "Disponible");
            disponibilidad.ForeColor = p.Stock == 0 ? Color.FromArgb(124, 26, 36) : Color.FromArgb(20, 83, 45);
            disponibilidad.Margin = new Padding(3, 0, 8, 4);
            tarjeta.Controls.Add(disponibilidad);
            var agregar = Tema.Boton(p.Stock == 0 ? "Agotado" : "Agregar al carrito", () =>
            {
                if (intentoPendiente) { Aviso("Reintenta la confirmación pendiente desde el carrito."); return; }
                var cantidad = carrito.GetValueOrDefault(p.Id).Cantidad;
                if (cantidad >= p.Stock) { Aviso("Alcanzaste el stock disponible."); return; }
                carrito[p.Id] = (item, cantidad + 1);
                ActualizarResumen();
                estado.Text = $"{(tienda.Demostracion ? "Demostración local" : "Azure SQL")} · Producto agregado · {carrito.Values.Sum(x => x.Cantidad)} unidades en el carrito";
            });
            agregar.Enabled = p.Stock > 0;
            agregar.AutoSize = false;
            agregar.Height = 42;
            tarjeta.Controls.Add(agregar);
            Tema.Estilizar(tarjeta);
            vistaMenu.tarjetas.Controls.Add(tarjeta);
        }
        if (vistaMenu.tarjetas.Controls.Count == 0) vistaMenu.tarjetas.Controls.Add(Tema.Texto("No hay productos que coincidan."));
        AjustarTarjetas();
    }

    private static Control VisualProducto(Producto producto, string categoria)
    {
        if (!string.IsNullOrEmpty(producto.Imagen) && Producto.NombreImagenValido(producto.Imagen))
        {
            string archivo = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BurdaBite", "Imagenes", producto.Imagen);
            try
            {
                var info = new FileInfo(archivo);
                if (info.Exists && info.Length <= 5_000_000)
                {
                    using var origen = Image.FromFile(archivo);
                    if (origen.Width <= 4096 && origen.Height <= 4096)
                    {
                        var imagen = new Bitmap(origen);
                        var foto = new PictureBox
                        {
                            Image = imagen, SizeMode = PictureBoxSizeMode.Zoom, Width = 232, Height = 96,
                            BackColor = Tema.Crema, AccessibleName = producto.Nombre
                        };
                        foto.Disposed += (_, _) => imagen.Dispose();
                        return foto;
                    }
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or OutOfMemoryException or System.Runtime.InteropServices.ExternalException)
            {
                // La tarjeta sigue disponible con el recurso de sustitución.
            }
        }

        var ilustracion = new Panel
        {
            Width = 232, Height = 104, BackColor = Tema.Crema,
            AccessibleName = "Ilustración de referencia · " + categoria
        };
        ilustracion.Paint += (_, e) => Ilustraciones.Dibujar(e.Graphics, ilustracion.ClientRectangle, categoria);
        return ilustracion;
    }

    private void ActualizarResumen()
    {
        int unidades = carrito.Values.Sum(x => x.Cantidad);
        vistaMenu.resumenPedido.Text = unidades == 0 ? "Elige un producto para empezar." :
            $"Unidades: {unidades}\nTotal estimado: ${carrito.Values.Sum(x => x.Articulo.PrecioFinal * x.Cantidad):F2}";
        vistaMenu.continuar.Enabled = unidades > 0;
        botonCarrito.Text = unidades == 0 ? "Carrito" : $"Carrito ({unidades})";
    }

    private void Carrito()
    {
        ActualizarResumen();
        MostrarVista(vistaCarrito);
        Tema.Vaciar(vistaCarrito.lineasCarrito);
        vistaCarrito.opcionesCarrito.Visible = carrito.Count > 0;
        vistaCarrito.vacioCarrito.Visible = carrito.Count == 0;
        vistaCarrito.Ajustar();
        if (carrito.Count == 0) return;
        foreach (var (id, (articulo, cantidad)) in carrito)
        {
            var fila = Tema.Fila(true);
            fila.Padding = new Padding(8);
            fila.BackColor = Color.White;
            fila.MinimumSize = new Size(265, 0);
            if (!string.IsNullOrEmpty(articulo.Producto.Imagen))
            {
                var miniatura = VisualProducto(articulo.Producto, articulo.Categoria);
                miniatura.Size = new Size(72, 52);
                fila.Controls.Add(miniatura);
            }
            fila.Controls.Add(Tema.Texto($"{articulo.Producto.Nombre}   × {cantidad}   ${articulo.PrecioFinal * cantidad:F2}"));
            void Cambiar(int nueva)
            {
                if (nueva > articulo.Producto.Stock) { Aviso("Alcanzaste el stock disponible."); return; }
                if (nueva <= 0) carrito.Remove(id); else carrito[id] = (articulo, nueva);
                Carrito();
            }
            var editar = new[] { Tema.Boton("−", () => Cambiar(cantidad - 1)),
                Tema.Boton("+", () => Cambiar(cantidad + 1)), Tema.Boton("Eliminar", () => Cambiar(0)) };
            foreach (var boton in editar) boton.Enabled = !intentoPendiente;
            var acciones = Tema.Fila();
            acciones.Controls.AddRange(editar);
            fila.Controls.Add(acciones);
            Tema.Estilizar(fila);
            vistaCarrito.lineasCarrito.Controls.Add(fila);
        }
        var subtotal = carrito.Values.Sum(x => x.Articulo.Producto.Precio * x.Cantidad);
        var descuento = carrito.Values.Sum(x => x.Articulo.DescuentoUnitario * x.Cantidad);
        vistaCarrito.subtotales.Text = $"Subtotal ${subtotal:F2}\nDescuentos ${descuento:F2}";
        vistaCarrito.totalCarrito.Text = $"Total ${subtotal - descuento:F2}";
        if (vistaCarrito.modo.Items.Count == 0) vistaCarrito.modo.Items.AddRange(Tienda.Modalidades.Cast<object>().ToArray());
        vistaCarrito.modo.SelectedItem = modalidad;
        vistaCarrito.modo.Enabled = !intentoPendiente;
        vistaCarrito.notas.Text = observaciones;
        vistaCarrito.notas.ReadOnly = intentoPendiente;
        vistaCarrito.vaciar.Enabled = !intentoPendiente;
        vistaCarrito.confirmar.Text = intentoPendiente ? "Reintentar confirmación" : "Confirmar pedido";
        vistaCarrito.abandonar.Visible = intentoPendiente;
        vistaCarrito.Ajustar();
    }

    private void AlCambiarModalidad(object? sender, EventArgs e)
    {
        if (vistaCarrito.modo.SelectedItem is string opcion) modalidad = opcion;
    }

    private void AlCambiarNotas(object? sender, EventArgs e) => observaciones = vistaCarrito.notas.Text;

    private void AlVaciar(object? sender, EventArgs e)
    {
        if (MessageBox.Show(this, "¿Vaciar todos los productos?", Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        carrito.Clear();
        Carrito();
    }

    private void AlConfirmar(object? sender, EventArgs e) => Ejecutar(async () =>
    {
        if (!intentoPendiente && MessageBox.Show(this, "¿Enviar el pedido al restaurante?", Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        intentoPendiente = !tienda.Demostracion;
        try
        {
            var resultado = await tienda.Pedir(solicitud, modalidad, observaciones,
                carrito.Select(x => new CantidadProducto(x.Key, x.Value.Cantidad)));
            carrito.Clear();
            ActualizarResumen();
            intentoPendiente = false;
            solicitud = Guid.NewGuid();
            observaciones = "";
            Seguimiento(resultado);
        }
        catch { intentoPendiente = false; Carrito(); throw; }
    });

    private void AlAbandonar(object? sender, EventArgs e)
    {
        if (MessageBox.Show(this, "El pedido podría haberse registrado. Consulta al restaurante antes de crear otro. ¿Abandonar?", Text,
            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        intentoPendiente = false;
        solicitud = Guid.NewGuid();
        carrito.Clear();
        Carrito();
    }

    private void Seguimiento() => Seguimiento(null);

    private void Seguimiento(Pedido? pedido)
    {
        MostrarVista(vistaSeguimiento);
        vistaSeguimiento.codigo.Text = pedido?.Token ?? "";
        vistaSeguimiento.tituloSeguimiento.Text = pedido is null ? "Sigue tu pedido" : $"Pedido #{pedido.Id} recibido";
        vistaSeguimiento.totalSeguimiento.Text = pedido is null ? "" : $"Total definitivo ${pedido.Total:F2}. Conserva tu código privado.";
        vistaSeguimiento.totalSeguimiento.Visible = pedido is not null;
        vistaSeguimiento.resultado.Text = "";
        if (pedido is not null) MostrarSeguimiento(new Entidades.Seguimiento(pedido.Id, pedido.Estado));
    }

    private void AlConsultar(object? sender, EventArgs e) => Ejecutar(async () =>
        MostrarSeguimiento(await tienda.Seguir(vistaSeguimiento.codigo.Text)));

    private void MostrarSeguimiento(Entidades.Seguimiento? dato)
    {
        vistaSeguimiento.resultado.Text = dato is null ? "No encontramos un pedido con ese código." : $"Pedido #{dato.Id} · {dato.Estado}";
        if (dato is not null && dato.Estado != "Cancelado")
            vistaSeguimiento.resultado.Text += Environment.NewLine + string.Join("  →  ", Tienda.Estados.Select(x => x == dato.Estado ? $"[{x}]" : x));
    }

    private async Task Administrar()
    {
        administracion ??= tienda.AbrirAdministracion();
        var inicial = await Task.Run(administracion.RequiereConfiguracion);
        using var login = new FormularioAcceso(administracion, inicial);
        if (login.ShowDialog(this) != DialogResult.OK) return;
        try { using var panel = new FormularioAdministracion(administracion); panel.ShowDialog(this); }
        finally { administracion.Salir(); }
    }

    private void MostrarVista(Control vista)
    {
        foreach (Control pagina in contenido.Controls) pagina.Visible = pagina == vista;
        var activo = vista == portada ? botonInicio : vista == vistaMenu ? botonMenu :
            vista == vistaCarrito ? botonCarrito : botonSeguimiento;
        foreach (var boton in new[] { botonInicio, botonMenu, botonCarrito, botonSeguimiento })
        {
            bool seleccionado = boton == activo;
            boton.BackColor = seleccionado ? Tema.Amarillo : Tema.Carbon;
            boton.ForeColor = seleccionado ? Tema.Carbon : Color.White;
            boton.FlatAppearance.MouseOverBackColor = seleccionado ? ControlPaint.Light(Tema.Amarillo, 0.85f) : Color.FromArgb(58, 58, 58);
        }
        vista.BringToFront();
    }
    private void Aviso(string mensaje) => MessageBox.Show(this, mensaje, "BurdaBite", MessageBoxButtons.OK, MessageBoxIcon.Information);
    private async void Ejecutar(Func<Task> accion)
    {
        if (!Enabled) return;
        Enabled = false;
        try { await accion(); }
        catch (ReglaException e) { Aviso(e.Message); }
        catch (Exception) { Aviso("No se pudo completar la operación. Vuelve a intentarlo."); }
        finally { if (!IsDisposed) Enabled = true; }
    }
}
