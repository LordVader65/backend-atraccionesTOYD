using AtraccionesTuristicas.Backend.LA.Business.DTOs.IdiomaAtraccion;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IIdiomaAtraccionService
{
    Task<IReadOnlyCollection<IdiomaAtraccionResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IdiomaAtraccionResponse> CrearAsync(CrearIdiomaAtraccionRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int idiomaId, int atraccionId, string usuario, CancellationToken cancellationToken = default);
}
