using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IIdiomaRepository
{
    Task<IdiomaEntity?> ObtenerPorIdAsync(int id_id, CancellationToken cancellationToken = default);
    Task<IdiomaEntity?> ObtenerPorActualizarAsync(int id_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<IdiomaEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(IdiomaEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(IdiomaEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int id_id, string usuario, string ip, CancellationToken cancellationToken = default);
}