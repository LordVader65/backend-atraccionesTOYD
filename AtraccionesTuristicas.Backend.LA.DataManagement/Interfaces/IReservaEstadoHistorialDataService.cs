using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IReservaEstadoHistorialDataService
{
    Task<IReadOnlyCollection<ReservaEstadoHistorialDataModel>> ListarPorReservaAsync(int reservaId, CancellationToken cancellationToken = default);
}

