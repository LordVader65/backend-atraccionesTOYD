using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IAtraccionIncluyeRepository
{
    Task<AtraccionIncluyeEntity?> ObtenerPorIdAsync(int inc_id, int at_id, CancellationToken cancellationToken = default);
    Task<AtraccionIncluyeEntity?> ObtenerPorActualizarAsync(int inc_id, int at_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AtraccionIncluyeEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(AtraccionIncluyeEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(AtraccionIncluyeEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int inc_id, int at_id, string usuario, CancellationToken cancellationToken = default);
}
