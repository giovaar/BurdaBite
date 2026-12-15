using BurdaBite.Controles;
using BurdaBite.Entidades;
using BurdaBite.Negocio;

namespace BurdaBite.Formularios.Administracion;

public sealed partial class FormularioAdministracion : Form
{
    private readonly Negocio.Administracion admin = null!;
    private bool refrescandoCocina;
    private (Button Boton, string Texto)[] secciones = [];
    private bool? contraccionManual;
    private int demoraMinutos = 30;

    public FormularioAdministracion()
    {
        InitializeComponent();
        secciones = lateral.Controls.OfType<Button>().Select(b => (b, b.Text)).ToArray();
        foreach (var (boton, texto) in secciones.Append((botonSalir, botonSalir.Text)))
        {
            boton.AccessibleName = texto;
            boton.Paint += Ilustraciones.IconoNavegacion;
            Tema.Navegacion(boton, false);
        }
        Tema.Navegacion(contraer, false);
        Resize += (_, _) => AjustarNavegacion();
        marca.Padding = new Padding(42, 0, 0, 0);
        marca.Paint += (_, e) => Ilustraciones.DibujarMarca(e.Graphics, new Rectangle(4, 0, 32, 32), fondoOscuro: true);
        Load += (_, _) => { Tema.Aplicar(this); AjustarNavegacion(); };
    }

    private void AlContraer(object? sender, EventArgs e)
    {
        contraccionManual = !(contraccionManual ?? (ClientSize.Width * 96 / DeviceDpi < 980));
        AjustarNavegacion();
    }

    private void AjustarNavegacion()
    {
        bool compacto = contraccionManual ?? (ClientSize.Width * 96 / DeviceDpi < 980);
        int ancho = (compacto ? 58 : 220) * DeviceDpi / 96;
        if (marcoLateral.Width == ancho && secciones[0].Boton.Text.Length == (compacto ? 0 : secciones[0].Texto.Length)) return;
        marcoLateral.SuspendLayout();
        try
        {
            marcoLateral.Width = ancho;
            contraer.Text = compacto ? "≡" : "≡   Navegación";
            botonSalir.Text = compacto ? "" : "Cerrar sesión";
            marca.Visible = !compacto;
            foreach (var etiqueta in lateral.Controls.OfType<Label>().Where(l => l != marca)) etiqueta.Visible = !compacto;
            foreach (var (boton, texto) in secciones)
            {
                boton.Text = compacto ? "" : texto;
                boton.Width = (compacto ? 30 : 170) * DeviceDpi / 96;
                boton.MinimumSize = Size.Empty;
            }
        }
        finally { marcoLateral.ResumeLayout(true); }
    }

    internal FormularioAdministracion(Negocio.Administracion admin) : this()
    {
        this.admin = admin;
        pie.Text = $"  {admin.Destino} · {(admin.Demostracion ? "Demostración activa" : "Sesión iniciada")}";
        var conexion = new System.Windows.Forms.Timer(components!) { Interval = 60000 };
        conexion.Tick += async (_, _) => await VerificarConexion();
        Shown += async (_, _) => { await VerificarConexion(); if (!IsDisposed) conexion.Start(); };
        try { AplicarConfiguracion(); }
        catch (ReglaException error) { Diagnostico.RegistrarError("Configuración de cocina", error); }
    }

    private async Task VerificarConexion()
    {
        var resultado = await admin.ProbarConexion();
        if (IsDisposed) return;
        string estado = admin.Demostracion ? "Demostración activa"
            : resultado.Contains("Contratos inspeccionados compatibles.", StringComparison.Ordinal) ? "Conectado"
            : resultado.StartsWith("Conexión disponible", StringComparison.Ordinal) ? "Contrato SQL incompleto" : "Conexión no disponible";
        pie.Text = $"  {admin.Destino} · {estado}";
    }

    private void AplicarConfiguracion()
    {
        var valor = admin.Configuracion();
        cocina.Interval = valor.ActualizacionCocinaSegundos * 1000;
        demoraMinutos = valor.DemoraMinutos;
    }

    private async void AlActualizarCocina(object? sender, EventArgs e) => await RefrescarCocina();
    private void AlMostrar(object? sender, EventArgs e) => Seguro(Dashboard);

