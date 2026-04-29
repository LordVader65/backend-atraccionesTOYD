using AtraccionesTuristicas.Backend.LA.Business.DTOs.AtraccionIncluye;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class AtraccionIncluyeBusinessMapper
{
    public static AtraccionIncluyeResponse ToResponse(AtraccionIncluyeDataModel model)
    {
        return new AtraccionIncluyeResponse
        {
            IncluyeId = model.IncluyeId,
            AtraccionId = model.AtraccionId,
            IncluyeDescripcion = model.Incluye?.Descripcion,
            Estado = model.Estado
        };
    }

    public static AtraccionIncluyeDataModel ToDataModel(CrearAtraccionIncluyeRequest request)
    {
        return new AtraccionIncluyeDataModel
        {
            IncluyeId = request.IncluyeId,
            AtraccionId = request.AtraccionId,
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso.Trim(),
            Estado = request.Estado.Trim().ToUpperInvariant()
        };
    }
}

