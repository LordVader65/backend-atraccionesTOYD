using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IIdiomaAtraccionRepository
{
    Task<IdiomaAtraccionEntity?> ObtenerPorIdAsync(int id_id, int at_id, CancellationToken cancellationToken = default);
    Task<IdiomaAtraccionEntity?> ObtenerPorActualizarAsync(int id_id, int at_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<IdiomaAtraccionEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(IdiomaAtraccionEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(IdiomaAtraccionEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int id_id, int at_id, string usuario, CancellationToken cancellationToken = default);
}