    private void AlDashboard(object? sender, EventArgs e) => Seguro(Dashboard);
    private void AlPedidos(object? sender, EventArgs e) => Seguro(Pedidos);
    private void AlCocina(object? sender, EventArgs e) => Seguro(Cocina);
    private void AlProductos(object? sender, EventArgs e) => Seguro(Productos);
    private void AlCategorias(object? sender, EventArgs e) => Seguro(Categorias);
    private void AlInventario(object? sender, EventArgs e) => Seguro(Inventario);
    private void AlClientes(object? sender, EventArgs e) => Seguro(Clientes);
    private void AlPagos(object? sender, EventArgs e) => Seguro(Pagos);
    private void AlPromociones(object? sender, EventArgs e) => Seguro(Promociones);
    private void AlMetas(object? sender, EventArgs e) => Seguro(Metas);
    private void AlEstadisticas(object? sender, EventArgs e) => Seguro(() => Informes(true));
    private void AlInformes(object? sender, EventArgs e) => Seguro(() => Informes(false));
    private void AlAlertas(object? sender, EventArgs e) => Seguro(Alertas);
    private void AlConfiguracion(object? sender, EventArgs e) => Seguro(Configuracion);
    private void AlSalir(object? sender, EventArgs e) => Seguro(Close);

    private void Encabezado(string titulo)
    {
        cocina.Stop();
        tablero = null;
        encabezado.Text = titulo;
        var activo = secciones.FirstOrDefault(b => titulo.StartsWith(b.Texto, StringComparison.Ordinal)).Boton;
        foreach (var boton in lateral.Controls.OfType<Button>())
        {
            Tema.Navegacion(boton, boton == activo);
        }
        Tema.Vaciar(contenido);
    }

    private void Mostrar(Control cuerpo)
    {
        Tema.Estilizar(cuerpo);
        cuerpo.Dock = DockStyle.Fill;
        contenido.Controls.Add(cuerpo);

    }

