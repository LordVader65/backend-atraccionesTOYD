using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IIncluyeRepository
{
    Task<IncluyeEntity?> ObtenerPorIdAsync(int inc_id, CancellationToken cancellationToken = default);
    Task<IncluyeEntity?> ObtenerPorActualizarAsync(int inc_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<IncluyeEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(IncluyeEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(IncluyeEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int inc_id, CancellationToken cancellationToken = default);
}
