using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IReservaDetalleRepository
{
    Task<ReservaDetalleEntity?> ObtenerPorIdAsync(int rdet_id, CancellationToken cancellationToken = default);
    Task<ReservaDetalleEntity?> ObtenerPorActualizarAsync(int rdet_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReservaDetalleEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReservaDetalleEntity>> ListarPorReservaAsync(int rev_id, CancellationToken cancellationToken = default);
    Task InsertarAsync(ReservaDetalleEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(ReservaDetalleEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int rdet_id, string usuario, string ip, CancellationToken cancellationToken = default);
}
