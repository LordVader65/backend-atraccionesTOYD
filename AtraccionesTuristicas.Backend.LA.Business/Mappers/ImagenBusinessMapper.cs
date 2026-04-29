using AtraccionesTuristicas.Backend.LA.Business.DTOs.Imagen;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class ImagenBusinessMapper
{
    public static ImagenResponse ToResponse(ImagenDataModel model)
    {
        return new ImagenResponse
        {
            ImagenId = model.ImagenId,
            ImagenGuid = model.ImagenGuid,
            Url = model.Url,
            Descripcion = model.Descripcion,
            Estado = model.Estado
        };
    }

    public static ImagenDataModel ToDataModel(CrearImagenRequest request)
    {
        return new ImagenDataModel
        {
            Url = request.Url.Trim(),
            Descripcion = request.Descripcion,
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso.Trim(),
            IpIngreso = request.IpIngreso.Trim(),
            Estado = "A"
        };
    }

    public static void ApplyUpdate(ActualizarImagenRequest request, ImagenDataModel current)
    {
        current.Url = request.Url.Trim();
        current.Descripcion = request.Descripcion;
        current.Estado = request.Estado.Trim().ToUpperInvariant();
    }
}
