using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface ICategoriaAtraccionRepository
{
    Task<CategoriaAtraccionEntity?> ObtenerPorIdAsync(int cat_id, int at_id, CancellationToken cancellationToken = default);
    Task<CategoriaAtraccionEntity?> ObtenerPorActualizarAsync(int cat_id, int at_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CategoriaAtraccionEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(CategoriaAtraccionEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(CategoriaAtraccionEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int cat_id, int at_id, string usuario, CancellationToken cancellationToken = default);
}
