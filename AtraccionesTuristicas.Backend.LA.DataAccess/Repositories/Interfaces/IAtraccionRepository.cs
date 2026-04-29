using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IAtraccionRepository
{
    Task<AtraccionEntity?> ObtenerPorIdAsync(int at_id, CancellationToken cancellationToken = default);
    Task<AtraccionEntity?> ObtenerPorActualizarAsync(int at_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AtraccionEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(AtraccionEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(AtraccionEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int at_id, string usuario, string ip, CancellationToken cancellationToken = default);
    Task<AtraccionEntity?> ObtenerPorGuidAsync(Guid at_guid, CancellationToken cancellationToken = default);
    Task<AtraccionEntity?> ObtenerPorGuidParaDetalleAsync(Guid at_guid, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AtraccionEntity>> ListarPorCiudadAsync(string ciudad, CancellationToken cancellationToken = default);
}
