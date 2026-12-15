namespace BurdaBite;

internal static class Tema
{
    internal static readonly Color Carbon = Color.FromArgb(20, 20, 20);
    internal static readonly Color Crema = Color.FromArgb(247, 243, 234);
    internal static readonly Color Amarillo = Color.FromArgb(212, 173, 54);
    internal static readonly Color Naranja = Color.FromArgb(229, 57, 53);
    internal static readonly Color GrisClaro = Color.FromArgb(229, 231, 235);
    internal static readonly Color Rojo = Color.FromArgb(229, 57, 53);
    internal static readonly Color Verde = Color.FromArgb(22, 163, 74);
    internal static readonly Color Secundario = Color.FromArgb(75, 85, 99);
    internal static readonly Color Rosa = Color.FromArgb(255, 229, 232);
    internal static readonly Font Precio = new("Segoe UI", 19, FontStyle.Bold);
    internal static readonly Font Fuente = new("Segoe UI", 10);
    internal static readonly Font Subtitulo = new("Segoe UI", 13, FontStyle.Bold);
    private static readonly Font Encabezado = new("Segoe UI", 24, FontStyle.Bold);
    private static readonly Font EncabezadoTabla = new("Segoe UI", 10, FontStyle.Bold);

    internal static Button Boton(string texto, Action? accion = null)
    {
        var boton = new Button
        {
            Text = texto, AutoSize = true, MinimumSize = new Size(45, 40), FlatStyle = FlatStyle.Flat,
            BackColor = Amarillo, ForeColor = Carbon, Cursor = Cursors.Hand, Padding = new Padding(12, 0, 12, 0),
            Margin = new Padding(4)
        };
        boton.FlatAppearance.BorderSize = 0;
        boton.GotFocus += EnfocarBoton;
        boton.LostFocus += DesenfocarBoton;
        if (accion is not null) boton.Click += (_, _) => accion();
        return boton;
    }

    internal static Label Texto(string texto) => new() { Text = texto, AutoSize = true, Margin = new Padding(3, 8, 8, 7) };
    internal static Label Titulo(string texto) => new() { Text = texto, AutoSize = true, Font = Encabezado, ForeColor = Carbon };
    internal static FlowLayoutPanel Fila(bool vertical = false) => new()
    {
        AutoSize = true, WrapContents = false, FlowDirection = vertical ? FlowDirection.TopDown : FlowDirection.LeftToRight
    };

    internal static void Aplicar(Control raiz)
    {
        if (raiz is null || raiz.Site?.DesignMode == true) return;
        Estilizar(raiz);
    }

    internal static void Estilizar(Control raiz)
    {
        raiz.BackColor = Paleta(raiz.BackColor);
        raiz.ForeColor = Paleta(raiz.ForeColor);
        if (raiz is DataGridView tabla) EstilizarTabla(tabla);
        else if (raiz is Button boton) EstilizarBoton(boton);
        else if (raiz is TextBox caja) EstilizarTextBox(caja);
        else if (raiz is ComboBox lista) EstilizarCombo(lista);
        else if (raiz is CheckBox casilla) casilla.ForeColor = Carbon;
        else if (raiz is GroupBox grupo) { grupo.ForeColor = Carbon; grupo.Font = Subtitulo; }
        else if (raiz is DateTimePicker calendario) { calendario.CalendarForeColor = Carbon; calendario.CalendarMonthBackground = Crema; }
        else if (raiz is NumericUpDown numero) { numero.BorderStyle = BorderStyle.FixedSingle; numero.BackColor = Color.White; numero.ForeColor = Carbon; }
        else if (raiz is TabControl pestanas) { pestanas.BackColor = Crema; pestanas.Padding = new Point(12, 6); }
        else if (raiz is TabPage pagina) { pagina.BackColor = Color.White; pagina.Padding = new Padding(8); }

        foreach (Control hijo in raiz.Controls) Estilizar(hijo);
    }

