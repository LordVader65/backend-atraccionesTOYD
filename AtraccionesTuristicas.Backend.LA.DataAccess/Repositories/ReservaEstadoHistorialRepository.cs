using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class ReservaEstadoHistorialRepository : IReservaEstadoHistorialRepository
{
    private readonly AtraccionesDbContext _context;

    public ReservaEstadoHistorialRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyCollection<ReservaEstadoHistorialEntity>> ListarPorReservaAsync(int rev_id, CancellationToken cancellationToken = default)
    {
        return await _context.reserva_estado_historial
            .AsNoTracking()
            .Where(x => x.rev_id == rev_id)
            .OrderByDescending(x => x.reh_fecha_utc)
            .ToListAsync(cancellationToken);
    }
}

