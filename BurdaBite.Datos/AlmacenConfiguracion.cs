using System.Text.Json;
using BurdaBite.Entidades;

namespace BurdaBite.Datos;

public sealed class AlmacenConfiguracion(string ruta)
{
    public ConfiguracionRestaurante Leer()
    {
        try
        {
            return JsonSerializer.Deserialize<ConfiguracionRestaurante>(File.ReadAllText(ruta))
                ?? throw new IOException("Configuración incompleta.");
        }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            int intervalo = int.TryParse(Environment.GetEnvironmentVariable("BURGERBITE_COCINA_SEGUNDOS"), out int valor)
                ? Math.Clamp(valor, 5, 300) : 15;
            return new(Environment.GetEnvironmentVariable("BURGERBITE_CONTACTO") ?? "", intervalo);
        }
    }

    public void Guardar(ConfiguracionRestaurante configuracion)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ruta))!);
        string temporal = ruta + ".tmp";
        File.WriteAllText(temporal, JsonSerializer.Serialize(configuracion));
        File.Move(temporal, ruta, overwrite: true);
    }
}
