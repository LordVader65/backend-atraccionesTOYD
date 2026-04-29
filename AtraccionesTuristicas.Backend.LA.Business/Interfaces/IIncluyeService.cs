using AtraccionesTuristicas.Backend.LA.Business.DTOs.Incluye;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IIncluyeService
{
    Task<IncluyeResponse?> ObtenerPorIdAsync(int incluyeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<IncluyeResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IncluyeResponse> CrearAsync(CrearIncluyeRequest request, CancellationToken cancellationToken = default);
    Task<IncluyeResponse> ActualizarAsync(ActualizarIncluyeRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int incluyeId, CancellationToken cancellationToken = default);
}
