using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Common;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Queries;

public class ClienteQueryRepository
{
    private readonly AtraccionesDbContext _context;

    public ClienteQueryRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ClienteEntity>> BuscarAsync(
        string? texto,
        string? cli_tipo_identificacion,
        string? cli_estado,
        int page_number,
        int page_size,
        CancellationToken cancellationToken = default)
    {
        page_number = page_number <= 0 ? 1 : page_number;
        page_size = page_size <= 0 ? 10 : page_size;

        var query = _context.clientes
            .AsNoTracking()
            .Include(x => x.usuario)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            texto = texto.Trim();

            query = query.Where(x =>
                (x.cli_nombres != null && EF.Functions.ILike(x.cli_nombres, $"%{texto}%")) ||
                (x.cli_apellidos != null && EF.Functions.ILike(x.cli_apellidos, $"%{texto}%")) ||
                (x.cli_razon_social != null && EF.Functions.ILike(x.cli_razon_social, $"%{texto}%")) ||
                EF.Functions.ILike(x.cli_numero_identificacion, $"%{texto}%") ||
                EF.Functions.ILike(x.cli_correo, $"%{texto}%"));
        }

        if (!string.IsNullOrWhiteSpace(cli_tipo_identificacion))
        {
            query = query.Where(x => x.cli_tipo_identificacion == cli_tipo_identificacion);
        }

        if (!string.IsNullOrWhiteSpace(cli_estado))
        {
            query = query.Where(x => x.cli_estado == cli_estado);
        }

        var totalRecords = await query.LongCountAsync(cancellationToken);

        var items = await query
            .OrderBy(x => x.cli_apellidos)
            .ThenBy(x => x.cli_nombres)
            .Skip((page_number - 1) * page_size)
            .Take(page_size)
            .ToListAsync(cancellationToken);

        return new PagedResult<ClienteEntity>
        {
            items = items,
            page_number = page_number,
            page_size = page_size,
            total_records = totalRecords
        };
    }

    public async Task<ClienteEntity?> ObtenerDetalleAsync(int cli_id, CancellationToken cancellationToken = default)
    {
        return await _context.clientes
            .AsNoTracking()
            .Include(x => x.usuario)
            .Include(x => x.reservas)
            .FirstOrDefaultAsync(x => x.cli_id == cli_id, cancellationToken);
    }
}
