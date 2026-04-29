using AtraccionesTuristicas.Backend.LA.Business.DTOs.ReservaDetalle;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IReservaDetalleService
{
    Task<IReadOnlyCollection<ReservaDetalleResponse>> ListarPorReservaGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default);
}
