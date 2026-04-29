using AtraccionesTuristicas.Backend.LA.Business.DTOs.Idioma;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IIdiomaService
{
    Task<IdiomaResponse?> ObtenerPorIdAsync(int idiomaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<IdiomaResponse>> ListarAsync(string? estado = null, CancellationToken cancellationToken = default);
    Task<IdiomaResponse> CrearAsync(CrearIdiomaRequest request, CancellationToken cancellationToken = default);
    Task<IdiomaResponse> ActualizarAsync(ActualizarIdiomaRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int idiomaId, string usuario, string ip, CancellationToken cancellationToken = default);
}
