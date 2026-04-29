using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Queries;

public class AuditoriaLogQueryRepository
{
    private readonly AtraccionesDbContext _context;

    public AuditoriaLogQueryRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<AuditoriaLogEntity>> BuscarAsync(
        string? log_tabla,
        string? log_operacion,
        string? log_usuario,
        DateTime? fecha_desde_utc,
        DateTime? fecha_hasta_utc,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.auditoria_log
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(log_tabla))
        {
            query = query.Where(x => x.log_tabla == log_tabla);
        }

        if (!string.IsNullOrWhiteSpace(log_operacion))
        {
            query = query.Where(x => x.log_operacion == log_operacion);
        }

        if (!string.IsNullOrWhiteSpace(log_usuario))
        {
            query = query.Where(x => EF.Functions.ILike(x.log_usuario, $"%{log_usuario.Trim()}%"));
        }

        if (fecha_desde_utc.HasValue)
        {
            query = query.Where(x => x.log_fecha_utc >= fecha_desde_utc.Value);
        }

        if (fecha_hasta_utc.HasValue)
        {
            query = query.Where(x => x.log_fecha_utc <= fecha_hasta_utc.Value);
        }

        var totalRecords = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.log_fecha_utc)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<AuditoriaLogEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = totalRecords
        };
    }

    public async Task<IReadOnlyCollection<AuditoriaLogEntity>> ListarPorRegistroAsync(
        string log_tabla,
        int? log_registro_id,
        Guid? log_registro_guid,
        CancellationToken cancellationToken = default)
    {
        var query = _context.auditoria_log
            .AsNoTracking()
            .Where(x => x.log_tabla == log_tabla);

        if (log_registro_id.HasValue)
        {
            query = query.Where(x => x.log_registro_id == log_registro_id.Value);
        }

        if (log_registro_guid.HasValue)
        {
            query = query.Where(x => x.log_registro_guid == log_registro_guid.Value);
        }

        return await query
            .OrderByDescending(x => x.log_fecha_utc)
            .ToListAsync(cancellationToken);
    }
}