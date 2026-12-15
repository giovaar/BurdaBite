using System.Data;
using Microsoft.Data.SqlClient;

namespace BurdaBite.Datos;

public static class DiagnosticoAzure
{
    public static async Task<string> Comprobar(string? cadena, bool administracion)
    {
        if (string.IsNullOrWhiteSpace(cadena)) return "Conexión sin configurar.";
        try
        {
            await using var conexion = new SqlConnection(AzurePedidos.Configurar(cadena));
            await conexion.OpenAsync();
            string destino = AzurePedidos.EsLocal(cadena) ? "BurgerBite_Demo" : "BurgerBite_Dev";
            await using var baseActual = new SqlCommand("SELECT DB_NAME();", conexion);
            if (await baseActual.ExecuteScalarAsync() is not string nombre ||
                !nombre.Equals(destino, StringComparison.OrdinalIgnoreCase))
                return $"La sesión se abrió en una base distinta de {destino}.";

            (string Nombre, string[] Parametros)[] contratos = administracion
                ? [
                    ("sp_BurgerBite_Administracion", []),
                    ("sp_BurgerBite_Usuario_Verificador", ["@UsuarioHash:binary"]),
                    ("sp_BurgerBite_Usuario_Activo", ["@IdUsuario:int"]),
                    ("sp_Producto_ImportarCSV", ["@Productos:TipoImportacionProducto"]),
                    ("sp_Pedido_CambiarEstado", ["@IdPedido:int", "@EstadoEsperado:nvarchar", "@EstadoNuevo:nvarchar"]),
                    ("sp_Pago_Registrar", ["@IdPedido:int", "@Monto:decimal"]),
                    ("sp_Inventario_Movimiento", ["@IdProducto:int", "@Cantidad:int"]),
                    ("sp_BurdaBite_Insumos", ["@IdUsuario:int"])
                ]
                : [
                    ("sp_BurgerBite_Menu", []),
                    ("sp_BurgerBite_PedidoPublico", ["@Solicitud:uniqueidentifier", "@Modalidad:nvarchar",
                        "@Detalles:TipoDetallePedido", "@Observaciones:nvarchar(500)", "@MetodoPagoElegido:nvarchar(20)"]),
                    ("sp_BurgerBite_Seguimiento", ["@Token:binary(32)"]),
                    ("sp_BurgerBite_Comprobante", ["@Token:binary(32)"])
                ];
            if (!AzurePedidos.EsLocal(cadena))
                contratos = administracion
                    ? [.. contratos, ("sp_BurdaBite_Configuracion", []), ("sp_BurdaBite_ConfiguracionGuardar", ["@IdUsuario:int"])]
                    : [.. contratos, ("sp_BurdaBite_Contacto", [])];
            var problemas = new List<string>();
            await using var comando = new SqlCommand("""
                SELECT OBJECT_ID(@Objeto, N'P'), HAS_PERMS_BY_NAME(@Objeto, N'OBJECT', N'EXECUTE');
                SELECT CONCAT(name, N':', TYPE_NAME(user_type_id)),
                    CASE TYPE_NAME(user_type_id) WHEN N'nvarchar' THEN max_length / 2 WHEN N'binary' THEN max_length END
                FROM sys.parameters WHERE object_id = OBJECT_ID(@Objeto, N'P');
                """, conexion) { CommandTimeout = 5 };
            var objeto = comando.Parameters.Add("@Objeto", SqlDbType.NVarChar, 160);
            foreach (var (procedimiento, esperados) in contratos)
            {
                objeto.Value = "dbo." + procedimiento;
                await using var lector = await comando.ExecuteReaderAsync();
                if (!await lector.ReadAsync() || lector.IsDBNull(0))
                {
                    problemas.Add($"{procedimiento}: ausente o sin visibilidad de metadatos.");
                    continue;
                }
                if (lector.IsDBNull(1) || lector.GetInt32(1) != 1)
                    problemas.Add($"{procedimiento}: permiso EXECUTE insuficiente.");
                await lector.NextResultAsync();
                var parametros = new List<(string Firma, int? Longitud)>();
                while (await lector.ReadAsync())
                    parametros.Add((lector.GetString(0), lector.IsDBNull(1) ? null : Convert.ToInt32(lector.GetValue(1))));
                foreach (string esperado in esperados)
                {
                    if (!parametros.Any(p => p.Firma == esperado || $"{p.Firma}({p.Longitud})" == esperado))
                        problemas.Add($"{procedimiento}: se esperaba {esperado}.");
                }
                if (esperados.Length == 0 && parametros.Count != 0)
                    problemas.Add($"{procedimiento}: la aplicación espera un procedimiento sin parámetros.");
            }

            return problemas.Count == 0 ?  $"Conexión disponible a {destino}. Contratos inspeccionados compatibles."
                :  $"Conexión disponible a {destino}." + Environment.NewLine + string.Join(Environment.NewLine, problemas);
        }
        catch (ArgumentException) { return "Configuración inválida o destino fuera de la configuración autorizada."; }
        catch (SqlException error) when (error.Number is 18456 or 4060 or 916)
        { return "La identidad no pudo autenticarse o no tiene acceso a la base."; }
        catch (SqlException) { return "No se pudo comprobar SQL. Revisa instancia, red, TLS, permisos y configuración."; }
        catch (InvalidOperationException) { return "El proveedor no pudo abrir la conexión con esa configuración."; }
    }
}
