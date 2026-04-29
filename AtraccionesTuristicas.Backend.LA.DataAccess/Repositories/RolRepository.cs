using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class RolRepository : IRolRepository
{
    private readonly AtraccionesDbContext _context;

    public RolRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<RolEntity?> ObtenerPorIdAsync(int rol_id, CancellationToken cancellationToken = default)
    {
        return await _context.roles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.rol_id == rol_id, cancellationToken);
    }

    public async Task<RolEntity?> ObtenerPorActualizarAsync(int rol_id, CancellationToken cancellationToken = default)
    {
        return await _context.roles
            .FirstOrDefaultAsync(x => x.rol_id == rol_id, cancellationToken);
    }

    public async Task<RolEntity?> ObtenerPorDescripcionAsync(string rol_descripcion, CancellationToken cancellationToken = default)
    {
        return await _context.roles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.rol_descripcion == rol_descripcion, cancellationToken);
    }

    public async Task<IReadOnlyCollection<RolEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.roles
            .AsNoTracking()
            .Where(x => x.rol_estado == "A")
            .OrderBy(x => x.rol_descripcion)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(RolEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.roles.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(RolEntity entity, CancellationToken cancellationToken = default)
    {
        _context.roles.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int rol_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.roles
            .FirstOrDefaultAsync(x => x.rol_id == rol_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.rol_estado = "I";
        entity.rol_fecha_eliminacion = DateTime.UtcNow;
        entity.rol_usuario_eliminacion = usuario;
        entity.rol_ip_eliminacion = ip;
    }
}
