using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IPagoRepository
{
    Task<PagoEntity?> ObtenerPorIdAsync(int pag_id, CancellationToken cancellationToken = default);
    Task<PagoEntity?> ObtenerPorGuidAsync(Guid pag_guid, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PagoEntity>> ListarPorReservaAsync(int rev_id, CancellationToken cancellationToken = default);
    Task InsertarAsync(PagoEntity entity, CancellationToken cancellationToken = default);
}

