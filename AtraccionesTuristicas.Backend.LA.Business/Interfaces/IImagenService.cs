using AtraccionesTuristicas.Backend.LA.Business.DTOs.Imagen;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IImagenService
{
    Task<ImagenResponse?> ObtenerPorIdAsync(int imagenId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ImagenResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ImagenResponse> CrearAsync(CrearImagenRequest request, CancellationToken cancellationToken = default);
    Task<ImagenResponse> ActualizarAsync(ActualizarImagenRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int imagenId, string usuario, string ip, CancellationToken cancellationToken = default);
}
