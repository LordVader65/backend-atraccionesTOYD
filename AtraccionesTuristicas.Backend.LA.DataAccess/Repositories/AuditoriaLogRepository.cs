using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class AuditoriaLogRepository : IAuditoriaLogRepository
{
    private readonly AtraccionesDbContext _context;

    public AuditoriaLogRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<AuditoriaLogEntity?> ObtenerPorIdAsync(long log_id, CancellationToken cancellationToken = default)
    {
        return await _context.auditoria_log
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.log_id == log_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<AuditoriaLogEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.auditoria_log
            .AsNoTracking()
            .OrderByDescending(x => x.log_fecha_utc)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(AuditoriaLogEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.auditoria_log.AddAsync(entity, cancellationToken);
    }
}