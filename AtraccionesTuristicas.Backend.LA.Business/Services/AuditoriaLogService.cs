using AtraccionesTuristicas.Backend.LA.Business.DTOs.AuditoriaLog;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class AuditoriaLogService : IAuditoriaLogService
{
    private readonly IAuditoriaLogDataService _data;

    public AuditoriaLogService(IAuditoriaLogDataService data)
    {
        _data = data;
    }

    public async Task<AuditoriaLogResponse?> ObtenerPorIdAsync(long logId, CancellationToken cancellationToken = default)
    {
        if (logId <= 0) throw new ValidationException(new[] { "El logId debe ser mayor a cero." });

        var model = await _data.ObtenerPorIdAsync(logId, cancellationToken);
        return model is null ? null : AuditoriaLogBusinessMapper.ToResponse(model);
    }

    public async Task<PagedResponse<AuditoriaLogResponse>> BuscarAsync(AuditoriaLogFiltroRequest request, CancellationToken cancellationToken = default)
    {
        if (request.PageNumber <= 0) throw new ValidationException(new[] { "PageNumber debe ser mayor a cero." });
        if (request.PageSize <= 0 || request.PageSize > 200) throw new ValidationException(new[] { "PageSize debe estar entre 1 y 200." });

        // Nota: RegistroGuid/RegistroId están soportados por query repository vía ListarPorRegistro,
        // pero aquí dejamos el filtro paginado general por tabla/operación/usuario/fechas.
        var filtro = AuditoriaLogBusinessMapper.ToDataModel(request);
        var result = await _data.BuscarAsync(filtro, cancellationToken);

        return new PagedResponse<AuditoriaLogResponse>
        {
            Items = result.Items.Select(AuditoriaLogBusinessMapper.ToResponse).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords
        };
    }
}
