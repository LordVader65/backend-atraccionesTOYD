using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IFacturaRepository
{
    Task<FacturaEntity?> ObtenerPorIdAsync(int fac_id, CancellationToken cancellationToken = default);
    Task<FacturaEntity?> ObtenerPorGuidAsync(Guid fac_guid, CancellationToken cancellationToken = default);
    Task<FacturaEntity?> ObtenerPorActualizarAsync(int fac_id, CancellationToken cancellationToken = default);
    Task<FacturaEntity?> ObtenerPorNumeroAsync(string fac_numero, CancellationToken cancellationToken = default);
    Task<FacturaEntity?> ObtenerPorReservaIdAsync(int rev_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<FacturaEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(FacturaEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(FacturaEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int fac_id, string usuario, string ip, string motivo, CancellationToken cancellationToken = default);
}
