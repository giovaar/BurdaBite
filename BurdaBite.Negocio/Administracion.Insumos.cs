using BurdaBite.Datos;
using BurdaBite.Entidades;

namespace BurdaBite.Negocio;

public sealed partial class Administracion
{
    private AzureAdministracion DatosInsumos()
    {
        Autorizar();
        return azure ?? throw new ReglaException("La gestión de insumos está disponible en SQL.");
    }

    public InventarioInsumos Insumos() => DatosInsumos().Insumos(usuarioAzure);

    public void Guardar(Insumo insumo)
    {
        Reglas.Texto(insumo.Nombre, 100);
        Reglas.Texto(insumo.Unidad, 20);
        ValidarCantidad(insumo.Minimo);
        DatosInsumos().Guardar(insumo with { Nombre = insumo.Nombre.Trim(), Unidad = insumo.Unidad.Trim() }, usuarioAzure);
    }

    public void MoverInsumo(int id, string tipo, decimal cantidad, string motivo)
    {
        Reglas.Exigir(id > 0 && (tipo == "Ajuste" || tipo == "Entrada" && cantidad > 0), "Revisa el movimiento.");
        ValidarCantidad(cantidad);
        Reglas.Texto(motivo, 300);
        DatosInsumos().MoverInsumo(id, tipo, cantidad, motivo.Trim(), usuarioAzure);
    }

    public void GuardarReceta(int producto, int insumo, decimal cantidad)
    {
        Reglas.Exigir(producto > 0 && insumo > 0, "Selecciona producto e insumo.");
        ValidarCantidad(cantidad);
        DatosInsumos().GuardarReceta(producto, insumo, cantidad, usuarioAzure);
    }

    private static void ValidarCantidad(decimal cantidad) => Reglas.Exigir(
        cantidad >= 0 && cantidad <= 999_999_999.999m && decimal.Round(cantidad, 3) == cantidad,
        "Usa una cantidad válida con hasta tres decimales.");
}
