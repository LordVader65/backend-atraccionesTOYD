using AtraccionesTuristicas.Backend.LA.Business.DTOs.ImagenAtraccion;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class ImagenAtraccionBusinessMapper
{
    public static ImagenAtraccionResponse ToResponse(ImagenAtraccionDataModel model)
    {
        return new ImagenAtraccionResponse
        {
            ImagenId = model.ImagenId,
            AtraccionId = model.AtraccionId,
            ImagenUrl = model.Imagen?.Url,
            Estado = model.Estado
        };
    }

    public static ImagenAtraccionDataModel ToDataModel(CrearImagenAtraccionRequest request)
    {
        return new ImagenAtraccionDataModel
        {
            ImagenId = request.ImagenId,
            AtraccionId = request.AtraccionId,
            EsPrincipal = false,
            Orden = 1,
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso.Trim(),
            Estado = request.Estado.Trim().ToUpperInvariant()
        };
    }
}
