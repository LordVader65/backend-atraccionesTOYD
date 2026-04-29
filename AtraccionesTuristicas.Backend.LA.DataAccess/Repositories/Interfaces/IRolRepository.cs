using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IRolRepository
{
    Task<RolEntity?> ObtenerPorIdAsync(int rol_id, CancellationToken cancellationToken = default);
    Task<RolEntity?> ObtenerPorActualizarAsync(int rol_id, CancellationToken cancellationToken = default);
    Task<RolEntity?> ObtenerPorDescripcionAsync(string rol_descripcion, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<RolEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(RolEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(RolEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int rol_id, string usuario, string ip, CancellationToken cancellationToken = default);
}
