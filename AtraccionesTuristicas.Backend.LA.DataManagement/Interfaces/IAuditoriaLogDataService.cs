using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IAuditoriaLogDataService
{
    Task<AuditoriaLogDataModel?> ObtenerPorIdAsync(long logId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AuditoriaLogDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<DataPageResult<AuditoriaLogDataModel>> BuscarAsync(AuditoriaLogFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AuditoriaLogDataModel>> ListarPorRegistroAsync(string tabla, int? registroId, Guid? registroGuid, CancellationToken cancellationToken = default);
    Task<AuditoriaLogDataModel> CrearAsync(AuditoriaLogDataModel model, CancellationToken cancellationToken = default);
}
