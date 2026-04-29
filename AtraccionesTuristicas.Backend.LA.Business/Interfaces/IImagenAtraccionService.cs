using AtraccionesTuristicas.Backend.LA.Business.DTOs.ImagenAtraccion;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IImagenAtraccionService
{
    Task<IReadOnlyCollection<ImagenAtraccionResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ImagenAtraccionResponse> CrearAsync(CrearImagenAtraccionRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int imagenId, int atraccionId, string usuario, CancellationToken cancellationToken = default);
}
