using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class CategoriaRepository : ICategoriaRepository
{
    private readonly AtraccionesDbContext _context;

    public CategoriaRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<CategoriaEntity?> ObtenerPorIdAsync(int cat_id, CancellationToken cancellationToken = default)
    {
        return await _context.categoria
            .AsNoTracking()
            .Include(x => x.categoria_padre)
            .FirstOrDefaultAsync(x => x.cat_id == cat_id, cancellationToken);
    }

    public async Task<CategoriaEntity?> ObtenerPorActualizarAsync(int cat_id, CancellationToken cancellationToken = default)
    {
        return await _context.categoria
            .Include(x => x.categoria_padre)
            .FirstOrDefaultAsync(x => x.cat_id == cat_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<CategoriaEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.categoria
            .AsNoTracking()
            .Include(x => x.categoria_padre)
            .Where(x => x.cat_estado == "A")
            .OrderBy(x => x.cat_nombre)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(CategoriaEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.categoria.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(CategoriaEntity entity, CancellationToken cancellationToken = default)
    {
        _context.categoria.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int cat_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.categoria
            .FirstOrDefaultAsync(x => x.cat_id == cat_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.cat_estado = "I";
        entity.cat_fecha_eliminacion = DateTime.UtcNow;
        entity.cat_usuario_eliminacion = usuario;
        entity.cat_ip_eliminacion = ip;
    }
}