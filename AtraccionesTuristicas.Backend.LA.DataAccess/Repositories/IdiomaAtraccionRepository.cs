using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class IdiomaAtraccionRepository : IIdiomaAtraccionRepository
{
    private readonly AtraccionesDbContext _context;

    public IdiomaAtraccionRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<IdiomaAtraccionEntity?> ObtenerPorIdAsync(int id_id, int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.idioma_atraccion
            .AsNoTracking()
            .Include(x => x.idioma)
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.id_id == id_id && x.at_id == at_id, cancellationToken);
    }

    public async Task<IdiomaAtraccionEntity?> ObtenerPorActualizarAsync(int id_id, int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.idioma_atraccion
            .Include(x => x.idioma)
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.id_id == id_id && x.at_id == at_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<IdiomaAtraccionEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.idioma_atraccion
            .AsNoTracking()
            .Include(x => x.idioma)
            .Include(x => x.atraccion)
            .Where(x => x.ia_estado == "A")
            .OrderBy(x => x.id_id)
            .ThenBy(x => x.at_id)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(IdiomaAtraccionEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.idioma_atraccion.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(IdiomaAtraccionEntity entity, CancellationToken cancellationToken = default)
    {
        _context.idioma_atraccion.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int id_id, int at_id, string usuario, CancellationToken cancellationToken = default)
    {
        var entity = await _context.idioma_atraccion
            .FirstOrDefaultAsync(x => x.id_id == id_id && x.at_id == at_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.ia_estado = "I";
    }
}