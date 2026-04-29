using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IReservaEstadoHistorialRepository
{
    Task<IReadOnlyCollection<ReservaEstadoHistorialEntity>> ListarPorReservaAsync(int rev_id, CancellationToken cancellationToken = default);
}

