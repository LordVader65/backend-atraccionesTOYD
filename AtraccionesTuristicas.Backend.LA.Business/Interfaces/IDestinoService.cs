using AtraccionesTuristicas.Backend.LA.Business.DTOs.Destino;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IDestinoService
{
    Task<DestinoResponse?> ObtenerPorIdAsync(int destinoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<DestinoResponse>> ListarAsync(string? estado = null, CancellationToken cancellationToken = default);
    Task<DestinoResponse> CrearAsync(CrearDestinoRequest request, CancellationToken cancellationToken = default);
    Task<DestinoResponse> ActualizarAsync(ActualizarDestinoRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int destinoId, string usuario, string ip, CancellationToken cancellationToken = default);
}