    private void Seguro(Action accion)
    {
        try { accion(); }
        catch (ReglaException e)
        {
            string mensaje = e.Message;
            MessageBox.Show(this, mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception error)
        {
            BurdaBite.Negocio.Diagnostico.RegistrarError("Administracion.Seguro", error);
            MessageBox.Show(this,
                $"No se pudo completar la operación. Los detalles se guardaron en:\n{BurdaBite.Negocio.Diagnostico.RutaLog}",
                Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void Accion(Control barra, string texto, Action accion) => barra.Controls.Add(Tema.Boton(texto, () => Seguro(accion)));

    private DataGridView Lista<T>(string titulo, T[] filas, string? busqueda, Action<T?> editar,
        Func<T, bool> activo, Action<T, bool> cambiarEstado, Action recargar,
        Action? extra = null, string? textoExtra = null, Action<VistaRegistros>? preparar = null,
        Func<T, VistaRegistros, bool>? filtro = null) where T : class
    {
        Encabezado(titulo);
        var vista = new VistaRegistros();
        var tabla = vista.tabla;
        vista.Nuevo += (_, _) => Seguro(() => editar(null));
        vista.Editar += (_, _) => Seguro(() => editar(Elegido<T>(tabla)));
        vista.Estado += (_, _) => Seguro(() =>
        {
            var registro = Elegido<T>(tabla);
            bool activar = !activo(registro);
            string accion = activar ? "reactivar" : "desactivar";
            string pregunta = registro is Producto producto
                ? activar ? $"¿Reactivar «{producto.Nombre}»? Estará disponible si tiene existencias y su categoría está activa."
                    : $"¿Retirar «{producto.Nombre}» del catálogo? Se conservarán el producto y sus pedidos. Podrás reactivarlo después."
                : $"¿Deseas {accion} el registro seleccionado?";
            if (MessageBox.Show(this, pregunta, Text, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            cambiarEstado(registro, activar);
            MessageBox.Show(this, "Estado guardado.", Text);
            recargar();
        });
        vista.botonextra.Visible = extra is not null;
        if (extra is not null)
        {
            vista.botonextra.Text = textoExtra;
            vista.Extra += (_, _) => Seguro(extra);
        }
        vista.entrada.Visible = busqueda is not null;
        vista.entrada.PlaceholderText = busqueda ?? "";
        void Filtrar() => tabla.DataSource = filas.Where(x => (filtro?.Invoke(x, vista) ?? activo(x) != vista.desactivados.Checked) &&
            x.ToString()!.Contains(vista.entrada.Text.Trim(), StringComparison.CurrentCultureIgnoreCase)).ToArray();
        vista.desactivados.CheckedChanged += (_, _) => Filtrar();
        vista.entrada.TextChanged += (_, _) => Filtrar();
        preparar?.Invoke(vista);
        vista.categoria.SelectedIndexChanged += (_, _) => Filtrar();
        vista.disponibilidad.SelectedIndexChanged += (_, _) => Filtrar();
        Filtrar();
        Mostrar(vista);
        return tabla;
    }

    private static T Elegido<T>(DataGridView tabla) where T : class => tabla.CurrentRow?.DataBoundItem as T ??
        throw new ReglaException("Selecciona un registro.");

    private static void CargarOpciones(ComboBox combo, IEnumerable<string> opciones, string? seleccion = null)
    {
        combo.Items.AddRange(opciones.Cast<object>().ToArray());
        if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        if (seleccion is not null) combo.SelectedItem = seleccion;
    }

    private static string Valor(ComboBox combo) => combo.SelectedItem as string ?? throw new ReglaException("Selecciona una opción.");

    private void Categorias()
    {
        Lista<Categoria>("Categorías", admin.Categorias(), "Buscar", actual =>
        {
            var campos = new CamposCategoria();
            using var e = new FormularioEditor("Categoría", campos);
            var nombre = campos.nombre;
            nombre.Text = actual?.Nombre ?? "";
            var descripcion = campos.descripcion;
            descripcion.Text = actual?.Descripcion ?? "";
            var activo = actual?.Activo ?? true;
            if (e.Abrir(this, () => admin.Guardar(new Categoria(actual?.Id ?? 0, nombre.Text.Trim(), descripcion.Text.Trim(), activo)))) Categorias();
        }, x => x.Activo, (x, activo) => admin.Guardar(x with { Activo = activo }), Categorias);
    }

    private void Productos()
    {
        var productos = admin.Productos();
        var categorias = admin.Categorias();
        Lista<Producto>("Productos", productos, "Buscar", actual =>
        {
            if (categorias.Length == 0) throw new ReglaException("Registra primero una categoría.");
            var campos = new CamposProducto();
            using var e = new FormularioEditor("Producto", campos);
            var codigo = campos.codigo;
            codigo.Text = actual?.Codigo ?? "";
            var nombre = campos.nombre;
            nombre.Text = actual?.Nombre ?? "";
            var categoria = campos.categoria;
            CargarOpciones(categoria, categorias.Select(c => c.Nombre), categorias.FirstOrDefault(c => c.Id == actual?.IdCategoria)?.Nombre);
            var descripcion = campos.descripcion;
            descripcion.Text = actual?.Descripcion ?? "";
            var precio = campos.precio;
            precio.Value = actual?.Precio ?? 0;
            var minimo = campos.minimo;
            minimo.Value = actual?.StockMinimo ?? 5;
            var activo = actual?.Activo ?? true;
            campos.imagen.Text = actual?.Imagen ?? "";
            if (e.Abrir(this, () => admin.Guardar(new Producto(actual?.Id ?? 0, categorias[categoria.SelectedIndex].Id,
                codigo.Text.Trim(), nombre.Text.Trim(), descripcion.Text.Trim(), precio.Value, 0, (int)minimo.Value, activo, campos.imagen.Text.Trim())))) Productos();
        }, p => p.Activo, (p, activo) => admin.Guardar(p with { Activo = activo }), Productos, ImportarCsv, "Importar CSV", vista =>
        {
            vista.desactivados.Visible = false;
            vista.disponibilidad.Visible = true;
            CargarOpciones(vista.disponibilidad, ["Todos los productos", "Disponibles", "Agotados", "Deshabilitados"], "Disponibles");
            vista.categoria.Visible = true;
            CargarOpciones(vista.categoria, ["Todas las categorías", .. categorias.Select(c => c.Nombre)]);
            vista.reponer.Visible = true;
            vista.reponer.Click += (_, _) => Seguro(() => RegistrarMovimiento(Elegido<Producto>(vista.tabla), Productos));
            vista.tabla.SelectionChanged += (_, _) => vista.botonestado.Text =
                vista.tabla.CurrentRow?.DataBoundItem is Producto { Activo: false } ? "Reactivar producto" : "Retirar del catálogo";
        }, (p, vista) =>
            (vista.categoria.SelectedIndex <= 0 || p.IdCategoria == categorias[vista.categoria.SelectedIndex - 1].Id) &&
            (Valor(vista.disponibilidad) switch
            {
                "Disponibles" => p.Activo && p.Stock > 0 && categorias.Any(c => c.Id == p.IdCategoria && c.Activo),
                "Agotados" => p.Stock == 0,
                "Deshabilitados" => !p.Activo,
                _ => true
            }));
    }

    private void Clientes()
    {
        Lista<Cliente>("Clientes", admin.Clientes(), "Buscar", actual =>
        {
            var campos = new CamposCliente();
            using var e = new FormularioEditor("Cliente", campos);
            var nombre = campos.nombre;
            nombre.Text = actual?.Nombre ?? "";
            var telefono = campos.telefono;
            telefono.Text = actual?.Telefono ?? "";
            var correo = campos.correo;
            correo.Text = actual?.Correo ?? "";
            var activo = actual?.Activo ?? true;
            if (e.Abrir(this, () => admin.Guardar(new Cliente(actual?.Id ?? 0, nombre.Text.Trim(), telefono.Text.Trim(),
                correo.Text.Trim(), activo)))) Clientes();
        }, x => x.Activo, (x, activo) => admin.Guardar(x with { Activo = activo }), Clientes);

    }

    private void Inventario()
    {
        Encabezado("Inventario");
        var vista = new VistaInventario();
        vista.productos.DataSource = admin.Productos();
        vista.historial.DataSource = admin.Movimientos();
        vista.insumos.Visible = !admin.Demostracion;
        vista.insumos.Click += (_, _) => Seguro(Insumos);
        vista.Registrar += (_, _) => Seguro(() => RegistrarMovimiento(Elegido<Producto>(vista.productos), Inventario));
        Mostrar(vista);
    }

    private void RegistrarMovimiento(Producto p, Action recargar)
    {
        var campos = new CamposMovimiento();
        using var e = new FormularioEditor($"Inventario · {p.Nombre}", campos);
        var tipo = campos.tipo;
        CargarOpciones(tipo, ["Entrada", "Salida", "Ajuste", "Devolución"]);
        var cantidad = campos.cantidad;
        cantidad.Value = 1;
        tipo.SelectedIndexChanged += (_, _) =>
        {
            bool ajuste = Valor(tipo) == "Ajuste";
            campos.etiquetaCantidad.Text = ajuste ? "Existencia final" : "Cantidad";
            cantidad.Minimum = ajuste ? 0 : 1;
            if (ajuste) cantidad.Value = p.Stock;
        };
        var motivo = campos.motivo;
        if (e.Abrir(this, () => admin.Inventario(p.Id, Valor(tipo) == "Devolución" ? "Devolucion" : Valor(tipo), (int)cantidad.Value, motivo.Text.Trim()))) recargar();
    }

    private void Promociones()
    {
        var productos = admin.Productos();
        var promociones = admin.Promociones().Select(p => p with
        {
            ProductoNombre = productos.FirstOrDefault(x => x.Id == p.IdProducto)?.Nombre ?? $"Producto #{p.IdProducto}"
        }).ToArray();
        Lista<Promocion>("Promociones", promociones, null, actual =>
        {
            if (productos.Length == 0) throw new ReglaException("Registra primero un producto.");
            var campos = new CamposPromocion();
            using var e = new FormularioEditor("Promoción", campos);
            var etiqueta = campos.etiqueta;
            etiqueta.Text = actual?.Nombre ?? "";
            var producto = campos.producto;
            CargarOpciones(producto, productos.Select(p => p.Codigo + " · " + p.Nombre), productos.FirstOrDefault(p => p.Id == actual?.IdProducto) is { } seleccionado ? seleccionado.Codigo + " · " + seleccionado.Nombre : null);
            var porcentaje = campos.porcentaje;
            porcentaje.Value = actual?.Porcentaje ?? 10;
            var inicio = campos.inicio;
            inicio.Value = actual is null ? FechaPanama.Local(DateTime.UtcNow) : FechaPanama.Local(actual.Inicio);
            var fin = campos.fin;
            fin.Value = actual is null ? FechaPanama.Hoy.AddDays(7) : FechaPanama.Local(actual.Fin);
            var activo = actual?.Activo ?? true;
            if (e.Abrir(this, () => admin.Guardar(new Promocion(actual?.Id ?? 0, productos[producto.SelectedIndex].Id,
                etiqueta.Text.Trim(), porcentaje.Value, inicio.Value.AddHours(5), fin.Value.AddHours(5), activo)))) Promociones();
        }, x => x.Activo, (x, activo) => admin.Guardar(x with { Activo = activo }), Promociones, preparar: vista =>
        {
            vista.tabla.DataBindingComplete += (_, _) =>
            {
                foreach (DataGridViewColumn columna in vista.tabla.Columns)
                {
                    bool tecnica = columna.DataPropertyName is "IdProducto" or "Inicio" or "Fin";
                    columna.Visible = !tecnica;
                    if (columna.DataPropertyName == "ProductoNombre") columna.HeaderText = "Producto";
                    if (columna.DataPropertyName is "InicioPanama" or "FinPanama")
                    {
                        columna.HeaderText = columna.DataPropertyName == "InicioPanama" ? "Inicio (Panamá)" : "Fin (Panamá)";
                        columna.ValueType = typeof(string);
                        columna.DefaultCellStyle.Format = "";
                    }
                }
                if (vista.tabla.Columns["Id"] is { } id) id.DisplayIndex = 0;
                if (vista.tabla.Columns["Nombre"] is { } nombre) nombre.DisplayIndex = 1;
                if (vista.tabla.Columns["ProductoNombre"] is { } productoColumna) productoColumna.DisplayIndex = 2;
                if (vista.tabla.Columns["Porcentaje"] is { } porcentajeColumna) porcentajeColumna.DisplayIndex = 3;
                if (vista.tabla.Columns["InicioPanama"] is { } inicioColumna) inicioColumna.DisplayIndex = 4;
                if (vista.tabla.Columns["FinPanama"] is { } finColumna) finColumna.DisplayIndex = 5;
                if (vista.tabla.Columns["Activo"] is { } activoColumna) activoColumna.DisplayIndex = 6;
            };
        });
    }

    private void Configuracion()
    {
        Encabezado("Configuración");
        var vista = new VistaConfiguracion();
        var ajustes = admin.Configuracion();
        vista.contacto.Text = "Contacto: " + (string.IsNullOrWhiteSpace(ajustes.Contacto) ? "Pendiente de configurar" : ajustes.Contacto);
        vista.entradaContacto.Text = ajustes.Contacto;
        vista.actualizacion.Value = ajustes.ActualizacionCocinaSegundos;
        vista.demora.Value = ajustes.DemoraMinutos;
        vista.guardar.Click += (_, _) => Seguro(() =>
        {
            admin.GuardarConfiguracion(new(vista.entradaContacto.Text, (int)vista.actualizacion.Value, (int)vista.demora.Value));
            AplicarConfiguracion();
            vista.contacto.Text = "Contacto: " + admin.Configuracion().Contacto;
            vista.intervalo.Text = $"Cocina: cada {cocina.Interval / 1000} segundos · Demora: {demoraMinutos} minutos.";
            MessageBox.Show(this, "Configuración guardada.", Text);
        });
        vista.origen.Text = admin.Destino;
        var probar = Tema.Boton("Probar conexión", async () =>
        {
            string resultado = await admin.ProbarConexion();
            if (!IsDisposed) MessageBox.Show(this, resultado, "Conexión administrativa");
        });
        probar.Dock = DockStyle.Bottom;
        vista.Controls.Add(probar);
        probar.BringToFront();
        vista.cargar.Visible = admin.Demostracion;
        vista.cargarClientes.Visible = admin.Demostracion;
        vista.cargarClientes.Click += (_, _) => Seguro(() =>
        {
            if (MessageBox.Show(this, "¿Agregar 10 clientes ficticios y sus 20 pedidos a la demostración local? Se añadirán existencias para esos pedidos.",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            admin.CargarClientesYPedidos();
            MessageBox.Show(this, "Clientes y 20 pedidos de demostración cargados. Puedes consultarlos en Clientes, Pedidos y Estadísticas.", Text);
        });
        vista.auditoria.Click += (_, _) => Seguro(() =>
        {
            var eventos = admin.Auditoria().Select(x => new { FechaPanama = FechaPanama.Local(x.Fecha), x.Operacion }).ToArray();
            Encabezado("Auditoría · " + admin.Origen);
            Mostrar(eventos.Length == 0 ? Tema.Texto("Todavía no hay operaciones registradas.") : Tema.Tabla(eventos));
        });
        vista.intervalo.Text = $"Cocina: cada {cocina.Interval / 1000} segundos · Demora: {demoraMinutos} minutos.";
        vista.Cargar += (_, _) => Seguro(() =>
        {
            if (MessageBox.Show(this, "¿Agregar registros ficticios a la demostración local?", Text, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            admin.CargarDatosAcademicos();
            MessageBox.Show(this, "El escenario comercial quedó completo: 200 pedidos en 90 días, sin duplicar registros previos.", Text);
        });
        Mostrar(vista);
    }
}
