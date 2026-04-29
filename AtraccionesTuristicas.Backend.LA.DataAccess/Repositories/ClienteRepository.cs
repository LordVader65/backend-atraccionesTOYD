using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly AtraccionesDbContext _context;

    public ClienteRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<ClienteEntity?> ObtenerPorIdAsync(int cli_id, CancellationToken cancellationToken = default)
    {
        return await _context.clientes
            .AsNoTracking()
            .Include(x => x.usuario)
            .FirstOrDefaultAsync(x => x.cli_id == cli_id, cancellationToken);
    }

    public async Task<ClienteEntity?> ObtenerPorGuidAsync(Guid cli_guid, CancellationToken cancellationToken = default)
    {
        return await _context.clientes
            .AsNoTracking()
            .Include(x => x.usuario)
            .FirstOrDefaultAsync(x => x.cli_guid == cli_guid, cancellationToken);
    }

    public async Task<ClienteEntity?> ObtenerPorActualizarAsync(int cli_id, CancellationToken cancellationToken = default)
    {
        return await _context.clientes
            .Include(x => x.usuario)
            .FirstOrDefaultAsync(x => x.cli_id == cli_id, cancellationToken);
    }

    public async Task<ClienteEntity?> ObtenerPorNumeroIdentificacionAsync(string cli_numero_identificacion, CancellationToken cancellationToken = default)
    {
        return await _context.clientes
            .AsNoTracking()
            .Include(x => x.usuario)
            .FirstOrDefaultAsync(x => x.cli_numero_identificacion == cli_numero_identificacion, cancellationToken);
    }

    public async Task<IReadOnlyCollection<ClienteEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.clientes
            .AsNoTracking()
            .Include(x => x.usuario)
            .Where(x => x.cli_estado == "A")
            .OrderBy(x => x.cli_apellidos)
            .ThenBy(x => x.cli_nombres)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(ClienteEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.clientes.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(ClienteEntity entity, CancellationToken cancellationToken = default)
    {
        _context.clientes.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int cli_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.clientes
            .FirstOrDefaultAsync(x => x.cli_id == cli_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.cli_estado = "I";
        entity.cli_fecha_eliminacion = DateTime.UtcNow;
        entity.cli_usuario_eliminacion = usuario;
        entity.cli_ip_eliminacion = ip;
    }
}