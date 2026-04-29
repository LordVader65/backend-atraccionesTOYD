using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class ReseniaRepository : IReseniaRepository
{
    private readonly AtraccionesDbContext _context;

    public ReseniaRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<ReseniaEntity?> ObtenerPorIdAsync(int rsn_id, CancellationToken cancellationToken = default)
    {
        return await _context.resenia
            .AsNoTracking()
            .Include(x => x.atraccion)
            .Include(x => x.reserva)
            .FirstOrDefaultAsync(x => x.rsn_id == rsn_id, cancellationToken);
    }

    public async Task<ReseniaEntity?> ObtenerPorActualizarAsync(int rsn_id, CancellationToken cancellationToken = default)
    {
        return await _context.resenia
            .Include(x => x.atraccion)
            .Include(x => x.reserva)
            .FirstOrDefaultAsync(x => x.rsn_id == rsn_id, cancellationToken);
    }

    public async Task<ReseniaEntity?> ObtenerPorReservaIdAsync(int rev_id, CancellationToken cancellationToken = default)
    {
        return await _context.resenia
            .AsNoTracking()
            .Include(x => x.atraccion)
            .Include(x => x.reserva)
            .FirstOrDefaultAsync(x => x.rev_id == rev_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ReseniaEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.resenia
            .AsNoTracking()
            .Include(x => x.atraccion)
            .Include(x => x.reserva)
            .Where(x => x.rsn_estado == "A")
            .OrderByDescending(x => x.rsn_fecha_creacion)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(ReseniaEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.resenia.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(ReseniaEntity entity, CancellationToken cancellationToken = default)
    {
        _context.resenia.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int rsn_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.resenia
            .FirstOrDefaultAsync(x => x.rsn_id == rsn_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.rsn_estado = "I";
        entity.rsn_fecha_eliminacion = DateTime.UtcNow;
        entity.rsn_usuario_eliminacion = usuario;
        entity.rsn_ip_eliminacion = ip;
    }
}