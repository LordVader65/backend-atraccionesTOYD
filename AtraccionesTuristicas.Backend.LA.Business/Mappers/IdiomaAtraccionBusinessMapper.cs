using AtraccionesTuristicas.Backend.LA.Business.DTOs.IdiomaAtraccion;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class IdiomaAtraccionBusinessMapper
{
    public static IdiomaAtraccionResponse ToResponse(IdiomaAtraccionDataModel model)
    {
        return new IdiomaAtraccionResponse
        {
            IdiomaId = model.IdiomaId,
            AtraccionId = model.AtraccionId,
            IdiomaDescripcion = model.Idioma?.Descripcion,
            Estado = model.Estado
        };
    }

    public static IdiomaAtraccionDataModel ToDataModel(CrearIdiomaAtraccionRequest request)
    {
        return new IdiomaAtraccionDataModel
        {
            IdiomaId = request.IdiomaId,
            AtraccionId = request.AtraccionId,
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso.Trim(),
            Estado = request.Estado.Trim().ToUpperInvariant()
        };
    }
}
