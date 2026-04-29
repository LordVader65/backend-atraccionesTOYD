using AtraccionesTuristicas.Backend.LA.Business.DTOs.ReservaEstadoHistorial;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IReservaEstadoHistorialService
{
    Task<IReadOnlyCollection<ReservaEstadoHistorialResponse>> ListarPorReservaGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default);
}

