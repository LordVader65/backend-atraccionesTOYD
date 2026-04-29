using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class DestinoRepository : IDestinoRepository
{
    private readonly AtraccionesDbContext _context;

    public DestinoRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<DestinoEntity?> ObtenerPorIdAsync(int des_id, CancellationToken cancellationToken = default)
    {
        return await _context.destino
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.des_id == des_id, cancellationToken);
    }

    public async Task<DestinoEntity?> ObtenerPorActualizarAsync(int des_id, CancellationToken cancellationToken = default)
    {
        return await _context.destino
            .FirstOrDefaultAsync(x => x.des_id == des_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<DestinoEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.destino
            .AsNoTracking()
            .Where(x => x.des_estado == "A")
            .OrderBy(x => x.des_pais)
            .ThenBy(x => x.des_nombre)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(DestinoEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.destino.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(DestinoEntity entity, CancellationToken cancellationToken = default)
    {
        _context.destino.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int des_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.destino
            .FirstOrDefaultAsync(x => x.des_id == des_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.des_estado = "I";
        entity.des_fecha_eliminacion = DateTime.UtcNow;
        entity.des_usuario_eliminacion = usuario;
        entity.des_ip_eliminacion = ip;
    }
}