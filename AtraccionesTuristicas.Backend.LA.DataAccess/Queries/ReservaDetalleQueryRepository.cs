using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Queries;

public class ReservaDetalleQueryRepository
{
    private readonly AtraccionesDbContext _context;

    public ReservaDetalleQueryRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ReservaDetalleEntity>> BuscarAsync(
        int? rev_id,
        int? tck_id,
        string? rdet_estado,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.reserva_detalle
            .AsNoTracking()
            .Include(x => x.reserva)
            .Include(x => x.ticket)
            .AsQueryable();

        if (rev_id.HasValue)
        {
            query = query.Where(x => x.rev_id == rev_id.Value);
        }

        if (tck_id.HasValue)
        {
            query = query.Where(x => x.tck_id == tck_id.Value);
        }

        if (!string.IsNullOrWhiteSpace(rdet_estado))
        {
            query = query.Where(x => x.rdet_estado == rdet_estado);
        }

        var totalRecords = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.rdet_id)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<ReservaDetalleEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = totalRecords
        };
    }

    public async Task<IReadOnlyCollection<ReservaDetalleEntity>> ListarPorReservaDetalleAsync(int rev_id, CancellationToken cancellationToken = default)
    {
        return await _context.reserva_detalle
            .AsNoTracking()
            .Include(x => x.ticket)
                .ThenInclude(x => x.atraccion)
            .Where(x => x.rev_id == rev_id && x.rdet_estado == "A")
            .OrderBy(x => x.rdet_id)
            .ToListAsync(cancellationToken);
    }
}