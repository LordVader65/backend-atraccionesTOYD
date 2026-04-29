using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Queries;

public class AtraccionQueryRepository
{
    private readonly AtraccionesDbContext _context;

    public AtraccionQueryRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<AtraccionEntity>> BuscarAsync(
        string? texto,
        int? des_id,
        bool? at_disponible,
        string? at_estado,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.atraccion
            .AsNoTracking()
            .Include(x => x.destino)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            texto = texto.Trim();

            query = query.Where(x =>
                EF.Functions.ILike(x.at_nombre, $"%{texto}%") ||
                (x.at_descripcion != null && EF.Functions.ILike(x.at_descripcion, $"%{texto}%")) ||
                (x.at_direccion != null && EF.Functions.ILike(x.at_direccion, $"%{texto}%")) ||
                (x.at_punto_encuentro != null && EF.Functions.ILike(x.at_punto_encuentro, $"%{texto}%")));
        }

        if (des_id.HasValue)
        {
            query = query.Where(x => x.des_id == des_id.Value);
        }

        if (at_disponible.HasValue)
        {
            query = query.Where(x => x.at_disponible == at_disponible.Value);
        }

        if (!string.IsNullOrWhiteSpace(at_estado))
        {
            query = query.Where(x => x.at_estado == at_estado);
        }

        var totalRecords = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.at_nombre)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<AtraccionEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = totalRecords
        };
    }

    public async Task<AtraccionEntity?> ObtenerDetalleAsync(int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.atraccion
            .AsNoTracking()
            .Include(x => x.destino)
            .Include(x => x.tickets)
            .Include(x => x.imagen_atracciones)
                .ThenInclude(x => x.imagen)
            .Include(x => x.idioma_atracciones)
                .ThenInclude(x => x.idioma)
            .Include(x => x.categoria_atracciones)
                .ThenInclude(x => x.categoria)
            .Include(x => x.atraccion_incluyes)
                .ThenInclude(x => x.incluye)
            .FirstOrDefaultAsync(x => x.at_id == at_id, cancellationToken);
    }

    public async Task<AtraccionEntity?> ObtenerDetallePorGuidAsync(Guid at_guid, CancellationToken cancellationToken = default)
    {
        return await _context.atraccion
            .AsNoTracking()
            .Include(x => x.destino)
            .Include(x => x.tickets)
            .Include(x => x.imagen_atracciones)
                .ThenInclude(x => x.imagen)
            .Include(x => x.idioma_atracciones)
                .ThenInclude(x => x.idioma)
            .Include(x => x.categoria_atracciones)
                .ThenInclude(x => x.categoria)
            .Include(x => x.atraccion_incluyes)
                .ThenInclude(x => x.incluye)
            .FirstOrDefaultAsync(x => x.at_guid == at_guid && x.at_estado == "A", cancellationToken);
    }
}
