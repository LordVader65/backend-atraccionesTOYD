using AtraccionesTuristicas.Backend.LA.Business.DTOs.AuditoriaLog;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IAuditoriaLogService
{
    Task<AuditoriaLogResponse?> ObtenerPorIdAsync(long logId, CancellationToken cancellationToken = default);
    Task<PagedResponse<AuditoriaLogResponse>> BuscarAsync(AuditoriaLogFiltroRequest request, CancellationToken cancellationToken = default);
}
