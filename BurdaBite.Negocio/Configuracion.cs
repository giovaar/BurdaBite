using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public sealed partial class Administracion
{
    public ConfiguracionRestaurante Configuracion()
    {
        Autorizar();
        return azure is { SqlLocal: false } ? azure.Configuracion() : ajustes.Leer();
    }

    public void GuardarConfiguracion(ConfiguracionRestaurante valor)
    {
        Autorizar();
        Reglas.Texto(valor.Contacto, 250, false);
        Reglas.Exigir(valor.ActualizacionCocinaSegundos is >= 5 and <= 300,
            "La actualización de cocina debe estar entre 5 y 300 segundos.");
        Reglas.Exigir(valor.DemoraMinutos is >= 5 and <= 240,
            "La alerta de demora debe estar entre 5 y 240 minutos.");
        valor = valor with { Contacto = valor.Contacto.Trim() };
        if (azure is { SqlLocal: false }) azure.GuardarConfiguracion(valor, usuarioAzure);
        else ajustes.Guardar(valor);
    }
}
