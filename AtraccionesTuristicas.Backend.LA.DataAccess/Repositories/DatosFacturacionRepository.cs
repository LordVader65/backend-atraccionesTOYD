using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class DatosFacturacionRepository : IDatosFacturacionRepository
{
    private readonly AtraccionesDbContext _context;

    public DatosFacturacionRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<DatosFacturacionEntity?> ObtenerPorIdAsync(int dfac_id, CancellationToken cancellationToken = default)
    {
        return await _context.datos_facturacion
            .AsNoTracking()
            .Include(x => x.factura)
            .FirstOrDefaultAsync(x => x.dfac_id == dfac_id, cancellationToken);
    }

    public async Task<DatosFacturacionEntity?> ObtenerPorActualizarAsync(int dfac_id, CancellationToken cancellationToken = default)
    {
        return await _context.datos_facturacion
            .Include(x => x.factura)
            .FirstOrDefaultAsync(x => x.dfac_id == dfac_id, cancellationToken);
    }

    public async Task<DatosFacturacionEntity?> ObtenerPorFacturaIdAsync(int fac_id, CancellationToken cancellationToken = default)
    {
        return await _context.datos_facturacion
            .AsNoTracking()
            .Include(x => x.factura)
            .FirstOrDefaultAsync(x => x.fac_id == fac_id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<DatosFacturacionEntity>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var result = await _context.datos_facturacion
            .AsNoTracking()
            .Include(x => x.factura)
            .OrderBy(x => x.dfac_id)
            .ToListAsync(cancellationToken);

        return result;
    }

    public async Task InsertarAsync(DatosFacturacionEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.datos_facturacion.AddAsync(entity, cancellationToken);
    }

    public Task ActualizarAsync(DatosFacturacionEntity entity, CancellationToken cancellationToken = default)
    {
        _context.datos_facturacion.Update(entity);
        return Task.CompletedTask;
    }

    public async Task EliminarAsync(int dfac_id, CancellationToken cancellationToken = default)
    {
        var entity = await _context.datos_facturacion
            .FirstOrDefaultAsync(x => x.dfac_id == dfac_id, cancellationToken);

        if (entity is null)
        {
            return;
        }

        _context.datos_facturacion.Remove(entity);
    }
}