using BurdaBite.Formularios.Administracion;
using BurdaBite.Negocio;
using BurdaBite.Entidades;

namespace BurdaBite.Formularios.Publico;

public partial class FormularioPrincipal : Form
{
    private Tienda tienda = null!;
    private bool conexionInteractiva;
    private bool configurandoConexion;
    private readonly Dictionary<int, (Articulo Articulo, int Cantidad)> carrito = [];
    private Negocio.Administracion? administracion;
    private Guid solicitud = Guid.NewGuid();
    private bool intentoPendiente;
    private bool comprobando;
    private bool servicioDisponible;
    private bool ajustandoTarjetas;
    private bool ajustandoNavegacion;
    private Image? logoBurda;
    private Image? qrBurda;
    private Image? fotoPortada;
    private void AlPintarPortada(object? sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Tema.Carbon);
        var espacio = artePortada.ClientRectangle;
        using var linea = new Pen(Tema.Amarillo, 2);
        if (espacio.Width < 40 || espacio.Height < 60) return;
        e.Graphics.DrawRectangle(linea, 12, 12, espacio.Width - 25, espacio.Height - 25);
        int pie = Math.Min(100, espacio.Height / 4);
        var foto = new Rectangle(14, 14, espacio.Width - 28, espacio.Height - pie - 14);
        if (fotoPortada is not null) MarcaBurda.Cubrir(e.Graphics, fotoPortada, foto);
        else if (logoBurda is not null) MarcaBurda.Dibujar(e.Graphics, logoBurda, foto);
        var titulo = new Rectangle(24, foto.Bottom, Math.Max(1, espacio.Width - (espacio.Width >= 240 ? 110 : 48)), pie);
        TextRenderer.DrawText(e.Graphics, "BurdaBurger", Tema.Subtitulo, titulo, Color.White,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        if (qrBurda is not null && espacio.Width >= 240 && pie >= 68)
        {
            var areaQr = new Rectangle(espacio.Width - 79, foto.Bottom + (pie - 60) / 2, 52, 52);
            e.Graphics.FillRectangle(Brushes.White, Rectangle.Inflate(areaQr, 4, 4));
            MarcaBurda.Dibujar(e.Graphics, qrBurda, areaQr);
        }
    }
    private string modalidad = Tienda.Modalidades[0];
    private string observaciones = "";
    private Cliente[] clientesPedido = [];
    private Pedido? pedidoConsultado;
    private System.Windows.Forms.Timer? actualizacionSeguimiento;

    public FormularioPrincipal() => InitializeComponent();

    public FormularioPrincipal(Tienda tienda) : this()
    {
        this.tienda = tienda;
        conexionInteractiva = !tienda.Demostracion && !tienda.SqlLocal;
        configurarConexion.Visible = conexionInteractiva;
        Load += (_, _) => { Tema.Aplicar(this); AjustarPortada(); AjustarNavegacion(); };
        barra.SizeChanged += (_, _) => AjustarNavegacion();
        inicio.SizeChanged += (_, _) => AjustarPortada();
        foreach (var boton in new[] { botonInicio, botonMenu, botonCarrito, botonSeguimiento, botonAdministrar })
        {
            boton.Font = Tema.Fuente;
            boton.Margin = new Padding(3, 2, 3, 2);
            boton.Padding = new Padding(27, 0, 8, 0);
            boton.Paint += Ilustraciones.IconoNavegacion;
            Tema.Navegacion(boton, false);
        }
        vistaMenu.tarjetas.SizeChanged += (_, _) => AjustarTarjetas();
        vistaMenu.VisibleChanged += (_, _) => { if (vistaMenu.Visible) AjustarTarjetas(); };
        DpiChanged += (_, _) => { if (IsHandleCreated) BeginInvoke(new Action(AjustarTarjetas)); };
        MostrarVista(portada);
        ActualizarResumen();
        vistaMenu.continuar.Click += AlCarrito;
        vistaMenu.AlFiltrarProductos += AlFiltrarProductos;
        vistaCarrito.AlVolverMenu += AlMenu;
        vistaCarrito.AlCambiarModalidad += AlCambiarModalidad;
        vistaCarrito.AlCambiarNotas += AlCambiarNotas;
        vistaCarrito.AlVaciar += AlVaciar;
        vistaCarrito.AlConfirmar += AlConfirmar;
        vistaCarrito.AlAbandonar += AlAbandonar;
        vistaCarrito.cliente.SelectionChangeCommitted += (_, _) =>
            vistaCarrito.telefono.Text = clientesPedido.FirstOrDefault(c => c.Nombre == vistaCarrito.cliente.Text)?.Telefono ?? "";
        vistaSeguimiento.AlConsultar += AlConsultar;
        vistaSeguimiento.copiarCodigo.Click += (_, _) => Ejecutar(() =>
        {
            string codigo = vistaSeguimiento.codigo.Text.Trim();
            if (codigo.Length != 64 || !codigo.All(Uri.IsHexDigit)) throw new ReglaException("Introduce un código privado válido.");
            Clipboard.SetText(codigo);
            Aviso("Código privado copiado.");
            return Task.CompletedTask;
        });
        vistaSeguimiento.comprobante.Click += (_, _) => Ejecutar(async () =>
            ComprobanteDigital.Mostrar(this, await tienda.Comprobante(vistaSeguimiento.codigo.Text), tienda.Demostracion, contacto.Text));
        vistaSeguimiento.imprimirComprobante.Click += (_, _) => Ejecutar(async () =>
            ComprobanteDigital.Imprimir(this, await tienda.Comprobante(vistaSeguimiento.codigo.Text), tienda.Demostracion, contacto.Text));
        vistaSeguimiento.actualizar.Click += AlConsultar;
        actualizacionSeguimiento = new System.Windows.Forms.Timer(components!) { Interval = 60000 };
        actualizacionSeguimiento.Tick += (_, _) =>
        {
            if (vistaSeguimiento.Visible && pedidoConsultado is not null && Enabled) AlConsultar(vistaSeguimiento.actualizar, EventArgs.Empty);
        };
        vistaSeguimiento.VisibleChanged += (_, _) =>
        {
            if (vistaSeguimiento.Visible && pedidoConsultado is not null) actualizacionSeguimiento.Start();
            else actualizacionSeguimiento.Stop();
        };
        vistaSeguimiento.guardarPdf.Click += (_, _) => Ejecutar(async () =>
        {
            var pedido = await tienda.Comprobante(vistaSeguimiento.codigo.Text);
            using var archivo = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = $"BurdaBite-{pedido.Id}.pdf" };
            if (archivo.ShowDialog(this) == DialogResult.OK)
                ComprobanteDigital.GuardarPdf(pedido, tienda.Demostracion, contacto.Text, archivo.FileName);
        });

