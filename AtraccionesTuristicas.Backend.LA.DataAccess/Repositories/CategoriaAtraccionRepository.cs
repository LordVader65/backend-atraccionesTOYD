using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class CategoriaAtraccionRepository : ICategoriaAtraccionRepository
{
    private readonly AtraccionesDbContext _context;

    public CategoriaAtraccionRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<CategoriaAtraccionEntity?> ObtenerPorIdAsync(int cat_id, int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.categoria_atraccion
            .AsNoTracking()
            .Include(x => x.categoria)
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.cat_id == cat_id && x.at_id == at_id, cancellationToken);
    }

    public async Task<CategoriaAtraccionEntity?> ObtenerPorActualizarAsync(int cat_id, int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.categoria_atraccion
            .Include(x => x.categoria)
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.cat_id == cat_id && x.at_id == at_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<CategoriaAtraccionEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.categoria_atraccion
            .AsNoTracking()
            .Include(x => x.categoria)
            .Include(x => x.atraccion)
            .Where(x => x.ca_estado == "A")
            .OrderBy(x => x.cat_id)
            .ThenBy(x => x.at_id)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(CategoriaAtraccionEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.categoria_atraccion.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(CategoriaAtraccionEntity entity, CancellationToken cancellationToken = default)
    {
        _context.categoria_atraccion.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int cat_id, int at_id, string usuario, CancellationToken cancellationToken = default)
    {
        var entity = await _context.categoria_atraccion
            .FirstOrDefaultAsync(x => x.cat_id == cat_id && x.at_id == at_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.ca_estado = "I";
    }
}