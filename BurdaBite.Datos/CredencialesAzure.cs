using System.Security.Cryptography;
using System.Text;
using BurdaBite.Entidades;
using Microsoft.Data.SqlClient;

namespace BurdaBite.Datos;

public static class CredencialesAzure
{
    private const string Servidor = "tcp:sql-hpa3-grupo1.database.windows.net,1433";
    private static string Variable(bool admin) => admin
        ? "BURGERBITE_ADMIN_CONNECTION_STRING" : "BURGERBITE_CONNECTION_STRING";
    private static string Ruta(bool admin) => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BurdaBite",
        admin ? "azure-admin.dpapi" : "azure-publico.dpapi");

    public static string? Leer(bool admin)
    {
        try
        {
            byte[] claro = ProtectedData.Unprotect(File.ReadAllBytes(Ruta(admin)), null, DataProtectionScope.CurrentUser);
            try { return Encoding.UTF8.GetString(claro); }
            finally { CryptographicOperations.ZeroMemory(claro); }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or CryptographicException)
        {
            return Environment.GetEnvironmentVariable(Variable(admin));
        }
    }

    public static string Preparar(string usuario, string clave)
    {
        if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
            throw new ReglaException("Introduce el usuario SQL y su contraseña.");
        return new SqlConnectionStringBuilder
        {
            DataSource = Servidor, InitialCatalog = "BurgerBite_Dev",
            UserID = usuario.Trim(), Password = clave,
            Encrypt = SqlConnectionEncryptOption.Mandatory, TrustServerCertificate = false,
            PersistSecurityInfo = false
        }.ConnectionString;
    }

    public static void Guardar(string cadena, bool admin)
    {
        string ruta = Ruta(admin);
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);
        string temporal = Path.Combine(Path.GetDirectoryName(ruta)!, Guid.NewGuid() + ".tmp");
        byte[] claro = Encoding.UTF8.GetBytes(cadena);
        try
        {
            File.WriteAllBytes(temporal, ProtectedData.Protect(claro, null, DataProtectionScope.CurrentUser));
            File.Move(temporal, ruta, overwrite: true);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(claro);
            File.Delete(temporal);
        }
    }
}
