using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class FacturaRepository : IFacturaRepository
{
    private readonly AtraccionesDbContext _context;

    public FacturaRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<FacturaEntity?> ObtenerPorIdAsync(int fac_id, CancellationToken cancellationToken = default)
    {
        return await _context.facturas
            .AsNoTracking()
            .Include(x => x.reserva)
            .FirstOrDefaultAsync(x => x.fac_id == fac_id, cancellationToken);
    }

    public async Task<FacturaEntity?> ObtenerPorGuidAsync(Guid fac_guid, CancellationToken cancellationToken = default)
    {
        return await _context.facturas
            .AsNoTracking()
            .Include(x => x.reserva)
            .FirstOrDefaultAsync(x => x.fac_guid == fac_guid, cancellationToken);
    }

    public async Task<FacturaEntity?> ObtenerPorActualizarAsync(int fac_id, CancellationToken cancellationToken = default)
    {
        return await _context.facturas
            .Include(x => x.reserva)
            .FirstOrDefaultAsync(x => x.fac_id == fac_id, cancellationToken);
    }

    public async Task<FacturaEntity?> ObtenerPorNumeroAsync(string fac_numero, CancellationToken cancellationToken = default)
    {
        return await _context.facturas
            .AsNoTracking()
            .Include(x => x.reserva)
            .FirstOrDefaultAsync(x => x.fac_numero == fac_numero, cancellationToken);
    }

    public async Task<FacturaEntity?> ObtenerPorReservaIdAsync(int rev_id, CancellationToken cancellationToken = default)
    {
        return await _context.facturas
            .AsNoTracking()
            .Include(x => x.reserva)
            .FirstOrDefaultAsync(x => x.rev_id == rev_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<FacturaEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.facturas
            .AsNoTracking()
            .Include(x => x.reserva)
            .Where(x => x.fac_estado == "A")
            .OrderByDescending(x => x.fac_fecha_emision)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(FacturaEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.facturas.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(FacturaEntity entity, CancellationToken cancellationToken = default)
    {
        _context.facturas.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarLogicoAsync(int fac_id, string usuario, string ip, string motivo, CancellationToken cancellationToken = default)
    {
        var entity = await _context.facturas
            .FirstOrDefaultAsync(x => x.fac_id == fac_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        entity.fac_estado = "I";
        entity.fac_fecha_eliminacion = DateTime.UtcNow;
        entity.fac_usuario_eliminacion = usuario;
        entity.fac_ip_eliminacion = ip;
        entity.fac_motivo_inhabilitacion = motivo;
    }
}