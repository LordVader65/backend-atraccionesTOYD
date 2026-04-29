using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IAuditoriaLogRepository
{
    Task<AuditoriaLogEntity?> ObtenerPorIdAsync(long log_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AuditoriaLogEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(AuditoriaLogEntity entity, CancellationToken cancellationToken = default);
}