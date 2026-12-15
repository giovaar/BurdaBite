using BurdaBite.Datos;
namespace BurdaBite.Negocio;

public static class Diagnostico
{
    public static string RutaLog => DiagnosticoSql.RutaLog;
    public static void RegistrarError(string operacion, Exception error) => DiagnosticoSql.RegistrarError(operacion, error);
    public static bool EsLocal(string? cadena) => AzurePedidos.EsLocal(cadena);
}