    private static void EstilizarBoton(Button boton)
    {
        if (boton.FlatStyle != FlatStyle.Flat) boton.FlatStyle = FlatStyle.Flat;
        boton.FlatAppearance.BorderSize = 0;
        if (boton.Cursor == Cursors.Default) boton.Cursor = Cursors.Hand;

        string nombre = boton.Name.ToLowerInvariant();
        string texto = boton.Text.ToLowerInvariant();
        bool peligro = boton.BackColor != Carbon
            && (Contiene(nombre, "cancelar", "vaciar", "abandonar", "eliminar", "anular")
            || Contiene(texto, "cancelar", "vaciar", "abandonar", "eliminar", "anular"));
        bool primario = !peligro && (Contiene(nombre, "confirmar", "entrar", "consultar", "continuar", "agregar", "guardar", "enviar", "registrar", "importar", "aceptar")
            || Contiene(texto, "confirmar", "entrar", "consultar", "continuar", "agregar", "guardar", "enviar", "importar"));

        if (peligro)
        {
            boton.BackColor = Rosa;
            boton.ForeColor = Color.FromArgb(124, 26, 36);
        }
        else if (primario && !TieneColorPersonalizado(boton))
        {
            boton.BackColor = Amarillo;
            boton.ForeColor = Carbon;
        }
        else if (!primario && (boton.BackColor == SystemColors.Control || boton.BackColor == Color.White))
        {
            boton.BackColor = GrisClaro;
            boton.ForeColor = Carbon;
        }

        if (boton.FlatAppearance.MouseOverBackColor == Color.Empty || boton.FlatAppearance.MouseOverBackColor == boton.BackColor)
            boton.FlatAppearance.MouseOverBackColor = ControlPaint.Light(boton.BackColor, 0.85f);
        boton.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(boton.BackColor, 0.08f);
        boton.GotFocus -= EnfocarBoton;
        boton.LostFocus -= DesenfocarBoton;
        boton.GotFocus += EnfocarBoton;
        boton.LostFocus += DesenfocarBoton;
    }

    private static void EnfocarBoton(object? sender, EventArgs e)
    {
        if (sender is not Button boton) return;
        boton.FlatAppearance.BorderSize = 2;
        boton.FlatAppearance.BorderColor = boton.BackColor == Tema.Carbon ? Tema.Amarillo : Tema.Carbon;
    }

    private static void DesenfocarBoton(object? sender, EventArgs e)
    {
        if (sender is Button boton) boton.FlatAppearance.BorderSize = 0;
    }

    private static Color Paleta(Color color) => color.ToArgb() switch
    {
        unchecked((int)0xFF111111) => Carbon,
        unchecked((int)0xFFF2EDE4) => Crema,
        unchecked((int)0xFFD4AF37) => Amarillo,
        _ => color
    };

    internal static void Navegacion(Button boton, bool seleccionado)
    {
        boton.BackColor = seleccionado ? Amarillo : Carbon;
        boton.ForeColor = seleccionado ? Carbon : Color.White;
        boton.FlatAppearance.MouseOverBackColor = seleccionado ? Color.FromArgb(230, 191, 77) : Color.FromArgb(54, 49, 38);
        boton.FlatAppearance.MouseDownBackColor = seleccionado ? Color.FromArgb(196, 152, 37) : Color.FromArgb(72, 63, 44);
    }

    private static bool TieneColorPersonalizado(Button boton) =>
        boton.BackColor != Color.Empty && boton.BackColor != SystemColors.Control && boton.BackColor != Color.White;

    private static bool Contiene(string texto, params string[] opciones) => opciones.Any(o => texto.Contains(o));

    private static void EstilizarTextBox(TextBox caja)
    {
        caja.BorderStyle = BorderStyle.FixedSingle;
        caja.BackColor = caja.ReadOnly ? Crema : Color.White;
        caja.ForeColor = Carbon;
        if (caja.Margin == new Padding(3)) caja.Margin = new Padding(4, 6, 4, 8);
    }

    private static void EstilizarCombo(ComboBox lista)
    {
        lista.FlatStyle = FlatStyle.Flat;
        lista.BackColor = Color.White;
        lista.ForeColor = Carbon;
        if (lista.Margin == new Padding(3)) lista.Margin = new Padding(4, 6, 4, 8);
    }

    private static void EstilizarTabla(DataGridView tabla)
    {
        tabla.EnableHeadersVisualStyles = false;
        tabla.ColumnHeadersDefaultCellStyle.BackColor = Carbon;
        tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        tabla.ColumnHeadersDefaultCellStyle.Font = EncabezadoTabla;
        tabla.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
        tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Carbon;
        tabla.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
        tabla.ColumnHeadersHeight = 42;
        tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        tabla.RowTemplate.Height = 38;
        tabla.RowTemplate.MinimumHeight = 32;
        tabla.DefaultCellStyle.BackColor = Color.White;
        tabla.DefaultCellStyle.ForeColor = Carbon;
        tabla.DefaultCellStyle.SelectionBackColor = Amarillo;
        tabla.DefaultCellStyle.SelectionForeColor = Carbon;
        tabla.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
        tabla.AlternatingRowsDefaultCellStyle.BackColor = Crema;
        tabla.AlternatingRowsDefaultCellStyle.SelectionBackColor = Amarillo;
        tabla.AlternatingRowsDefaultCellStyle.SelectionForeColor = Carbon;
        tabla.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        tabla.GridColor = GrisClaro;
        tabla.BackgroundColor = Color.White;
        tabla.BorderStyle = BorderStyle.None;
        tabla.DataBindingComplete -= FormatearColumnas;
        tabla.DataBindingComplete += FormatearColumnas;
        FormatearColumnas(tabla, null);
        tabla.CellFormatting -= ColorearEstado;
        tabla.CellFormatting += ColorearEstado;
        tabla.DataError -= ControlarErrorDatos;
        tabla.DataError += ControlarErrorDatos;
    }

