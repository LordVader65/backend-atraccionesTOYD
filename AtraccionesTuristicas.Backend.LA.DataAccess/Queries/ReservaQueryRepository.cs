using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Queries;

public class ReservaQueryRepository
{
    private readonly AtraccionesDbContext _context;

    public ReservaQueryRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ReservaEntity>> BuscarAsync(
        string? rev_codigo,
        int? cli_id,
        int? hor_id,
        string? rev_estado,
        DateTime? fecha_desde_utc,
        DateTime? fecha_hasta_utc,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.reservas
            .AsNoTracking()
            .Include(x => x.cliente)
            .Include(x => x.horario)
                .ThenInclude(x => x.atraccion)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(rev_codigo))
        {
            query = query.Where(x => EF.Functions.ILike(x.rev_codigo, $"%{rev_codigo.Trim()}%"));
        }

        if (cli_id.HasValue)
        {
            query = query.Where(x => x.cli_id == cli_id.Value);
        }

        if (hor_id.HasValue)
        {
            query = query.Where(x => x.hor_id == hor_id.Value);
        }

        if (!string.IsNullOrWhiteSpace(rev_estado))
        {
            query = query.Where(x => x.rev_estado == rev_estado);
        }

        if (fecha_desde_utc.HasValue)
        {
            query = query.Where(x => x.rev_fecha_reserva_utc >= fecha_desde_utc.Value);
        }

        if (fecha_hasta_utc.HasValue)
        {
            query = query.Where(x => x.rev_fecha_reserva_utc <= fecha_hasta_utc.Value);
        }

        var totalRecords = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.rev_fecha_reserva_utc)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<ReservaEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = totalRecords
        };
    }

    public async Task<ReservaEntity?> ObtenerDetalleAsync(int rev_id, CancellationToken cancellationToken = default)
    {
        return await _context.reservas
            .AsNoTracking()
            .Include(x => x.cliente)
                .ThenInclude(x => x.usuario)
            .Include(x => x.horario)
                .ThenInclude(x => x.atraccion)
            .Include(x => x.reserva_detalles)
                .ThenInclude(x => x.ticket)
            .Include(x => x.facturas)
            .ThenInclude(x => x.datos_facturacion)
            .Include(x => x.pagos)
            .Include(x => x.reserva_estado_historial)
            .Include(x => x.resenias)
            .FirstOrDefaultAsync(x => x.rev_id == rev_id, cancellationToken);
    }

    public async Task<ReservaEntity?> ObtenerDetallePorGuidAsync(Guid rev_guid, CancellationToken cancellationToken = default)
    {
        return await _context.reservas
            .AsNoTracking()
            .Include(x => x.cliente)
                .ThenInclude(x => x.usuario)
            .Include(x => x.horario)
                .ThenInclude(x => x.atraccion)
            .Include(x => x.reserva_detalles)
                .ThenInclude(x => x.ticket)
            .Include(x => x.facturas)
            .ThenInclude(x => x.datos_facturacion)
            .Include(x => x.pagos)
            .Include(x => x.reserva_estado_historial)
            .Include(x => x.resenias)
            .FirstOrDefaultAsync(x => x.rev_guid == rev_guid, cancellationToken);
    }
}