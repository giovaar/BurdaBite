using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace BurdaBite.Datos;

public static class DiagnosticoSql
{
    public static string RutaLog { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "BurdaBite",
        "diagnostico-sql.log");

    public static void Registrar(string operacion, SqlException error)
    {
        string detalle =
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] SqlException{Environment.NewLine}" +
            $"  Operación: {(string.IsNullOrWhiteSpace(operacion) ? "(no especificada)" : operacion)}{Environment.NewLine}" +
            $"  Número: {error.Number}{Environment.NewLine}" +
            $"  Estado: {error.State}{Environment.NewLine}" +
            $"  Clase: {error.Class}{Environment.NewLine}" +
            $"  Procedimiento: {(string.IsNullOrWhiteSpace(error.Procedure) ? "(ninguno)" : error.Procedure)}{Environment.NewLine}" +
            $"  Línea: {error.LineNumber}{Environment.NewLine}";
        Escribir(detalle);
    }

    public static void RegistrarError(string operacion, Exception error)
    {
        if (error is SqlException sql)
        {
            Registrar(operacion, sql);
            return;
        }
        string detalle =
            $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {error.GetType().Name}{Environment.NewLine}" +
            $"  Operación: {operacion}{Environment.NewLine}" +
            $"  Pila: {error.StackTrace}{Environment.NewLine}";
        Escribir(detalle);
    }

    private static void Escribir(string texto)
    {
        Debug.WriteLine(texto);
        try
        {
            string? carpeta = Path.GetDirectoryName(RutaLog);
            if (!string.IsNullOrEmpty(carpeta)) Directory.CreateDirectory(carpeta);
            File.AppendAllText(RutaLog, texto + Environment.NewLine);
        }
        catch
        {
            // El diagnóstico temporal nunca debe interrumpir la aplicación.
        }
    }
}
