using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IReservaRepository
{
    Task<ReservaEntity?> ObtenerPorIdAsync(int rev_id, CancellationToken cancellationToken = default);
    Task<ReservaEntity?> ObtenerPorGuidAsync(Guid rev_guid, CancellationToken cancellationToken = default);
    Task<ReservaEntity?> ObtenerPorActualizarAsync(int rev_id, CancellationToken cancellationToken = default);
    Task<ReservaEntity?> ObtenerPorCodigoAsync(string rev_codigo, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReservaEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(ReservaEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(ReservaEntity entity, CancellationToken cancellationToken = default);
    Task CancelarAsync(int rev_id, string usuario, string ip, string motivo, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int rev_id, string usuario, string ip, CancellationToken cancellationToken = default);
}
