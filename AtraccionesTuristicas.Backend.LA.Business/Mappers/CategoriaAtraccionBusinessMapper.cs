using AtraccionesTuristicas.Backend.LA.Business.DTOs.CategoriaAtraccion;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class CategoriaAtraccionBusinessMapper
{
    public static CategoriaAtraccionResponse ToResponse(CategoriaAtraccionDataModel model)
    {
        return new CategoriaAtraccionResponse
        {
            CategoriaId = model.CategoriaId,
            AtraccionId = model.AtraccionId,
            CategoriaNombre = model.Categoria?.Nombre,
            Estado = model.Estado
        };
    }

    public static CategoriaAtraccionDataModel ToDataModel(CrearCategoriaAtraccionRequest request)
    {
        return new CategoriaAtraccionDataModel
        {
            CategoriaId = request.CategoriaId,
            AtraccionId = request.AtraccionId,
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso.Trim(),
            Estado = request.Estado.Trim().ToUpperInvariant()
        };
    }
}
