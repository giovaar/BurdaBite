using BurdaBite.Entidades;

namespace BurdaBite.Formularios.Administracion;

public sealed partial class FormularioAdministracion
{
    private void Insumos()
    {
        var datos = admin.Insumos();
        var tabla = Lista("Inventario de insumos", datos.Insumos, "Buscar insumo", EditarInsumo,
            i => i.Activo, (i, activo) => admin.Guardar(i with { Activo = activo }), Insumos,
            () => DetalleInsumos(datos), "Recetas y movimientos");
        if (tabla.Columns[nameof(Insumo.Id)] is { } id) id.Visible = false;
    }

    private void EditarInsumo(Insumo? actual)
    {
        var nombre = new TextBox { Text = actual?.Nombre ?? "", MaxLength = 100 };
        var unidad = new TextBox { Text = actual?.Unidad ?? "", MaxLength = 20 };
        var minimo = CantidadInsumo(actual?.Minimo ?? 0);
        using var editor = new FormularioEditor("Insumo", CamposInsumo(("Nombre", nombre), ("Unidad", unidad), ("Mínimo", minimo)));
        if (editor.Abrir(this, () => admin.Guardar(new Insumo(actual?.Id ?? 0, nombre.Text, unidad.Text,
                actual?.Existencia ?? 0, minimo.Value, actual?.Activo ?? true)))) Insumos();
    }

    private void DetalleInsumos(InventarioInsumos datos)
    {
        Encabezado("Inventario · Recetas y movimientos");
        var contenidoInsumos = new UserControl();
        var acciones = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true };
        var pestanas = new TabControl { Dock = DockStyle.Fill };
        var recetas = new TabPage("Cantidades estimadas");
        var movimientos = new TabPage("Movimientos");
        recetas.Controls.Add(Tema.Tabla(datos.Recetas.Select(x => new { x.Producto, x.Insumo, x.Cantidad, x.Unidad }).ToArray()));
        movimientos.Controls.Add(Tema.Tabla(datos.Movimientos.Cast<object>().ToArray()));
        pestanas.TabPages.Add(recetas);
        pestanas.TabPages.Add(movimientos);
        Accion(acciones, "Volver a insumos", Insumos);
        Accion(acciones, "Editar receta", () => EditarReceta(datos));
        Accion(acciones, "Entrada o ajuste", () => MoverInsumo(datos));
        contenidoInsumos.Controls.Add(pestanas);
        contenidoInsumos.Controls.Add(acciones);
        Mostrar(contenidoInsumos);
    }

    private void EditarReceta(InventarioInsumos datos)
    {
        var productos = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = nameof(Producto.Nombre), DataSource = admin.Productos() };
        var insumos = SelectorInsumos(datos);
        var cantidad = CantidadInsumo(0);
        void CargarCantidad()
        {
            if (productos.SelectedItem is Producto p && insumos.SelectedItem is Insumo i)
                cantidad.Value = datos.Recetas.FirstOrDefault(x => x.IdProducto == p.Id && x.IdInsumo == i.Id)?.Cantidad ?? 0;
        }
        productos.SelectedIndexChanged += (_, _) => CargarCantidad();
        insumos.SelectedIndexChanged += (_, _) => CargarCantidad();
        CargarCantidad();
        using var editor = new FormularioEditor("Receta · Estimación académica",
            CamposInsumo(("Producto", productos), ("Insumo", insumos), ("Cantidad por producto (0 retira el ingrediente)", cantidad)));
        if (editor.Abrir(this, () =>
        {
            if (productos.SelectedItem is not Producto p || insumos.SelectedItem is not Insumo i)
                throw new ReglaException("Selecciona producto e insumo.");
            if (cantidad.Value == 0 && MessageBox.Show(this, "¿Retirar el ingrediente de la receta?", Text,
                MessageBoxButtons.YesNo) != DialogResult.Yes) throw new ReglaException("Se conservó la receta.");
            admin.GuardarReceta(p.Id, i.Id, cantidad.Value);
        })) DetalleInsumos(admin.Insumos());
    }

    private void MoverInsumo(InventarioInsumos datos)
    {
        var insumos = SelectorInsumos(datos with { Insumos = datos.Insumos.Where(x => x.Activo).ToArray() });
        var tipos = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        CargarOpciones(tipos, ["Entrada", "Ajuste"]);
        var cantidad = CantidadInsumo(0);
        var motivo = new TextBox { MaxLength = 300 };
        using var editor = new FormularioEditor("Movimiento de insumo",
            CamposInsumo(("Insumo", insumos), ("Tipo", tipos), ("Cantidad (existencia final para ajuste)", cantidad), ("Motivo", motivo)));
        if (editor.Abrir(this, () =>
        {
            if (insumos.SelectedItem is not Insumo i) throw new ReglaException("Selecciona un insumo activo.");
            admin.MoverInsumo(i.Id, Valor(tipos), cantidad.Value, motivo.Text);
        })) DetalleInsumos(admin.Insumos());
    }

    private static ComboBox SelectorInsumos(InventarioInsumos datos) => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = nameof(Insumo.Nombre), DataSource = datos.Insumos
    };

    private static NumericUpDown CantidadInsumo(decimal valor) => new()
    {
        Maximum = 999_999_999.999m, DecimalPlaces = 3, Value = valor
    };

    private static UserControl CamposInsumo(params (string Etiqueta, Control Campo)[] campos)
    {
        var vista = new UserControl();
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(12), ColumnCount = 1 };
        foreach (var (etiqueta, campo) in campos)
        {
            panel.Controls.Add(new Label { Text = etiqueta, AutoSize = true });
            campo.AccessibleName = etiqueta;
            campo.Dock = DockStyle.Top;
            panel.Controls.Add(campo);
        }
        vista.Controls.Add(panel);
        return vista;
    }
}
