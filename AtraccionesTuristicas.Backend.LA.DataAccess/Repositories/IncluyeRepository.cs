using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class IncluyeRepository : IIncluyeRepository
{
    private readonly AtraccionesDbContext _context;

    public IncluyeRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<IncluyeEntity?> ObtenerPorIdAsync(int inc_id, CancellationToken cancellationToken = default)
    {
        return await _context.incluye
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.inc_id == inc_id, cancellationToken);
    }

    public async Task<IncluyeEntity?> ObtenerPorActualizarAsync(int inc_id, CancellationToken cancellationToken = default)
    {
        return await _context.incluye
            .FirstOrDefaultAsync(x => x.inc_id == inc_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<IncluyeEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.incluye
            .AsNoTracking()
            .Where(x => x.inc_estado == "A")
            .OrderBy(x => x.inc_descripcion)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(IncluyeEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.incluye.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(IncluyeEntity entity, CancellationToken cancellationToken = default)
    {
        _context.incluye.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int inc_id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.incluye
            .FirstOrDefaultAsync(x => x.inc_id == inc_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.inc_estado = "I";
    }
}