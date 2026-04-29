using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IDestinoRepository
{
    Task<DestinoEntity?> ObtenerPorIdAsync(int des_id, CancellationToken cancellationToken = default);
    Task<DestinoEntity?> ObtenerPorActualizarAsync(int des_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<DestinoEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(DestinoEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(DestinoEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int des_id, string usuario, string ip, CancellationToken cancellationToken = default);
}
