using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class PagoRepository : IPagoRepository
{
    private readonly AtraccionesDbContext _context;

    public PagoRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<PagoEntity?> ObtenerPorIdAsync(int pag_id, CancellationToken cancellationToken = default)
    {
        return await _context.pagos
            .AsNoTracking()
            .Include(x => x.reserva)
            .FirstOrDefaultAsync(x => x.pag_id == pag_id, cancellationToken);
    }

    public async Task<PagoEntity?> ObtenerPorGuidAsync(Guid pag_guid, CancellationToken cancellationToken = default)
    {
        return await _context.pagos
            .AsNoTracking()
            .Include(x => x.reserva)
            .FirstOrDefaultAsync(x => x.pag_guid == pag_guid, cancellationToken);
    }

    public async Task<IReadOnlyCollection<PagoEntity>> ListarPorReservaAsync(int rev_id, CancellationToken cancellationToken = default)
    {
        return await _context.pagos
            .AsNoTracking()
            .Where(x => x.rev_id == rev_id)
            .OrderByDescending(x => x.pag_fecha_intento)
            .ToListAsync(cancellationToken);
    }

    public async Task InsertarAsync(PagoEntity entity, CancellationToken cancellationToken = default)
    {
        await _context.pagos.AddAsync(entity, cancellationToken);
    }
}

