using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class ReservaRepository : IReservaRepository
{
    private readonly AtraccionesDbContext _context;

    public ReservaRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<ReservaEntity?> ObtenerPorIdAsync(int rev_id, CancellationToken cancellationToken = default)
    {
        return await _context.reservas
            .AsNoTracking()
            .Include(x => x.cliente)
            .Include(x => x.horario)
            .FirstOrDefaultAsync(x => x.rev_id == rev_id, cancellationToken);
    }

    public async Task<ReservaEntity?> ObtenerPorGuidAsync(Guid rev_guid, CancellationToken cancellationToken = default)
    {
        return await _context.reservas
            .AsNoTracking()
            .Include(x => x.cliente)
            .Include(x => x.horario)
            .FirstOrDefaultAsync(x => x.rev_guid == rev_guid, cancellationToken);
    }

    public async Task<ReservaEntity?> ObtenerPorActualizarAsync(int rev_id, CancellationToken cancellationToken = default)
    {
        return await _context.reservas
            .Include(x => x.cliente)
            .Include(x => x.horario)
            .FirstOrDefaultAsync(x => x.rev_id == rev_id, cancellationToken);
    }

    public async Task<ReservaEntity?> ObtenerPorCodigoAsync(string rev_codigo, CancellationToken cancellationToken = default)
    {
        return await _context.reservas
            .AsNoTracking()
            .Include(x => x.cliente)
            .Include(x => x.horario)
            .FirstOrDefaultAsync(x => x.rev_codigo == rev_codigo, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ReservaEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.reservas
            .AsNoTracking()
            .Include(x => x.cliente)
            .Include(x => x.horario)
            .Where(x => x.rev_estado != "I")
            .OrderByDescending(x => x.rev_fecha_reserva_utc)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(ReservaEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.reservas.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(ReservaEntity entity, CancellationToken cancellationToken = default)
    {
        _context.reservas.Update(entity);
        return Task.CompletedTask;
    }

    public async Task CancelarAsync(int rev_id, string usuario, string ip, string motivo, CancellationToken cancellationToken = default)
    {
        var entity = await _context.reservas
            .FirstOrDefaultAsync(x => x.rev_id == rev_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.rev_estado = "C";
        entity.rev_fecha_cancelacion_utc = DateTime.UtcNow;
        entity.rev_usuario_cancelacion = usuario;
        entity.rev_ip_cancelacion = ip;
        entity.rev_motivo_cancelacion = motivo;
    }

    public async Task EliminarLogicoAsync(int rev_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.reservas
            .FirstOrDefaultAsync(x => x.rev_id == rev_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.rev_estado = "I";
        entity.rev_fecha_mod = DateTime.UtcNow;
        entity.rev_usuario_mod = usuario;
        entity.rev_ip_mod = ip;
    }
}