        vistaCarrito.metodoPago.Items.AddRange(Tienda.Metodos.Cast<object>().ToArray());
        logoBurda = MarcaBurda.Cargar("logo-original.jpg");
        logoNavegacion.Image = logoBurda;
        qrBurda = MarcaBurda.Cargar("qr-redes.png");
        fotoPortada = MarcaBurda.Cargar("burdaburger.png", "Productos");
        Disposed += (_, _) => { logoBurda?.Dispose(); qrBurda?.Dispose(); fotoPortada?.Dispose(); };
        contacto.Text = CatalogoBurda.Perfil.Contacto;
    }

    private void AjustarPortada()
    {
        int ancho = Math.Max(80, inicio.ClientSize.Width - inicio.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 8);
        foreach (var etiqueta in inicio.Controls.OfType<Label>()) etiqueta.MaximumSize = new Size(ancho, 0);
        accionesInicio.MaximumSize = new Size(ancho, 0);
    }

    private void AjustarNavegacion()
    {
        if (ajustandoNavegacion) return;
        ajustandoNavegacion = true;
        barra.SuspendLayout();
        try
        {
            int Escala(int medida) => medida * DeviceDpi / 96;
            int ancho = barra.ClientSize.Width;
            bool compacto = ancho < Escala(860);
            bool mostrarLogo = ancho >= Escala(600);
            logoNavegacion.Visible = mostrarLogo;
            botonAdministrar.Text = compacto ? "Admin" : "Administración";
            botonSeguimiento.Text = compacto ? "Seguir" : "Seguimiento";
            int requerido = barra.Padding.Horizontal + nombreNavegacion.PreferredWidth + nombreNavegacion.Margin.Horizontal;
            if (mostrarLogo) requerido += logoNavegacion.Width + logoNavegacion.Margin.Horizontal;
            foreach (var boton in new[] { botonInicio, botonMenu, botonCarrito, botonSeguimiento, botonAdministrar })
            {
                boton.AutoSize = false;
                boton.MinimumSize = Size.Empty;
                boton.Size = new Size(TextRenderer.MeasureText(boton.Text, boton.Font).Width + Escala(compacto ? 34 : 43), Escala(42));
                requerido += boton.Width + boton.Margin.Horizontal;
            }
            barra.WrapContents = requerido > ancho;
            barra.Height = Escala(barra.WrapContents ? 114 : 66);
        }
        finally
        {
            barra.ResumeLayout(true);
            ajustandoNavegacion = false;
        }
    }

    private async Task ActualizarContacto()
    {
        string dato;
        try { dato = await tienda.ContactoPublico(); }
        catch (ReglaException) { return; }
        if (!IsDisposed) contacto.Text = string.IsNullOrWhiteSpace(dato) ? CatalogoBurda.Perfil.Contacto : dato;
    }

    private async void AlMostrar(object? sender, EventArgs e)
    {
        if (tienda is null) return;
        if (conexionInteractiva && !ConexionAzure.Configurada()) CambiarConexion(false);
        await Verificar();
        if (!IsDisposed) conexion.Start();
    }

    private async void AlVerificarConexion(object? sender, EventArgs e) { if (Enabled && !configurandoConexion) await Verificar(); }

    private void AlInicio(object? sender, EventArgs e) => Inicio();
    private void AlMenu(object? sender, EventArgs e) => Ejecutar(MostrarMenu);
    private void AlCarrito(object? sender, EventArgs e) => Carrito();
    private void AlSeguimiento(object? sender, EventArgs e) => Seguimiento();
    private void AlAdministrar(object? sender, EventArgs e) => Ejecutar(Administrar);
    private void AlReintentar(object? sender, EventArgs e) => Ejecutar(async () =>
    {
        await Verificar();
        if (vistaMenu.Visible && servicioDisponible) await MostrarMenu();
    });

    private async void AlConfigurarConexion(object? sender, EventArgs e)
    {
        if (!conexionInteractiva || comprobando || configurandoConexion) return;
        if (!CambiarConexion(false)) return;
        if (vistaMenu.Visible) Ejecutar(MostrarMenu);
        else await Verificar();
    }

    private bool CambiarConexion(bool administrativa)
    {
        configurandoConexion = true;
        try
        {
            if (!FormularioConexion.Mostrar(this, administrativa)) return false;
            tienda = Tienda.Abrir(OrigenDatos.Azure);
            if (administrativa) administracion = null;
            return true;
        }
        finally { configurandoConexion = false; }
    }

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

    private void AjustarTarjetas()
    {
        var panel = vistaMenu.tarjetas;
        if (ajustandoTarjetas || panel.IsDisposed || panel.ClientSize.Width <= 0) return;
        ajustandoTarjetas = true;
        panel.SuspendLayout();
        try
        {
            // Las tarjetas se crean durante la ejecución: sus medidas deben seguir el DPI real.
            int Escala(int valor) => Math.Max(1, (int)Math.Round(valor * Math.Max(panel.DeviceDpi / 96.0, panel.Font.Height / 17.0)));
            int margen = Escala(12), relleno = Escala(12);
            // Reservar el ancho de la barra vertical incluso antes de que aparezca.
            int disponible = Math.Max(1, panel.ClientSize.Width - panel.Padding.Horizontal - Escala(20));
            int columnas = Math.Clamp(disponible / Escala(246), 1, 6);
            int ancho = Math.Max(1, (disponible - columnas * margen) / columnas);
            int contenidoAncho = Math.Max(1, ancho - relleno * 2);
            var tarjetas = panel.Controls.OfType<FlowLayoutPanel>().ToArray();
            int[] alturas = new int[tarjetas.Length == 0 ? 0 : tarjetas.Max(t => t.Controls.Count)];
            foreach (var tarjeta in tarjetas)
            {
                tarjeta.SuspendLayout();
                try
                {
                    tarjeta.Margin = new Padding(0, 0, margen, margen);
                    tarjeta.Padding = new Padding(relleno);
                    tarjeta.Width = ancho;
                    int altura = tarjeta.Padding.Vertical;
                    foreach (Control control in tarjeta.Controls)
                    {
                        control.Margin = new Padding(0, 0, 0, Escala(5));
                        control.Width = contenidoAncho;
                        if (control is Label etiqueta)
                        {
                            int texto = TextRenderer.MeasureText(etiqueta.Text, etiqueta.Font,
                                new Size(Math.Max(1, contenidoAncho - etiqueta.Padding.Horizontal), int.MaxValue),
                                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
                            int minimo = etiqueta.Name switch
                            {
                                "nombreProducto" => Escala(42),
                                "descripcionProducto" => Escala(35),
                                "precioProducto" => Escala(38),
                                _ => Escala(26)
                            };
                            etiqueta.Height = Math.Max(minimo, texto + etiqueta.Padding.Vertical + Escala(5));
                        }
                        else if (control is Button boton)
                        {
                            boton.MinimumSize = Size.Empty;
                            boton.Padding = new Padding(Escala(4), 0, Escala(4), 0);
                            boton.Height = Math.Max(Escala(44), TextRenderer.MeasureText(boton.Text, boton.Font,
                                new Size(contenidoAncho, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + Escala(12));
                        }
                        else control.Height = Escala(130);
                        int indice = tarjeta.Controls.GetChildIndex(control);
                        alturas[indice] = Math.Max(alturas[indice], control.Height);
                        altura += control.Height + control.Margin.Vertical;
                    }
                    tarjeta.Height = altura;
                }
                finally { tarjeta.ResumeLayout(true); }
            }
            // Igualar cada sección, no solo el total: precios y botones quedan alineados.
            foreach (var tarjeta in tarjetas)
            {
                tarjeta.SuspendLayout();
                try
                {
                    tarjeta.Height = tarjeta.Padding.Vertical + alturas.Take(tarjeta.Controls.Count).Sum() + tarjeta.Controls.Count * Escala(5);
                    for (int i = 0; i < tarjeta.Controls.Count; i++) tarjeta.Controls[i].Height = alturas[i];
                }
                finally { tarjeta.ResumeLayout(true); }
            }
        }
        finally
        {
            panel.ResumeLayout(true);
            ajustandoTarjetas = false;
        }
    }

    private async Task Verificar()
    {
        if (comprobando) return;
        comprobando = true;
        try
        {
            if (tienda.Demostracion) { estado.Text = $"{tienda.Destino} · Demostración activa"; return; }
            if (tienda is null || configurandoConexion) return;
            if (conexionInteractiva && !ConexionAzure.Configurada())
            {
                servicioDisponible = false;
                estado.Text = "Azure SQL · Configura una cuenta en Conexión SQL";
                return;
            }
            if (!servicioDisponible) estado.Text = "Comprobando acceso SQL…";
            try
            {
                await tienda.Catalogo();
                RegistrarCatalogoDisponible();
                await ActualizarContacto();
            }
            catch (ReglaException error) { RegistrarFalloCatalogo(error.Message); }
            catch (Exception error)
            {
                Diagnostico.RegistrarError("Verificar menú SQL", error);
                RegistrarFalloCatalogo("Error al comprobar el catálogo. Pulsa para reintentar.");
            }
        }
        finally { comprobando = false; }
    }

    private void RegistrarCatalogoDisponible()
    {
        servicioDisponible = true;
        if (!IsDisposed) estado.Text = tienda.SqlLocal ? "LocalDB · Catálogo disponible" : "Azure SQL · Catálogo disponible";
    }

    private void RegistrarFalloCatalogo(string mensaje)
    {
        servicioDisponible = false;
        if (!IsDisposed) estado.Text = mensaje;
    }

    private async Task MostrarMenu()
    {
        MostrarVista(vistaMenu);
        vistaMenu.carga.Text = "Cargando el menú…";
        List<Articulo> menu;
        try { menu = await tienda.Catalogo(incluirAgotados: true); }
        catch (ReglaException error)
        {
            vistaMenu.carga.Text = "No se pudo actualizar el catálogo. Pulsa Menú para reintentar.";
            RegistrarFalloCatalogo(error.Message);
            throw;
        }
        if (!tienda.Demostracion) RegistrarCatalogoDisponible();

        catalogo = menu.OrderBy(x => PrioridadCategoria(x.Categoria)).ThenBy(x => x.Producto.Nombre).ToList();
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

    private static int PrioridadCategoria(string categoria) => categoria switch
    {
        "Hamburguesas" => 0,
        "Pepitos" => 1,
        "Perros calientes" => 2,
        "Salchipapas" => 3,
        "Combos" => 4,
        "Bebidas" => 5,
        "Adicionales" => 6,
        _ => 7
    };

    private void AlFiltrarProductos(object? sender, EventArgs e) => MostrarProductos();

    private void MostrarProductos()
    {
        if (vistaMenu.categoria.SelectedIndex < 0) return;
        vistaMenu.tarjetas.SuspendLayout();
        try
        {
            Tema.Vaciar(vistaMenu.tarjetas);
            foreach (var item in catalogo.Where(x => (vistaMenu.verNoDisponibles.Checked || x.Producto.Stock > 0)
                && (vistaMenu.categoria.SelectedIndex == 0 || x.Categoria == (string?)vistaMenu.categoria.SelectedItem)
                && (x.Producto.Nombre.Contains(vistaMenu.busqueda.Text, StringComparison.CurrentCultureIgnoreCase) ||
                    x.Producto.Codigo.Contains(vistaMenu.busqueda.Text, StringComparison.OrdinalIgnoreCase)))
                .OrderBy(x => x.Producto.Stock > 0 ? 0 : 1))
            {
                var p = item.Producto;
                bool disponible = p.Stock > 0;
                var tarjeta = new FlowLayoutPanel
                {
                    Width = 270, Height = 400, Margin = new Padding(0, 0, 12, 12), Padding = new Padding(12),
                    AutoSize = false,
                    FlowDirection = FlowDirection.TopDown, WrapContents = false,
                    BackColor = disponible ? Color.White : Color.FromArgb(244, 240, 234)
                };
                var visual = VisualProducto(p, item.Categoria);
                visual.Height = 118;
                tarjeta.Controls.Add(visual);
                tarjeta.Controls.Add(new Label { Name = "categoriaProducto", Text = item.Categoria.ToUpperInvariant(), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(6, 0, 6, 0),
                    ForeColor = disponible ? Tema.Carbon : Tema.Secundario, BackColor = disponible ? Tema.Amarillo : Tema.GrisClaro, Width = 232, Height = 22 });
                tarjeta.Controls.Add(new Label { Name = "nombreProducto", Text = p.Nombre, Font = Tema.Subtitulo, Width = 232, Height = 48, UseMnemonic = false,
                    ForeColor = disponible ? Tema.Carbon : Tema.Secundario });
                tarjeta.Controls.Add(new Label { Name = "descripcionProducto", Text = p.Descripcion, Width = 232, Height = 54, UseMnemonic = false, ForeColor = Tema.Secundario });
                var precio = new Label { Name = "precioProducto", Text = $"${item.PrecioFinal:F2}", Font = Tema.Precio, Height = 36, Width = 232,
                    ForeColor = disponible ? Tema.Carbon : Tema.Secundario, Margin = new Padding(3, 2, 3, 2) };
                tarjeta.Controls.Add(precio);
                tarjeta.Controls.Add(new Label
                {
                    Name = "disponibilidadProducto",
                    Text = !disponible ? "Agotado · No disponible" : item.DescuentoUnitario > 0 ? $"Promoción · Antes ${p.Precio:F2}" : "Disponible para pedir",
                    Width = 232, Height = 20,
                    ForeColor = !disponible ? Tema.Rojo : Tema.Secundario,
                    Font = !disponible ? new Font(Tema.Fuente, FontStyle.Bold) : Tema.Fuente,
                    Margin = new Padding(3, 0, 3, 2)
                });
                var agregar = Tema.Boton(disponible ? "Agregar al carrito" : "No disponible", () =>
                {
                    if (p.Stock <= 0) { Aviso("Este producto está agotado."); return; }
                    if (intentoPendiente) { Aviso("Reintenta la confirmación pendiente desde el carrito."); return; }
                    var cantidad = carrito.GetValueOrDefault(p.Id).Cantidad;
                    if (cantidad >= p.Stock) { Aviso("Alcanzaste el stock disponible."); return; }
                    carrito[p.Id] = (item, cantidad + 1);
                    ActualizarResumen();
                });
                agregar.Enabled = disponible;
                if (!disponible)
                {
                    agregar.BackColor = Tema.GrisClaro;
                    agregar.ForeColor = Tema.Secundario;
                }
                agregar.AutoSize = false;
                agregar.Height = 44;
                agregar.AccessibleName = (disponible ? "Agregar " : "No disponible ") + p.Nombre;
                tarjeta.Controls.Add(agregar);
                Tema.Estilizar(tarjeta);
                vistaMenu.tarjetas.Controls.Add(tarjeta);
            }
            if (vistaMenu.tarjetas.Controls.Count == 0) vistaMenu.tarjetas.Controls.Add(Tema.Texto(
                catalogo.Count == 0 ? "No hay productos disponibles en este momento." : "No hay productos disponibles que coincidan con la búsqueda."));
        }
        finally { vistaMenu.tarjetas.ResumeLayout(false); }
        AjustarTarjetas();
    }

    private static Control VisualProducto(Producto producto, string categoria)
    {
        if (!string.IsNullOrEmpty(producto.Imagen) && Producto.NombreImagenValido(producto.Imagen))
        {
            string archivo = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BurdaBite", "Imagenes", producto.Imagen);
            if (!File.Exists(archivo)) archivo = Path.Combine(AppContext.BaseDirectory, "Recursos", "Productos", producto.Imagen);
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

    private void AgregarAlCarrito(Articulo item)
    {
        if (intentoPendiente) { Aviso("Reintenta la confirmación pendiente desde el carrito."); return; }
        var producto = item.Producto;
        var cantidad = carrito.GetValueOrDefault(producto.Id).Cantidad;
        if (cantidad >= producto.Stock) { Aviso("Alcanzaste el stock disponible."); return; }
        carrito[producto.Id] = (item, cantidad + 1);
        ActualizarResumen();
    }

    private void ActualizarResumen()
    {
        int unidades = carrito.Values.Sum(x => x.Cantidad);
        if (unidades == 0) vistaMenu.resumenPedido.Text = "Elige un producto para empezar.";
        else
        {
            var lineas = carrito.Values.Take(4).Select(x => $"{x.Cantidad} × {x.Articulo.Producto.Nombre}").ToList();
            if (carrito.Count > 4) lineas.Add($"y {carrito.Count - 4} productos más…");
            decimal subtotal = carrito.Values.Sum(x => x.Articulo.Producto.Precio * x.Cantidad);
            decimal descuento = carrito.Values.Sum(x => x.Articulo.DescuentoUnitario * x.Cantidad);
            vistaMenu.resumenPedido.Text = string.Join("\n", lineas) +
                $"\n\nSubtotal: ${subtotal:F2}\nDescuentos: ${descuento:F2}\nTotal estimado: ${subtotal - descuento:F2}";
        }
        vistaMenu.continuar.Enabled = unidades > 0;
        botonCarrito.Text = unidades == 0 ? "Carrito" : $"Carrito ({unidades})";
        AjustarNavegacion();
    }

    private void Carrito()
    {
        ActualizarResumen();
        MostrarVista(vistaCarrito);
        Tema.Vaciar(vistaCarrito.lineasCarrito);
        vistaCarrito.resumenCarrito.Visible = carrito.Count > 0;
        vistaCarrito.vacioCarrito.Visible = carrito.Count == 0;
        vistaCarrito.volverMenu.Visible = carrito.Count == 0;
        vistaCarrito.Ajustar();
        if (carrito.Count == 0) return;
        foreach (var (id, (articulo, cantidad)) in carrito)
        {
            var fila = Tema.Fila();
            fila.Name = "filaCarrito";
            fila.WrapContents = false;
            fila.Padding = new Padding(8);
            fila.BackColor = Color.White;
            fila.MinimumSize = new Size(265, 0);
            var miniatura = VisualProducto(articulo.Producto, articulo.Categoria);
            miniatura.Size = new Size(80, 64);
            miniatura.Margin = new Padding(0, 0, 10, 0);
            fila.Controls.Add(miniatura);
            var resumen = Tema.Fila(true);
            resumen.Name = "resumenLinea";
            fila.Controls.Add(resumen);
            resumen.Controls.Add(new Label
            {
                Text = articulo.Producto.Nombre, AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold), Margin = new Padding(0, 0, 0, 2)
            });
            resumen.Controls.Add(new Label
            {
                Text = $"Precio: ${articulo.Producto.Precio:F2}   ·   Cantidad: {cantidad}\n" +
                    $"Descuento: ${articulo.DescuentoUnitario * cantidad:F2}   ·   Subtotal: ${articulo.PrecioFinal * cantidad:F2}",
                AutoSize = true, ForeColor = Tema.Secundario, Margin = new Padding(0, 0, 0, 5)
            });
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
            resumen.Controls.Add(acciones);
            Tema.Estilizar(fila);
            vistaCarrito.lineasCarrito.Controls.Add(fila);
        }
        var subtotal = carrito.Values.Sum(x => x.Articulo.Producto.Precio * x.Cantidad);
        var descuento = carrito.Values.Sum(x => x.Articulo.DescuentoUnitario * x.Cantidad);
        vistaCarrito.Ajustar();
        vistaCarrito.subtotales.Text = $"Subtotal ${subtotal:F2}\nDescuentos ${descuento:F2}";
        vistaCarrito.totalCarrito.Text = $"Total ${subtotal - descuento:F2}";
        if (vistaCarrito.modo.Items.Count == 0) vistaCarrito.modo.Items.AddRange(Tienda.Modalidades.Cast<object>().ToArray());
        vistaCarrito.modo.SelectedItem = modalidad;
        vistaCarrito.modo.Enabled = vistaCarrito.metodoPago.Enabled = !intentoPendiente;
        string nombreCliente = vistaCarrito.cliente.Text;
        clientesPedido = tienda.ClientesPedido();
        vistaCarrito.cliente.Items.Clear();
        vistaCarrito.cliente.Items.Add("Consumidor final");
        vistaCarrito.cliente.Items.AddRange(clientesPedido.Select(c => c.Nombre).Distinct().Cast<object>().ToArray());
        vistaCarrito.cliente.Text = string.IsNullOrWhiteSpace(nombreCliente) ? "Consumidor final" : nombreCliente;
        vistaCarrito.cliente.Enabled = vistaCarrito.telefono.Enabled = vistaCarrito.direccion.Enabled = !intentoPendiente;
        ActualizarEntrega();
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
        ActualizarEntrega();
    }

    private void ActualizarEntrega()
    {
        vistaCarrito.etiquetaDireccion.Visible = vistaCarrito.direccion.Visible = modalidad == "Delivery";
    }

    private void AlCambiarNotas(object? sender, EventArgs e) => observaciones = vistaCarrito.notas.Text;

    private void AlVaciar(object? sender, EventArgs e)
    {
        if (MessageBox.Show(this, "¿Vaciar todos los productos?", Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        carrito.Clear();
        Carrito();
    }

    private void AlConfirmar(object? sender, EventArgs e)
    {
        if (carrito.Count == 0) return;
        string? metodoPago = vistaCarrito.metodoPago.SelectedItem as string;
        var cliente = new DatosClientePedido(vistaCarrito.cliente.Text.Trim().Equals("Consumidor final", StringComparison.OrdinalIgnoreCase)
            ? "" : vistaCarrito.cliente.Text, vistaCarrito.telefono.Text, vistaCarrito.direccion.Text);
        Control[] campos = [vistaCarrito.modo, vistaCarrito.metodoPago, vistaCarrito.cliente, vistaCarrito.telefono,
            vistaCarrito.direccion, vistaCarrito.notas];
        foreach (var campo in campos) campo.BackColor = Color.White;
        try
        {
            tienda.ValidarPedido(vistaCarrito.modo.SelectedItem as string ?? "", observaciones, cliente, metodoPago);
        }
        catch (CampoPedidoException error)
        {
            var campo = campos[(int)error.Campo];
            campo.BackColor = Tema.Rosa;
            Aviso(error.Message);
            campo.Focus();
            return;
        }
        if (!intentoPendiente && MessageBox.Show(this, "¿Enviar el pedido al restaurante?", Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        Ejecutar(async () =>
        {
            Pedido resultado;
            try
            {
                resultado = await tienda.Pedir(solicitud, modalidad, observaciones,
                    carrito.Select(x => new CantidadProducto(x.Key, x.Value.Cantidad)), cliente, metodoPago);
            }
            catch (ConfirmacionInciertaException)
            {
                intentoPendiente = true;
                Carrito();
                throw;
            }
            carrito.Clear();
            ActualizarResumen();
            intentoPendiente = false;
            solicitud = Guid.NewGuid();
            observaciones = "";
            vistaCarrito.cliente.Text = "Consumidor final";
            vistaCarrito.telefono.Clear();
            vistaCarrito.direccion.Clear();
            vistaCarrito.metodoPago.SelectedIndex = -1;
            Seguimiento(resultado);
        });
    }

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
        pedidoConsultado = pedido;
        MostrarVista(vistaSeguimiento);
        actualizacionSeguimiento?.Stop();
        vistaSeguimiento.codigo.Text = pedido?.Token ?? "";
        vistaSeguimiento.tituloSeguimiento.Text = pedido is null ? "Sigue tu pedido" : $"Pedido #{pedido.Id} · Seguimiento privado";
        string metodo = pedido is null ? "" : string.IsNullOrWhiteSpace(pedido.MetodoPagoElegido)
            ? pedido.Pagos.LastOrDefault()?.Metodo ?? "No indicado" : pedido.MetodoPagoElegido;
        string pago = pedido is null ? "" : pedido.Pagos.Length == 0 ? "Sin pagos registrados"
            : pedido.Cobrado >= pedido.Total && pedido.Total > 0 ? "Confirmado"
            : string.Join(", ", pedido.Pagos.Select(p => p.Estado).Distinct());
        vistaSeguimiento.totalSeguimiento.Text = pedido is null ? "" :
            $"Fecha: {FechaPanama.Local(pedido.Fecha):dd/MM/yyyy HH:mm}   ·   Modalidad: {pedido.Modalidad}\n" +
            $"Método de pago: {metodo}   ·   Estado del pago: {pago}\nTotal del pedido: ${pedido.Total:F2}";
        vistaSeguimiento.totalSeguimiento.Visible = pedido is not null;
        vistaSeguimiento.resumenProductos.Text = pedido is null ? "" : "Productos del pedido\n" + string.Join("\n",
            pedido.Lineas.Select(l => $"{l.Cantidad} × {l.Producto}   ·   ${l.Subtotal - l.Descuento:F2}"));
        vistaSeguimiento.resumenProductos.Visible = pedido is not null && pedido.Lineas.Length > 0;
        foreach (var boton in new[] { vistaSeguimiento.actualizar, vistaSeguimiento.copiarCodigo,
            vistaSeguimiento.comprobante, vistaSeguimiento.imprimirComprobante, vistaSeguimiento.guardarPdf })
            boton.Enabled = pedido is not null;
        vistaSeguimiento.resultado.Text = "";
        vistaSeguimiento.resultado.Visible = false;
        vistaSeguimiento.estadosSeguimiento.Visible = false;
        Tema.Vaciar(vistaSeguimiento.estadosSeguimiento);
        if (pedido is not null)
        {
            MostrarSeguimiento(new Entidades.Seguimiento(pedido.Id, pedido.Estado));
            actualizacionSeguimiento?.Start();
        }
        vistaSeguimiento.Ajustar();
    }

    private void AlConsultar(object? sender, EventArgs e) => Ejecutar(async () =>
    {
        pedidoConsultado = null;
        actualizacionSeguimiento?.Stop();
        vistaSeguimiento.totalSeguimiento.Visible = false;
        vistaSeguimiento.resumenProductos.Visible = false;
        vistaSeguimiento.resultado.Visible = false;
        vistaSeguimiento.estadosSeguimiento.Visible = false;
        foreach (var boton in new[] { vistaSeguimiento.actualizar, vistaSeguimiento.copiarCodigo,
            vistaSeguimiento.comprobante, vistaSeguimiento.imprimirComprobante, vistaSeguimiento.guardarPdf })
            boton.Enabled = false;
        vistaSeguimiento.tituloSeguimiento.Text = "Sigue tu pedido";
        Seguimiento(await tienda.Comprobante(vistaSeguimiento.codigo.Text));
    });

    private void MostrarSeguimiento(Entidades.Seguimiento? dato)
    {
        Tema.Vaciar(vistaSeguimiento.estadosSeguimiento);
        vistaSeguimiento.resultado.Text = dato is null
            ? "No encontramos un pedido con ese código. Revísalo e inténtalo nuevamente."
            : $"Pedido #{dato.Id}   ·   Estado actual: {dato.Estado}";
        vistaSeguimiento.resultado.Visible = true;
        vistaSeguimiento.estadosSeguimiento.Visible = dato is not null;
        if (dato is null) return;

        if (dato.Estado == "Cancelado")
        {
            vistaSeguimiento.estadosSeguimiento.Controls.Add(TarjetaEstado("Pedido cancelado", "Consulta al restaurante si necesitas ayuda.", Tema.Rojo, true));
        }
        else
        {
            int actual = Math.Max(0, Tienda.Estados.ToList().IndexOf(dato.Estado));
            for (int i = 0; i < Tienda.Estados.Count; i++)
            {
                bool completado = i < actual;
                bool seleccionado = i == actual;
                var color = seleccionado ? Tema.Amarillo : completado ? Color.FromArgb(220, 252, 231) : Tema.GrisClaro;
                string detalle = seleccionado ? "Estado actual" : completado ? "Completado" : "Pendiente";
                vistaSeguimiento.estadosSeguimiento.Controls.Add(TarjetaEstado(Tienda.Estados[i], detalle, color, seleccionado));
            }
        }
        vistaSeguimiento.Ajustar();
    }

    private static Panel TarjetaEstado(string titulo, string detalle, Color fondo, bool actual)
    {
        var tarjeta = new Panel
        {
            Width = 150, Height = 62, BackColor = fondo, Margin = new Padding(0, 0, 10, 10),
            Padding = new Padding(12, 10, 8, 6), AccessibleName = $"{titulo}. {detalle}"
        };
        tarjeta.Controls.Add(new Label
        {
            Text = detalle, Dock = DockStyle.Bottom, Height = 22, ForeColor = Tema.Secundario,
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold)
        });
        tarjeta.Controls.Add(new Label
        {
            Text = titulo, Dock = DockStyle.Top, Height = 28, ForeColor = Tema.Carbon,
            Font = new Font("Segoe UI", 10, FontStyle.Bold), AutoEllipsis = true
        });
        if (actual) tarjeta.Paint += (_, e) =>
        {
            using var borde = new Pen(Tema.Naranja, 3);
            e.Graphics.DrawRectangle(borde, 1, 1, tarjeta.Width - 3, tarjeta.Height - 3);
        };
        return tarjeta;
    }

    private async Task Administrar()
    {
        if (conexionInteractiva && !ConexionAzure.Configurada(true) && !CambiarConexion(true)) return;
        administracion ??= tienda.AbrirAdministracion();
        var inicial = await Task.Run(administracion.RequiereConfiguracion);
        using var login = new FormularioAcceso(administracion, inicial);
        if (login.ShowDialog(this) != DialogResult.OK)
        {
            if (conexionInteractiva && login.CambiarCuentaSql) CambiarConexion(true);
            return;
        }
        try { using var panel = new FormularioAdministracion(administracion); panel.ShowDialog(this); }
        finally { administracion.Salir(); }
        await ActualizarContacto();
        if (vistaMenu.Visible) await MostrarMenu();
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
    private void Aviso(string mensaje) => MessageBox.Show(this, mensaje, "BURDABITES", MessageBoxButtons.OK, MessageBoxIcon.Information);
    private async void Ejecutar(Func<Task> accion)
    {
        if (!Enabled) return;
        Enabled = false;
        try { await accion(); }
        catch (ReglaException e)
        {
            Aviso(e.Message);
        }
        catch (Exception error)
        {
            BurdaBite.Negocio.Diagnostico.RegistrarError("FormularioPrincipal.Ejecutar", error);
            Aviso("No se pudo completar la operación. Vuelve a intentarlo o consulta al restaurante.");
        }
        finally { if (!IsDisposed) Enabled = true; }
    }
}
