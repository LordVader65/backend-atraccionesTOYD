using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class ImagenAtraccionRepository : IImagenAtraccionRepository
{
    private readonly AtraccionesDbContext _context;

    public ImagenAtraccionRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<ImagenAtraccionEntity?> ObtenerPorIdAsync(int img_id, int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.imagen_atraccion
            .AsNoTracking()
            .Include(x => x.imagen)
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.img_id == img_id && x.at_id == at_id, cancellationToken);
    }

    public async Task<ImagenAtraccionEntity?> ObtenerPorActualizarAsync(int img_id, int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.imagen_atraccion
            .Include(x => x.imagen)
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.img_id == img_id && x.at_id == at_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ImagenAtraccionEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.imagen_atraccion
            .AsNoTracking()
            .Include(x => x.imagen)
            .Include(x => x.atraccion)
            .Where(x => x.ima_estado == "A")
            .OrderBy(x => x.img_id)
            .ThenBy(x => x.at_id)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(ImagenAtraccionEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.imagen_atraccion.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(ImagenAtraccionEntity entity, CancellationToken cancellationToken = default)
    {
        _context.imagen_atraccion.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int img_id, int at_id, string usuario, CancellationToken cancellationToken = default)
    {
        var entity = await _context.imagen_atraccion
            .FirstOrDefaultAsync(x => x.img_id == img_id && x.at_id == at_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.ima_estado = "I";
    }
}
