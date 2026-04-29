using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class HorarioRepository : IHorarioRepository
{
    private readonly AtraccionesDbContext _context;

    public HorarioRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<HorarioEntity?> ObtenerPorIdAsync(int hor_id, CancellationToken cancellationToken = default)
    {
        return await _context.horario
            .AsNoTracking()
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.hor_id == hor_id, cancellationToken);
    }

    public async Task<HorarioEntity?> ObtenerPorActualizarAsync(int hor_id, CancellationToken cancellationToken = default)
    {
        return await _context.horario
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.hor_id == hor_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<HorarioEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.horario
            .AsNoTracking()
            .Include(x => x.atraccion)
            .Where(x => x.hor_estado == "A")
            .OrderBy(x => x.hor_fecha)
            .ThenBy(x => x.hor_hora_inicio)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task<IReadOnlyCollection<HorarioEntity>> ListarPorAtraccionAsync(int at_id, CancellationToken cancellationToken = default)
    {
        var result = await _context.horario
            .AsNoTracking()
            .Include(x => x.atraccion)
            .Where(x => x.at_id == at_id && x.hor_estado == "A")
            .OrderBy(x => x.hor_fecha)
            .ThenBy(x => x.hor_hora_inicio)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(HorarioEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.horario.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(HorarioEntity entity, CancellationToken cancellationToken = default)
    {
        _context.horario.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int hor_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.horario
            .FirstOrDefaultAsync(x => x.hor_id == hor_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.hor_estado = "I";
        entity.hor_fecha_eliminacion = DateTime.UtcNow;
        entity.hor_usuario_eliminacion = usuario;
        entity.hor_ip_eliminacion = ip;
    }
}