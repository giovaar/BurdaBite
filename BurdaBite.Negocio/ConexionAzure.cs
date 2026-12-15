using BurdaBite.Datos;

namespace BurdaBite.Negocio;

public static class ConexionAzure
{
    public static bool Configurada(bool administrativa = false)
    {
        string? cadena = CredencialesAzure.Leer(administrativa);
        return !string.IsNullOrWhiteSpace(cadena) && !AzurePedidos.EsLocal(cadena);
    }

    public static async Task Guardar(string usuario, string clave, bool administrativa)
    {
        string cadena = CredencialesAzure.Preparar(usuario, clave);
        if (administrativa)
        {
            // El verificador es una lectura y no consume intentos del usuario interno.
            await Task.Run(() => new AzureAdministracion(cadena).Verificar(new byte[32]));
        }
        else
        {
            await new AzurePedidos(cadena).Catalogo();
        }
        CredencialesAzure.Guardar(cadena, administrativa);
    }
}
