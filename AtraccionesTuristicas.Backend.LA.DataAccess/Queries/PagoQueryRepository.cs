using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Queries;

public class PagoQueryRepository
{
    private readonly AtraccionesDbContext _context;

    public PagoQueryRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<PagoEntity>> BuscarAsync(
        string? pag_estado,
        string? pag_metodo,
        Guid? pag_guid,
        int? rev_id,
        DateTime? fecha_desde,
        DateTime? fecha_hasta,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.pagos
            .AsNoTracking()
            .Include(x => x.reserva)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(pag_estado))
            query = query.Where(x => x.pag_estado == pag_estado);

        if (!string.IsNullOrWhiteSpace(pag_metodo))
            query = query.Where(x => x.pag_metodo == pag_metodo);

        if (pag_guid.HasValue)
            query = query.Where(x => x.pag_guid == pag_guid.Value);

        if (rev_id.HasValue)
            query = query.Where(x => x.rev_id == rev_id.Value);

        if (fecha_desde.HasValue)
            query = query.Where(x => x.pag_fecha_intento >= fecha_desde.Value);

        if (fecha_hasta.HasValue)
            query = query.Where(x => x.pag_fecha_intento <= fecha_hasta.Value);

        var total = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.pag_fecha_intento)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<PagoEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = total
        };
    }
}

