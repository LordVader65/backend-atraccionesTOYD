using AtraccionesTuristicas.Backend.LA.Business.DTOs.Destino;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class DestinoBusinessMapper
{
    public static DestinoResponse ToResponse(DestinoDataModel model)
    {
        return new DestinoResponse
        {
            DestinoId = model.DestinoId,
            DestinoGuid = model.DestinoGuid,
            Nombre = model.Nombre,
            Pais = model.Pais,
            ImagenUrl = model.ImagenUrl,
            Estado = model.Estado
        };
    }

    public static DestinoDataModel ToDataModel(CrearDestinoRequest request)
    {
        return new DestinoDataModel
        {
            Nombre = request.Nombre.Trim(),
            Pais = request.Pais.Trim(),
            ImagenUrl = request.ImagenUrl,
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso.Trim(),
            IpIngreso = request.IpIngreso.Trim(),
            Estado = "A"
        };
    }

    public static void ApplyUpdate(ActualizarDestinoRequest request, DestinoDataModel current)
    {
        current.Nombre = request.Nombre.Trim();
        current.Pais = request.Pais.Trim();
        current.ImagenUrl = request.ImagenUrl;
        current.Estado = request.Estado.Trim().ToUpperInvariant();
        current.FechaModificacion = DateTime.UtcNow;
        current.UsuarioModificacion = request.UsuarioModificacion.Trim();
        current.IpModificacion = request.IpModificacion.Trim();
    }
}
