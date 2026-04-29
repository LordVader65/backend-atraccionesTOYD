using AtraccionesTuristicas.Backend.LA.Business.DTOs.Incluye;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class IncluyeBusinessMapper
{
    public static IncluyeResponse ToResponse(IncluyeDataModel model)
    {
        return new IncluyeResponse
        {
            IncluyeId = model.IncluyeId,
            IncluyeGuid = model.IncluyeGuid,
            Descripcion = model.Descripcion,
            Tipo = model.Tipo,
            Estado = model.Estado
        };
    }

    public static IncluyeDataModel ToDataModel(CrearIncluyeRequest request)
    {
        return new IncluyeDataModel
        {
            Descripcion = request.Descripcion.Trim(),
            Tipo = string.IsNullOrWhiteSpace(request.Tipo) ? "INCLUYE" : request.Tipo.Trim().ToUpperInvariant(),
            Estado = "A"
        };
    }

    public static void ApplyUpdate(ActualizarIncluyeRequest request, IncluyeDataModel current)
    {
        current.Descripcion = request.Descripcion.Trim();
        current.Tipo = string.IsNullOrWhiteSpace(request.Tipo) ? current.Tipo : request.Tipo.Trim().ToUpperInvariant();
        current.Estado = request.Estado.Trim().ToUpperInvariant();
    }
}
