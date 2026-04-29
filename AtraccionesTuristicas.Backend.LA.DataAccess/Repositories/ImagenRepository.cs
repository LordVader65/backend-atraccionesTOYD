using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class ImagenRepository : IImagenRepository
{
    private readonly AtraccionesDbContext _context;

    public ImagenRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<ImagenEntity?> ObtenerPorIdAsync(int img_id, CancellationToken cancellationToken = default)
    {
        return await _context.imagen
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.img_id == img_id, cancellationToken);
    }

    public async Task<ImagenEntity?> ObtenerPorActualizarAsync(int img_id, CancellationToken cancellationToken = default)
    {
        return await _context.imagen
            .FirstOrDefaultAsync(x => x.img_id == img_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ImagenEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.imagen
            .AsNoTracking()
            .Where(x => x.img_estado == "A")
            .OrderBy(x => x.img_id)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(ImagenEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.imagen.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(ImagenEntity entity, CancellationToken cancellationToken = default)
    {
        _context.imagen.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int img_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.imagen
            .FirstOrDefaultAsync(x => x.img_id == img_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.img_estado = "I";
        entity.img_fecha_eliminacion = DateTime.UtcNow;
        entity.img_usuario_eliminacion = usuario;
        entity.img_ip_eliminacion = ip;
    }
}