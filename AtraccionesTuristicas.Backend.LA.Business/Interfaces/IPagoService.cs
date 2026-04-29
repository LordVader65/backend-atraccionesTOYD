using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Pago;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IPagoService
{
    Task<PagoResponse?> ObtenerPorGuidAsync(Guid pagoGuid, CancellationToken cancellationToken = default);
    Task<PagedResponse<PagoResponse>> BuscarAsync(PagoFiltroRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<PagoResponse>> ListarPorReservaGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default);
}

