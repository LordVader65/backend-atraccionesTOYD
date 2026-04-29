using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class ReservaDetalleRepository : IReservaDetalleRepository
{
    private readonly AtraccionesDbContext _context;

    public ReservaDetalleRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<ReservaDetalleEntity?> ObtenerPorIdAsync(int rdet_id, CancellationToken cancellationToken = default)
    {
        return await _context.reserva_detalle
            .AsNoTracking()
            .Include(x => x.reserva)
            .Include(x => x.ticket)
            .FirstOrDefaultAsync(x => x.rdet_id == rdet_id, cancellationToken);
    }

    public async Task<ReservaDetalleEntity?> ObtenerPorActualizarAsync(int rdet_id, CancellationToken cancellationToken = default)
    {
        return await _context.reserva_detalle
            .Include(x => x.reserva)
            .Include(x => x.ticket)
            .FirstOrDefaultAsync(x => x.rdet_id == rdet_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ReservaDetalleEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.reserva_detalle
            .AsNoTracking()
            .Include(x => x.reserva)
            .Include(x => x.ticket)
            .Where(x => x.rdet_estado == "A")
            .OrderBy(x => x.rdet_id)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task<IReadOnlyCollection<ReservaDetalleEntity>> ListarPorReservaAsync(int rev_id, CancellationToken cancellationToken = default)
    {
        var result = await _context.reserva_detalle
            .AsNoTracking()
            .Include(x => x.ticket)
            .Where(x => x.rev_id == rev_id && x.rdet_estado == "A")
            .OrderBy(x => x.rdet_id)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(ReservaDetalleEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.reserva_detalle.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(ReservaDetalleEntity entity, CancellationToken cancellationToken = default)
    {
        _context.reserva_detalle.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int rdet_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.reserva_detalle
            .FirstOrDefaultAsync(x => x.rdet_id == rdet_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.rdet_estado = "I";
    }
}