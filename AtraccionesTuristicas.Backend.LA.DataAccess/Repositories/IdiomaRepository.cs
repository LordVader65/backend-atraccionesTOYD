using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class IdiomaRepository : IIdiomaRepository
{
    private readonly AtraccionesDbContext _context;

    public IdiomaRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<IdiomaEntity?> ObtenerPorIdAsync(int id_id, CancellationToken cancellationToken = default)
    {
        return await _context.idioma
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.id_id == id_id, cancellationToken);
    }

    public async Task<IdiomaEntity?> ObtenerPorActualizarAsync(int id_id, CancellationToken cancellationToken = default)
    {
        return await _context.idioma
            .FirstOrDefaultAsync(x => x.id_id == id_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<IdiomaEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.idioma
            .AsNoTracking()
            .Where(x => x.id_estado == "A")
            .OrderBy(x => x.id_descripcion)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(IdiomaEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.idioma.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(IdiomaEntity entity, CancellationToken cancellationToken = default)
    {
        _context.idioma.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int id_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.idioma
            .FirstOrDefaultAsync(x => x.id_id == id_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.id_estado = "I";
    }
}
