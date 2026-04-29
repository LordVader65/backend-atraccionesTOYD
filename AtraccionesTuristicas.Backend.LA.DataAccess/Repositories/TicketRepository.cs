using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AtraccionesDbContext _context;

    public TicketRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<TicketEntity?> ObtenerPorIdAsync(int tck_id, CancellationToken cancellationToken = default)
    {
        return await _context.ticket
            .AsNoTracking()
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.tck_id == tck_id, cancellationToken);
    }

    public async Task<TicketEntity?> ObtenerPorActualizarAsync(int tck_id, CancellationToken cancellationToken = default)
    {
        return await _context.ticket
            .Include(x => x.atraccion)
            .FirstOrDefaultAsync(x => x.tck_id == tck_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<TicketEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.ticket
            .AsNoTracking()
            .Include(x => x.atraccion)
            .Where(x => x.tck_estado == "A")
            .OrderBy(x => x.tck_titulo)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task<IReadOnlyCollection<TicketEntity>> ListarPorAtraccionAsync(int at_id, CancellationToken cancellationToken = default)
    {
        var result = await _context.ticket
            .AsNoTracking()
            .Include(x => x.atraccion)
            .Where(x => x.at_id == at_id && x.tck_estado == "A")
            .OrderBy(x => x.tck_titulo)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(TicketEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.ticket.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(TicketEntity entity, CancellationToken cancellationToken = default)
    {
        _context.ticket.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int tck_id, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var entity = await _context.ticket
            .FirstOrDefaultAsync(x => x.tck_id == tck_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.tck_estado = "I";
        entity.tck_fecha_eliminacion = DateTime.UtcNow;
        entity.tck_usuario_eliminacion = usuario;
        entity.tck_ip_eliminacion = ip;
    }
}
