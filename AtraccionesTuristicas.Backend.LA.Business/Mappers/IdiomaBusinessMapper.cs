using AtraccionesTuristicas.Backend.LA.Business.DTOs.Idioma;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class IdiomaBusinessMapper
{
    public static IdiomaResponse ToResponse(IdiomaDataModel model)
    {
        return new IdiomaResponse
        {
            IdiomaId = model.IdiomaId,
            IdiomaGuid = model.IdiomaGuid,
            Codigo = model.Codigo,
            Descripcion = model.Descripcion,
            Estado = model.Estado
        };
    }

    public static IdiomaDataModel ToDataModel(CrearIdiomaRequest request)
    {
        return new IdiomaDataModel
        {
            Codigo = request.Codigo.Trim().ToLowerInvariant(),
            Descripcion = request.Descripcion.Trim(),
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso.Trim(),
            IpIngreso = request.IpIngreso.Trim(),
            Estado = "A"
        };
    }

    public static void ApplyUpdate(ActualizarIdiomaRequest request, IdiomaDataModel current)
    {
        current.Codigo = request.Codigo.Trim().ToLowerInvariant();
        current.Descripcion = request.Descripcion.Trim();
        current.Estado = request.Estado.Trim().ToUpperInvariant();
    }
}