    private static void ControlarErrorDatos(object? sender, DataGridViewDataErrorEventArgs e)
    {
        // Conserva el diagnóstico para corregir el defecto sin abrir el diálogo modal de WinForms.
        e.ThrowException = false;
        if (sender is DataGridView tabla)
            BurdaBite.Negocio.Diagnostico.RegistrarError(
                $"DataGridView {tabla.Name}; fila {e.RowIndex}; columna {e.ColumnIndex}; contexto {e.Context}",
                e.Exception ?? new InvalidOperationException("Error de datos sin excepción asociada."));
    }

    private static void ColorearEstado(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (sender is not DataGridView tabla || tabla.Columns[e.ColumnIndex].DataPropertyName != "Estado" || e.CellStyle is null) return;
        switch (e.Value as string)
        {
            case "Agotado" or "Cancelado" or "Anulado":
                e.CellStyle.BackColor = Rosa;
                e.CellStyle.ForeColor = Color.FromArgb(124, 26, 36);
                break;
            case "Entregado" or "Listo" or "Confirmado":
                e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                e.CellStyle.ForeColor = Color.FromArgb(20, 83, 45);
                break;
            case "Pendiente" or "Stock bajo":
                e.CellStyle.BackColor = Color.FromArgb(255, 237, 206);
                break;
        }
    }

    private static void FormatearColumnas(object? sender, DataGridViewBindingCompleteEventArgs? e)
    {
        if (sender is not DataGridView tabla) return;
        foreach (DataGridViewColumn columna in tabla.Columns)
        {
            columna.HeaderText = columna.DataPropertyName switch
            {
                "Id" => "ID",
                "IdCategoria" => "ID categoría",
                "IdProducto" => "ID producto",
                "ProductoNombre" => "Producto",
                "InicioPanama" => "Inicio (Panamá)",
                "FinPanama" => "Fin (Panamá)",
                "FechaPanama" => "Fecha (Panamá)",
                "Telefono" => "Teléfono",
                "Metodo" => "Método",
                "Numero" => "N.º de pedido",
                "StockMinimo" => "Stock mínimo",
                "FechaRegistro" => "Fecha de registro",
                "FechaPedido" => "Fecha del pedido",
                "FechaConfirmacion" => "Fecha de confirmación",
                "PorcentajeDescuento" => "Descuento (%)",
                "EsperaMinutos" => "Espera (min)",
                "MontoObjetivo" => "Objetivo",
                "FechaInicio" => "Inicio",
                "FechaFin" => "Fin",
                "TipoMeta" => "Tipo de meta",
                _ => columna.HeaderText
            };
            var tipo = Nullable.GetUnderlyingType(columna.ValueType ?? typeof(object)) ?? columna.ValueType;
            if (tipo == typeof(DateTime)) columna.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (tipo == typeof(decimal))
                columna.DefaultCellStyle.Format = columna.DataPropertyName is "Precio" or "Total" or "Monto" or "Bruto"
                    or "Descuento" or "Neto" or "Cobrado" or "Objetivo" or "Alcanzado" ? "'$' #,##0.00" : "N2";
            if (tipo == typeof(decimal) || tipo == typeof(int))
                columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    internal static void Vaciar(Control control)
    {
        while (control.Controls.Count > 0) control.Controls[0].Dispose();
    }

    internal static ComboBox Opciones(IEnumerable<string> opciones)
    {
        var combo = new ComboBox { Width = 172, DropDownStyle = ComboBoxStyle.DropDownList };
        combo.Items.AddRange(opciones.Cast<object>().ToArray());
        if (combo.Items.Count > 0) combo.SelectedIndex = 0;
        return combo;
    }

    internal static DataGridView Tabla(object[] filas)
    {
        var tabla = new DataGridView
        {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells, AutoGenerateColumns = true,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, RowHeadersVisible = false,
        BackgroundColor = Color.White, BorderStyle = BorderStyle.None
        };
        EstilizarTabla(tabla);
        tabla.DataSource = filas;
        return tabla;
    }
}
