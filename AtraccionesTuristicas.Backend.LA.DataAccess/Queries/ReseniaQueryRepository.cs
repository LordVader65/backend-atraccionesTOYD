using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Queries;

public class ReseniaQueryRepository
{
    private readonly AtraccionesDbContext _context;

    public ReseniaQueryRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ReseniaEntity>> BuscarAsync(
        int? at_id,
        int? rev_id,
        short? rsn_rating,
        string? rsn_estado,
        string? texto,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.resenia
            .AsNoTracking()
            .Include(x => x.atraccion)
            .Include(x => x.reserva)
            .AsQueryable();

        if (at_id.HasValue)
        {
            query = query.Where(x => x.at_id == at_id.Value);
        }

        if (rev_id.HasValue)
        {
            query = query.Where(x => x.rev_id == rev_id.Value);
        }

        if (rsn_rating.HasValue)
        {
            query = query.Where(x => x.rsn_rating == rsn_rating.Value);
        }

        if (!string.IsNullOrWhiteSpace(rsn_estado))
        {
            query = query.Where(x => x.rsn_estado == rsn_estado);
        }

        if (!string.IsNullOrWhiteSpace(texto))
        {
            query = query.Where(x =>
                x.rsn_comentario != null &&
                EF.Functions.ILike(x.rsn_comentario, $"%{texto.Trim()}%"));
        }

        var totalRecords = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.rsn_fecha_creacion)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<ReseniaEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = totalRecords
        };
    }

    public async Task<IReadOnlyCollection<ReseniaEntity>> ListarPorAtraccionAsync(int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.resenia
            .AsNoTracking()
            .Include(x => x.reserva)
            .Where(x => x.at_id == at_id && x.rsn_estado == "A")
            .OrderByDescending(x => x.rsn_fecha_creacion)
            .ToListAsync(cancellationToken);
    }
}