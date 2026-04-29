using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface ICategoriaRepository
{
    Task<CategoriaEntity?> ObtenerPorIdAsync(int cat_id, CancellationToken cancellationToken = default);
    Task<CategoriaEntity?> ObtenerPorActualizarAsync(int cat_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CategoriaEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(CategoriaEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(CategoriaEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int cat_id, string usuario, string ip, CancellationToken cancellationToken = default);
}