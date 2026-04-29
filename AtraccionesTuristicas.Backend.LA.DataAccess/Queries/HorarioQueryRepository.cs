using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Queries;

public class HorarioQueryRepository
{
    private readonly AtraccionesDbContext _context;

    public HorarioQueryRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<HorarioEntity>> BuscarAsync(
        int? at_id,
        DateOnly? fecha_desde,
        DateOnly? fecha_hasta,
        string? hor_estado,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.horario
            .AsNoTracking()
            .Include(x => x.atraccion)
            .AsQueryable();

        if (at_id.HasValue)
        {
            query = query.Where(x => x.at_id == at_id.Value);
        }

        if (fecha_desde.HasValue)
        {
            query = query.Where(x => x.hor_fecha >= fecha_desde.Value);
        }

        if (fecha_hasta.HasValue)
        {
            query = query.Where(x => x.hor_fecha <= fecha_hasta.Value);
        }

        if (!string.IsNullOrWhiteSpace(hor_estado))
        {
            query = query.Where(x => x.hor_estado == hor_estado);
        }

        var totalRecords = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.hor_fecha)
            .ThenBy(x => x.hor_hora_inicio)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<HorarioEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = totalRecords
        };
    }

    public async Task<IReadOnlyCollection<HorarioEntity>> ListarDisponiblesAsync(
        int at_id,
        DateOnly fecha_desde,
        DateOnly fecha_hasta,
        CancellationToken cancellationToken = default)
    {
        return await _context.horario
            .AsNoTracking()
            .Include(x => x.atraccion)
            .Where(x => x.at_id == at_id &&
                        x.hor_estado == "A" &&
                        x.hor_cupos_disponibles > 0 &&
                        x.hor_fecha >= fecha_desde &&
                        x.hor_fecha <= fecha_hasta)
            .OrderBy(x => x.hor_fecha)
            .ThenBy(x => x.hor_hora_inicio)
            .ToListAsync(cancellationToken);
    }
}
