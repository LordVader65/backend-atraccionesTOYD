using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IHorarioRepository
{
    Task<HorarioEntity?> ObtenerPorIdAsync(int hor_id, CancellationToken cancellationToken = default);
    Task<HorarioEntity?> ObtenerPorActualizarAsync(int hor_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<HorarioEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<HorarioEntity>> ListarPorAtraccionAsync(int at_id, CancellationToken cancellationToken = default);
    Task InsertarAsync(HorarioEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(HorarioEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int hor_id, string usuario, string ip, CancellationToken cancellationToken = default);
}
