using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class AtraccionRepository : IAtraccionRepository
{
    private readonly AtraccionesDbContext _context;

    public AtraccionRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<AtraccionEntity?> ObtenerPorIdAsync(int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.atraccion
            .AsNoTracking()
            .Include(x => x.destino)
            .FirstOrDefaultAsync(x => x.at_id == at_id, cancellationToken);
    }

    public async Task<AtraccionEntity?> ObtenerPorActualizarAsync(int at_id, CancellationToken cancellationToken = default)
    {
        return await _context.atraccion
            .Include(x => x.destino)
            .FirstOrDefaultAsync(x => x.at_id == at_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<AtraccionEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.atraccion
            .AsNoTracking()
            .Include(x => x.destino)
            .Where(x => x.at_estado == "A")
            .OrderBy(x => x.at_nombre)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(AtraccionEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.atraccion.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(AtraccionEntity entity, CancellationToken cancellationToken = default)
    {
        _context.atraccion.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int at_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.atraccion
            .FirstOrDefaultAsync(x => x.at_id == at_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.at_estado = "I";
        entity.at_fecha_eliminacion = DateTime.UtcNow;
        entity.at_usuario_eliminacion = usuario;
        entity.at_ip_eliminacion = ip;
    }

    public async Task<AtraccionEntity?> ObtenerPorGuidAsync(Guid at_guid, CancellationToken cancellationToken = default)
    {
        return await _context.atraccion
            .AsNoTracking()
            .Include(x => x.destino)
            .FirstOrDefaultAsync(x => x.at_guid == at_guid && x.at_estado == "A", cancellationToken);
    }

    public async Task<AtraccionEntity?> ObtenerPorGuidParaDetalleAsync(Guid at_guid, CancellationToken cancellationToken = default)
    {
        return await _context.atraccion
            .AsNoTracking()
            .Include(x => x.destino)
            .Include(x => x.tickets)
            .Include(x => x.imagen_atracciones)
                .ThenInclude(x => x.imagen)
            .Include(x => x.idioma_atracciones)
                .ThenInclude(x => x.idioma)
            .Include(x => x.categoria_atracciones)
                .ThenInclude(x => x.categoria)
            .Include(x => x.atraccion_incluyes)
                .ThenInclude(x => x.incluye)
            .FirstOrDefaultAsync(x => x.at_guid == at_guid && x.at_estado == "A", cancellationToken);
    }

    public async Task<IReadOnlyCollection<AtraccionEntity>> ListarPorCiudadAsync(string ciudad, CancellationToken cancellationToken = default)
    {
        ciudad = ciudad.Trim();

        var result = await _context.atraccion
            .AsNoTracking()
            .Include(x => x.destino)
            .Where(x =>
                x.at_estado == "A" &&
                x.destino != null &&
                EF.Functions.ILike(x.destino.des_nombre, $"%{ciudad}%"))
            .OrderBy(x => x.at_nombre)
            .ToListAsync(cancellationToken);

        return result;
    }
}
