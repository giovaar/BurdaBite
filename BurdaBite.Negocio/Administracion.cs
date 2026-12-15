using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using BurdaBite.Datos;
using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public sealed partial class Administracion
{
    private const int Iteraciones = 600_000;
    private readonly AlmacenDemo? almacen;
    private readonly AzureAdministracion? azure;
    private readonly AlmacenConfiguracion ajustes;
    private int usuarioAzure;
    public bool Demostracion => azure is null;
    public bool SqlLocal => azure?.SqlLocal == true;
    public string Origen => Demostracion ? "Demostración local" : SqlLocal ? "SQL Server LocalDB" : "Azure SQL";
    public string Destino => Demostracion ? "Demostración JSON · Archivo local" : $"{Origen} · {azure!.Destino}";
    public Task<string> ProbarConexion() => azure?.ProbarConexion() ?? Task.FromResult("Demostración activa");
    private bool sesion;
    private int intentos;
    private DateTime bloqueoHasta;

    internal Administracion(AlmacenDemo almacen, AlmacenConfiguracion ajustes)
    {
        this.almacen = almacen;
        this.ajustes = ajustes;
    }

    internal Administracion(AzureAdministracion azure, AlmacenConfiguracion ajustes)
    {
        this.azure = azure;
        this.ajustes = ajustes;
    }

    public bool RequiereConfiguracion() => azure is null && almacen!.Leer().Credencial is null;

    public static void AprovisionarAzure(string? conexion, string usuario, string clave)
    {
        if (string.IsNullOrWhiteSpace(conexion))
            throw new ReglaException("Configura BURGERBITE_PROVISION_CONNECTION_STRING con la identidad autorizada.");
        AzureAdministracion datos;
        try { datos = new AzureAdministracion(conexion); }
        catch (ArgumentException) { throw new ReglaException("Revisa la conexión de aprovisionamiento."); }
        ValidarCuentaInicial(usuario, clave, datos.SqlLocal ? 5 : 12);
        var sal = RandomNumberGenerator.GetBytes(32);
        if (datos.SqlLocal) datos.CrearCuentaLocal(HashUsuario(usuario), Derivar(clave, sal), sal);
        else datos.CrearAdministradorInicial(HashUsuario(usuario), Derivar(clave, sal), sal);
    }

    public static string? ValidarCredenciales(string usuario, string clave, bool nuevaCuenta, int minimo = 5)
    {
        if (string.IsNullOrWhiteSpace(usuario)) return "Ingresa un nombre de usuario.";
        if (usuario.Length > 100) return "El usuario no puede superar 100 caracteres.";
        if (string.IsNullOrWhiteSpace(clave)) return "Ingresa una contraseña.";
        if (clave.Length > 256) return "La contraseña no puede superar 256 caracteres.";
        if (nuevaCuenta && clave.Length < minimo) return $"Usa una contraseña de al menos {minimo} caracteres.";
        return null;
    }

    private static void ValidarCuentaInicial(string usuario, string clave, int minimo = 5)
    {
        var error = ValidarCredenciales(usuario, clave, true, minimo);
        if (error is not null) throw new ReglaException(error);
    }

    public void Inicializar(string usuario, string clave)
    {
        Reglas.Exigir(Demostracion, "La cuenta de Azure se configura mediante el aprovisionamiento autorizado.");
        ValidarCuentaInicial(usuario, clave, 12);
        InicializarLocal(usuario, clave);
    }

    public void AprovisionarDemo(string usuario, string clave)
    {
        Reglas.Exigir(Demostracion, "La cuenta de Azure se configura mediante el aprovisionamiento autorizado.");
        Reglas.Texto(usuario, 100);
        Reglas.Texto(clave, 256);
        Reglas.Exigir(clave.Length == 5 && clave.All(char.IsAsciiDigit),
            "La cuenta académica de demostración requiere exactamente cinco dígitos.");
        InicializarLocal(usuario, clave);
    }

    private void InicializarLocal(string usuario, string clave)
    {
        var sal = RandomNumberGenerator.GetBytes(32);
        almacen!.Cambiar(d =>
        {
            Reglas.Exigir(d.Credencial is null, "La cuenta inicial ya existe.");
            d.Credencial = new Credencial(HashUsuario(usuario), Derivar(clave, sal), sal);
            return true;
        });
    }

    public void Iniciar(string usuario, string clave)
    {
        sesion = false;
        Reglas.Exigir(DateTime.UtcNow >= bloqueoHasta, "Espera 30 segundos antes de volver a intentar.");
        var error = ValidarCredenciales(usuario, clave, false);
        if (error is not null) throw new ReglaException(error);
        var usuarioHash = HashUsuario(usuario);
        bool accesoValido;
        if (azure is not null)
        {
            var verificador = azure.Verificar(usuarioHash);
            var derivado = Derivar(clave, verificador?.Sal ?? new byte[32]);
            accesoValido = CryptographicOperations.FixedTimeEquals(derivado, verificador?.Hash ?? new byte[32])
                && verificador is not null;
            usuarioAzure = accesoValido ? verificador!.Value.Id : 0;
        }
        else
        {
            var credencial = almacen!.Leer().Credencial ?? throw new ReglaException("Configura la cuenta inicial.");
            bool usuarioValido = CryptographicOperations.FixedTimeEquals(usuarioHash, credencial.UsuarioHash);
            bool claveValida = CryptographicOperations.FixedTimeEquals(Derivar(clave, credencial.Sal), credencial.ContrasenaHash);
            accesoValido = usuarioValido && claveValida;
        }
        if (accesoValido)
        {
            sesion = true;
            intentos = 0;
            return;
        }
        if (++intentos >= 3)
        {
            bloqueoHasta = DateTime.UtcNow.AddSeconds(30);
            intentos = 0;
        }
        throw new ReglaException("Credenciales incorrectas.");
    }

    public void Salir()
    {
        sesion = false;
        usuarioAzure = 0;
    }

    private static byte[] HashUsuario(string usuario) =>
        SHA256.HashData(Encoding.UTF8.GetBytes(usuario.Trim().Normalize().ToUpperInvariant()));

    // La sal es aleatoria por cuenta. La aplicación conserva solo los hashes y la sal.
    private static byte[] Derivar(string clave, byte[] sal) =>
        Rfc2898DeriveBytes.Pbkdf2(clave, sal, Iteraciones, HashAlgorithmName.SHA256, 32);

    private void Autorizar()
    {
        Reglas.Exigir(sesion, "Inicia sesión como administrador.");
        if (azure is not null && !azure.Activo(usuarioAzure))
        {
            Salir();
            throw new ReglaException("La cuenta administrativa está desactivada.");
        }
    }

    private T Leer<T>(Func<EstadoDemo, T> leer)
    {
        Autorizar();
        return leer(azure?.Leer() ?? almacen!.Leer());
    }

    private void Cambiar(Action<EstadoDemo> cambiar, Action<AzureAdministracion>? remoto = null,
        [CallerMemberName] string operacion = "")
    {
        Autorizar();
        if (azure is not null)
        {
            Reglas.Exigir(remoto is not null, "Esta acción pertenece a la demostración local.");
            cambiar(azure.Leer());
            remoto!(azure);
            return;
        }
        almacen!.Cambiar(d =>
        {
            cambiar(d);
            d.Auditoria.Add(new EventoAuditoria(DateTime.UtcNow, operacion));
            return true;
        });
    }

    public EventoAuditoria[] Auditoria() => Leer(d => d.Auditoria.OrderByDescending(x => x.Fecha).ToArray());
    public Categoria[] Categorias() => Leer(d => d.Categorias.ToArray());
    public Producto[] Productos() => Leer(d => d.Productos.ToArray());
    public Cliente[] Clientes() => Leer(d => d.Clientes.ToArray());
    public Pedido[] Pedidos() => Leer(d => d.Pedidos.Select(DatosEntrega.Recuperar).OrderByDescending(p => p.Fecha).ToArray());
    public Promocion[] Promociones() => Leer(d => d.Promociones.ToArray());
    public Movimiento[] Movimientos() => Leer(d => d.Movimientos.OrderByDescending(m => m.Fecha).ToArray());

    public void Guardar(Categoria valor) => Cambiar(d =>
    {
        Reglas.Texto(valor.Nombre, 80);
        Reglas.Texto(valor.Descripcion, 250, false);
        Reglas.Exigir(!d.Categorias.Any(x => x.Id != valor.Id &&
            string.Equals(x.Nombre, valor.Nombre, StringComparison.OrdinalIgnoreCase)), "Ya existe esa categoría.");
        Guardar(d.Categorias, valor.Id, x => x.Id, id => valor with { Id = id });
    }, a => a.Guardar(valor), "Guardar categoría");

    public void Guardar(Producto valor) => Cambiar(d => GuardarProducto(d, valor), a => a.Guardar(valor), "Guardar producto");

    private static void GuardarProducto(EstadoDemo d, Producto valor)
    {
        Reglas.Texto(valor.Codigo, 20);
        Reglas.Texto(valor.Nombre, 100);
        Reglas.Texto(valor.Descripcion, 500, false);
        Reglas.Exigir(valor.Imagen.Length == 0 || Producto.NombreImagenValido(valor.Imagen), "Usa el nombre de un archivo local JPG o PNG.");
        Reglas.Exigir(valor.Precio > 0 && valor.Precio <= 99_999_999.99m && decimal.Round(valor.Precio, 2) == valor.Precio
            && valor.StockMinimo >= 0, "Revisa el precio y el mínimo.");
        Reglas.Exigir(d.Categorias.Any(x => x.Id == valor.IdCategoria), "La categoría no existe.");
        Reglas.Exigir(!d.Productos.Any(x => x.Id != valor.Id &&
            string.Equals(x.Codigo, valor.Codigo, StringComparison.OrdinalIgnoreCase)), $"Código duplicado ({valor.Codigo}).");
        int stock = d.Productos.Find(x => x.Id == valor.Id)?.Stock ?? 0;
        Guardar(d.Productos, valor.Id, x => x.Id, id => valor with { Id = id, Stock = stock });
    }

    public void Guardar(Cliente valor) => Cambiar(d =>
    {
        Reglas.Texto(valor.Nombre, 100);
        Reglas.Texto(valor.Telefono, 25, false);
        Reglas.Texto(valor.Correo, 150, false);
        Reglas.Exigir(valor.Correo.Length == 0 || System.Net.Mail.MailAddress.TryCreate(valor.Correo, out var correo)
            && correo.Address == valor.Correo, "Revisa el correo.");
        Guardar(d.Clientes, valor.Id, x => x.Id, id => valor with { Id = id });
    }, a => a.Guardar(valor), "Guardar cliente");

    public void Guardar(Promocion valor) => Cambiar(d =>
    {
        Reglas.Texto(valor.Nombre, 100);
        Reglas.Exigir(d.Productos.Any(x => x.Id == valor.IdProducto) && valor.Inicio < valor.Fin
            && valor.Porcentaje > 0 && valor.Porcentaje <= 100 && decimal.Round(valor.Porcentaje, 2) == valor.Porcentaje,
            "Revisa el producto, las fechas y el porcentaje.");
        Guardar(d.Promociones, valor.Id, x => x.Id, id => valor with { Id = id });
    }, a => a.Guardar(valor), "Guardar promoción");

    public void Guardar(Meta valor) => Cambiar(d =>
    {
        Reglas.Texto(valor.Nombre, 100);
        Reglas.Exigir(valor.Objetivo > 0 && valor.Objetivo <= 9_999_999_999.99m && decimal.Round(valor.Objetivo, 2) == valor.Objetivo,
            "El objetivo debe ser un monto positivo con hasta dos decimales.");
        var inicio = valor.Inicio.Date;
        var fin = valor.Tipo switch
        {
            "Diaria" => inicio,
            "Semanal" => inicio.AddDays(6),
            "Mensual" => new DateTime(inicio.Year, inicio.Month, 1).AddMonths(1).AddDays(-1),
            "Personalizada" => valor.Fin.Date,
            _ => throw new ReglaException("Selecciona el tipo de meta.")
        };
        if (valor.Tipo == "Mensual") inicio = new DateTime(inicio.Year, inicio.Month, 1);
        Reglas.Exigir(fin >= inicio, "La fecha final debe ser posterior o igual a la inicial.");
        valor = valor with { Inicio = inicio, Fin = fin };
        Guardar(d.Metas, valor.Id, x => x.Id, id => valor with { Id = id });
    }, a => a.Guardar(valor, usuarioAzure), "Guardar meta");

    private static void Guardar<T>(List<T> lista, int id, Func<T, int> clave, Func<int, T> valor)
    {
        if (id == 0)
        {
            lista.Add(valor(Reglas.Id(lista, clave)));
            return;
        }
        int i = lista.FindIndex(x => clave(x) == id);
        Reglas.Exigir(i >= 0, "El registro ya no está disponible.");
        lista[i] = valor(id);
    }

    public void Inventario(int id, string tipo, int cantidad, string motivo) => Cambiar(d =>
    {
        Reglas.Exigir(tipo is "Entrada" or "Salida" or "Ajuste" or "Devolucion", "Selecciona un tipo de movimiento.");
        Reglas.Exigir(tipo == "Ajuste" ? cantidad >= 0 : cantidad > 0, "Revisa la cantidad del movimiento.");
        var producto = d.Productos.Find(p => p.Id == id) ?? throw new ReglaException("El producto no existe.");
        int delta = tipo switch
        {
            "Ajuste" => cantidad - producto.Stock,
            "Salida" => -cantidad,
            _ => cantidad
        };
        Reglas.Mover(d, id, delta, tipo, motivo);
    }, a => a.Inventario(id, tipo, cantidad, motivo, usuarioAzure));

    public void EstadoPedido(int id, string anterior, string nuevo, string motivo = "") => Cambiar(d =>
    {
        Reglas.Texto(motivo, 250, false);
        var p = BuscarPedido(d, id);
        int paso = Tienda.Estados.ToList().IndexOf(p.Estado);
        Reglas.Exigir(p.Estado == anterior && paso >= 0 && paso < Tienda.Estados.Count - 1,
            "El estado cambió o el pedido ya está cerrado.");
        if (nuevo == "Cancelado")
        {
            Reglas.Texto(motivo, 250);
            Reglas.Exigir(p.Cobrado == 0, "El pedido tiene pagos confirmados. Gestiona la devolución fuera del sistema.");
            foreach (var linea in p.Lineas)
                Reglas.Mover(d, linea.IdProducto, linea.Cantidad, "Devolucion", "Cancelación de pedido");
            p = p with { Pagos = p.Pagos.Select(x => x.Estado == "Pendiente" ? x with { Estado = "Anulado" } : x).ToArray() };
        }
        else
        {
            Reglas.Exigir(nuevo == Tienda.Estados[paso + 1], "La transición de estado no está autorizada.");
        }
        Guardar(d.Pedidos, id, x => x.Id, _ => p with
        {
            Estado = nuevo, Historial = [.. p.Historial, new(nuevo, DateTime.UtcNow, motivo)]
        });
    }, a => a.EstadoPedido(id, anterior, nuevo, motivo, usuarioAzure));

    public void Archivar(int id, bool archivar) => Cambiar(d =>
    {
        var p = BuscarPedido(d, id);
        Reglas.Exigir(p.Estado is "Entregado" or "Cancelado", "El pedido todavía requiere atención.");
        Reglas.Exigir(p.Archivado != archivar, "La lista de pedidos ha cambiado. Actualízala.");
        Guardar(d.Pedidos, id, x => x.Id, _ => p with { Archivado = archivar });
    }, a => a.Archivar(id, archivar, usuarioAzure), archivar ? "Archivar pedido" : "Restaurar pedido");

    private static Pedido BuscarPedido(EstadoDemo d, int id) =>
        d.Pedidos.Find(x => x.Id == id) ?? throw new ReglaException("El pedido no existe.");

    public void RegistrarPago(int pedido, string metodo, decimal monto, string referencia) => Cambiar(d =>
    {
        var p = BuscarPedido(d, pedido);
        Reglas.Texto(referencia, 100, false);
        Reglas.Exigir(p.Estado != "Cancelado" && Tienda.Metodos.Contains(metodo)
            && monto > 0 && decimal.Round(monto, 2) == monto
            && p.Pagos.Where(x => x.Estado != "Anulado").Sum(x => x.Monto) + monto <= p.Total,
            "Revisa el método y el saldo disponible.");
        referencia = referencia.Trim();
        Reglas.Exigir(referencia.Length == 0 || !d.Pedidos.SelectMany(x => x.Pagos).Any(x => x.Estado != "Anulado"
            && x.Metodo == metodo && string.Equals(x.Referencia, referencia, StringComparison.OrdinalIgnoreCase)),
            "La referencia de pago ya está registrada.");
        var pago = new Pago(Reglas.Id(d.Pedidos.SelectMany(x => x.Pagos), x => x.Id), metodo, monto, referencia, "Pendiente", DateTime.UtcNow);
        Guardar(d.Pedidos, pedido, x => x.Id, _ => p with { Pagos = [.. p.Pagos, pago] });
    }, a => a.RegistrarPago(pedido, metodo, monto, referencia));

    public void EstadoPago(int pedido, int pago, string estado) => Cambiar(d =>
    {
        var p = BuscarPedido(d, pedido);
        var actual = p.Pagos.FirstOrDefault(x => x.Id == pago);
        Reglas.Exigir(p.Estado != "Cancelado" && actual?.Estado == "Pendiente" && (estado is "Confirmado" or "Anulado"),
            "Solo se pueden cambiar pagos pendientes de pedidos vigentes.");
        Guardar(d.Pedidos, pedido, x => x.Id, _ => p with
        { Pagos = p.Pagos.Select(x => x.Id == pago ? x with { Estado = estado, FechaConfirmacion = estado == "Confirmado" ? DateTime.UtcNow : null } : x).ToArray() });
    }, a => a.EstadoPago(pago, estado));

    public void Importar(IReadOnlyList<Producto> productos) => Cambiar(d =>
    {
        Reglas.Exigir(productos.Count > 0 && productos.All(x => x.Id == 0), "El archivo no contiene altas válidas.");
        foreach (var producto in productos)
        {
            Reglas.Exigir(d.Categorias.Any(c => c.Activo && c.Id == producto.IdCategoria), "Una categoría del archivo dejó de estar disponible.");
            GuardarProducto(d, producto);
        }
    }, a => a.Importar(productos));
}
