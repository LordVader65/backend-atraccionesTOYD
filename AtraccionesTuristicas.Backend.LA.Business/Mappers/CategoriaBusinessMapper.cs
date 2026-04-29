using AtraccionesTuristicas.Backend.LA.Business.DTOs.Categoria;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class CategoriaBusinessMapper
{
    public static CategoriaResponse ToResponse(CategoriaDataModel model)
    {
        return new CategoriaResponse
        {
            CategoriaId = model.CategoriaId,
            CategoriaGuid = model.CategoriaGuid,
            CategoriaPadreId = model.CategoriaPadreId,
            Codigo = model.Codigo,
            Nombre = model.Nombre,
            Tipo = model.Tipo,
            Estado = model.Estado
        };
    }

    public static CategoriaDataModel ToDataModel(CrearCategoriaRequest request)
    {
        return new CategoriaDataModel
        {
            CategoriaPadreId = request.CategoriaPadreId,
            Codigo = request.Codigo.Trim().ToUpperInvariant(),
            Nombre = request.Nombre.Trim(),
            Tipo = string.IsNullOrWhiteSpace(request.Tipo) ? "TIPO" : request.Tipo.Trim().ToUpperInvariant(),
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso.Trim(),
            IpIngreso = request.IpIngreso.Trim(),
            Estado = "A"
        };
    }

    public static void ApplyUpdate(ActualizarCategoriaRequest request, CategoriaDataModel current)
    {
        current.CategoriaPadreId = request.CategoriaPadreId;
        current.Codigo = request.Codigo.Trim().ToUpperInvariant();
        current.Nombre = request.Nombre.Trim();
        current.Tipo = string.IsNullOrWhiteSpace(request.Tipo) ? current.Tipo : request.Tipo.Trim().ToUpperInvariant();
        current.Estado = request.Estado.Trim().ToUpperInvariant();
        current.FechaModificacion = DateTime.UtcNow;
        current.UsuarioModificacion = request.UsuarioModificacion.Trim();
        current.IpModificacion = request.IpModificacion.Trim();
    }
}
