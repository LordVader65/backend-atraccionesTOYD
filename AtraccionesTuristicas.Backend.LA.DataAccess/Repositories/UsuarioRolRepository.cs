using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class UsuarioRolRepository : IUsuarioRolRepository
{
    private readonly AtraccionesDbContext _context;

    public UsuarioRolRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<UsuarioRolEntity?> ObtenerPorIdAsync(int usu_rol_id, CancellationToken cancellationToken = default)
    {
        return await _context.usuarioxroles
            .AsNoTracking()
            .Include(x => x.usuario)
            .Include(x => x.rol)
            .FirstOrDefaultAsync(x => x.usu_rol_id == usu_rol_id, cancellationToken);
    }

    public async Task<UsuarioRolEntity?> ObtenerPorActualizarAsync(int usu_rol_id, CancellationToken cancellationToken = default)
    {
        return await _context.usuarioxroles
            .Include(x => x.usuario)
            .Include(x => x.rol)
            .FirstOrDefaultAsync(x => x.usu_rol_id == usu_rol_id, cancellationToken);
    }

    public async Task<UsuarioRolEntity?> ObtenerPorUsuarioRolAsync(int usu_id, int rol_id, CancellationToken cancellationToken = default)
    {
        return await _context.usuarioxroles
            .AsNoTracking()
            .Include(x => x.usuario)
            .Include(x => x.rol)
            .FirstOrDefaultAsync(x => x.usu_id == usu_id && x.rol_id == rol_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<UsuarioRolEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.usuarioxroles
            .AsNoTracking()
            .Include(x => x.usuario)
            .Include(x => x.rol)
            .Where(x => x.usu_rol_estado == "A")
            .OrderBy(x => x.usu_rol_id)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task<IReadOnlyCollection<UsuarioRolEntity>> ListarPorUsuarioAsync(int usu_id, CancellationToken cancellationToken = default)
    {
        var result = await _context.usuarioxroles
            .AsNoTracking()
            .Include(x => x.rol)
            .Where(x => x.usu_id == usu_id && x.usu_rol_estado == "A")
            .OrderBy(x => x.usu_rol_id)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(UsuarioRolEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.usuarioxroles.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(UsuarioRolEntity entity, CancellationToken cancellationToken = default)
    {
        _context.usuarioxroles.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int usu_rol_id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.usuarioxroles
            .FirstOrDefaultAsync(x => x.usu_rol_id == usu_rol_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.usu_rol_estado = "I";
    }
}
