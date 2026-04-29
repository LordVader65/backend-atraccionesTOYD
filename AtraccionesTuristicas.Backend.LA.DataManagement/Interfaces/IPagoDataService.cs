using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IPagoDataService
{
    Task<PagoDataModel?> ObtenerPorIdAsync(int pagoId, CancellationToken cancellationToken = default);
    Task<PagoDataModel?> ObtenerPorGuidAsync(Guid pagoGuid, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PagoDataModel>> ListarPorReservaAsync(int reservaId, CancellationToken cancellationToken = default);
    Task<DataPageResult<PagoDataModel>> BuscarAsync(PagoFiltroDataModel filtro, CancellationToken cancellationToken = default);
}

