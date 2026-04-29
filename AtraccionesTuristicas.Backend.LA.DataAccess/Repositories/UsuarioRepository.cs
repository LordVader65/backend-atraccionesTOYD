using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly AtraccionesDbContext _context;

    public UsuarioRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<UsuarioEntity?> ObtenerPorIdAsync(int usu_id, CancellationToken cancellationToken = default)
    {
        return await _context.usuario
            .AsNoTracking()
            .Include(x => x.usuario_roles)
                .ThenInclude(ur => ur.rol)
            .FirstOrDefaultAsync(x => x.usu_id == usu_id, cancellationToken);
    }

    public async Task<UsuarioEntity?> ObtenerPorActualizarAsync(int usu_id, CancellationToken cancellationToken = default)
    {
        return await _context.usuario
            .Include(x => x.usuario_roles)
                .ThenInclude(ur => ur.rol)
            .FirstOrDefaultAsync(x => x.usu_id == usu_id, cancellationToken);
    }

    public async Task<UsuarioEntity?> ObtenerPorLoginAsync(string usu_login, CancellationToken cancellationToken = default)
    {
        var loginNormalizado = (usu_login ?? string.Empty).Trim().ToLower();

        return await _context.usuario
            .AsNoTracking()
            .Include(x => x.usuario_roles)
                .ThenInclude(ur => ur.rol)
            .FirstOrDefaultAsync(x => x.usu_login.ToLower() == loginNormalizado, cancellationToken);
    }

    public async Task<IReadOnlyCollection<UsuarioEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.usuario
            .AsNoTracking()
            .Where(x => x.usu_estado == "A")
            .OrderBy(x => x.usu_login)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(UsuarioEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.usuario.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(UsuarioEntity entity, CancellationToken cancellationToken = default)
    {
        _context.usuario.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int usu_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.usuario
            .FirstOrDefaultAsync(x => x.usu_id == usu_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.usu_estado = "I";
        entity.usu_fecha_eliminacion = DateTime.UtcNow;
        entity.usu_usuario_eliminacion = usuario;
        entity.usu_ip_eliminacion = ip;
    }
}
