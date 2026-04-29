using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Queries;

public class FacturaQueryRepository
{
    private readonly AtraccionesDbContext _context;

    public FacturaQueryRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<FacturaEntity>> BuscarAsync(
        string? fac_numero,
        int? rev_id,
        string? fac_estado,
        DateTime? fecha_desde,
        DateTime? fecha_hasta,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.facturas
            .AsNoTracking()
            .Include(x => x.reserva)
            .Include(x => x.datos_facturacion)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(fac_numero))
        {
            query = query.Where(x => EF.Functions.ILike(x.fac_numero, $"%{fac_numero.Trim()}%"));
        }

        if (rev_id.HasValue)
        {
            query = query.Where(x => x.rev_id == rev_id.Value);
        }

        if (!string.IsNullOrWhiteSpace(fac_estado))
        {
            query = query.Where(x => x.fac_estado == fac_estado);
        }

        if (fecha_desde.HasValue)
        {
            query = query.Where(x => x.fac_fecha_emision >= fecha_desde.Value);
        }

        if (fecha_hasta.HasValue)
        {
            query = query.Where(x => x.fac_fecha_emision <= fecha_hasta.Value);
        }

        var totalRecords = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.fac_fecha_emision)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<FacturaEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = totalRecords
        };
    }

    public async Task<PagedResult<FacturaEntity>> BuscarPorClienteAsync(
        int cli_id,
        string? fac_estado,
        DateTime? fecha_desde,
        DateTime? fecha_hasta,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.facturas
            .AsNoTracking()
            .Include(x => x.reserva)
                .ThenInclude(x => x.cliente)
            .Include(x => x.datos_facturacion)
            .Where(x => x.reserva.cli_id == cli_id)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(fac_estado))
        {
            query = query.Where(x => x.fac_estado == fac_estado);
        }

        if (fecha_desde.HasValue)
        {
            query = query.Where(x => x.fac_fecha_emision >= fecha_desde.Value);
        }

        if (fecha_hasta.HasValue)
        {
            query = query.Where(x => x.fac_fecha_emision <= fecha_hasta.Value);
        }

        var totalRecords = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.fac_fecha_emision)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<FacturaEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = totalRecords
        };
    }

    public async Task<FacturaEntity?> ObtenerDetallePorGuidAsync(Guid fac_guid, CancellationToken cancellationToken = default)
    {
        return await _context.facturas
            .AsNoTracking()
            .Include(x => x.reserva)
                .ThenInclude(x => x.cliente)
            .Include(x => x.datos_facturacion)
            .FirstOrDefaultAsync(x => x.fac_guid == fac_guid, cancellationToken);
    }

    public async Task<FacturaEntity?> ObtenerDetalleAsync(int fac_id, CancellationToken cancellationToken = default)
    {
        return await _context.facturas
            .AsNoTracking()
            .Include(x => x.reserva)
                .ThenInclude(x => x.cliente)
            .Include(x => x.datos_facturacion)
            .FirstOrDefaultAsync(x => x.fac_id == fac_id, cancellationToken);
    }
}