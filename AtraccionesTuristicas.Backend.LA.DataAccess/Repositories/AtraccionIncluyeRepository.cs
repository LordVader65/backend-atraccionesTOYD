using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class AtraccionIncluyeRepository : IAtraccionIncluyeRepository
{
    private readonly AtraccionesDbContext _context;

    public AtraccionIncluyeRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<AtraccionIncluyeEntity?> ObtenerPorIdAsync(int inc_id, int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.atraccion_incluye
            .AsNoTracking()
            .Include(x => x.incluye)
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.inc_id == inc_id && x.at_id == at_id, cancellationToken);
    }

    public async Task<AtraccionIncluyeEntity?> ObtenerPorActualizarAsync(int inc_id, int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.atraccion_incluye
            .Include(x => x.incluye)
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.inc_id == inc_id && x.at_id == at_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<AtraccionIncluyeEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.atraccion_incluye
            .AsNoTracking()
            .Include(x => x.incluye)
            .Include(x => x.atraccion)
            .Where(x => x.ai_estado == "A")
            .OrderBy(x => x.inc_id)
            .ThenBy(x => x.at_id)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(AtraccionIncluyeEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.atraccion_incluye.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(AtraccionIncluyeEntity entity, CancellationToken cancellationToken = default)
    {
        _context.atraccion_incluye.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int inc_id, int at_id, string usuario, CancellationToken cancellationToken = default)
    {
        var entity = await _context.atraccion_incluye
            .FirstOrDefaultAsync(x => x.inc_id == inc_id && x.at_id == at_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.ai_estado = "I";
    }
}
