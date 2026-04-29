using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IReseniaRepository
{
    Task<ReseniaEntity?> ObtenerPorIdAsync(int rsn_id, CancellationToken cancellationToken = default);
    Task<ReseniaEntity?> ObtenerPorActualizarAsync(int rsn_id, CancellationToken cancellationToken = default);
    Task<ReseniaEntity?> ObtenerPorReservaIdAsync(int rev_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReseniaEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(ReseniaEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(ReseniaEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int rsn_id, string usuario, string ip, CancellationToken cancellationToken = default);
}