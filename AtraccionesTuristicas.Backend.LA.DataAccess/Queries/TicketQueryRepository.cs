using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Queries;

public class TicketQueryRepository
{
    private readonly AtraccionesDbContext _context;

    public TicketQueryRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<TicketEntity>> BuscarAsync(
        int? at_id,
        string? tck_tipo_participante,
        string? tck_estado,
        decimal? precio_min,
        decimal? precio_max,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.ticket
            .AsNoTracking()
            .Include(x => x.atraccion)
            .AsQueryable();

        if (at_id.HasValue)
        {
            query = query.Where(x => x.at_id == at_id.Value);
        }

        if (!string.IsNullOrWhiteSpace(tck_tipo_participante))
        {
            query = query.Where(x => x.tck_tipo_participante == tck_tipo_participante);
        }

        if (!string.IsNullOrWhiteSpace(tck_estado))
        {
            query = query.Where(x => x.tck_estado == tck_estado);
        }

        if (precio_min.HasValue)
        {
            query = query.Where(x => x.tck_precio >= precio_min.Value);
        }

        if (precio_max.HasValue)
        {
            query = query.Where(x => x.tck_precio <= precio_max.Value);
        }

        var totalRecords = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.tck_titulo)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<TicketEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = totalRecords
        };
    }

    public async Task<IReadOnlyCollection<TicketEntity>> ListarDisponiblesPorAtraccionAsync(int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.ticket
            .AsNoTracking()
            .Include(x => x.atraccion)
            .Where(x => x.at_id == at_id &&
                        x.tck_estado == "A")
            .OrderBy(x => x.tck_titulo)
            .ToListAsync(cancellationToken);
    }
}
