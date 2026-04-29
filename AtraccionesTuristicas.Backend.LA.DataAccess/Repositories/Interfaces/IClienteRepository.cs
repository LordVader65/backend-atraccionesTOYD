using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IClienteRepository
{
    Task<ClienteEntity?> ObtenerPorIdAsync(int cli_id, CancellationToken cancellationToken = default);
    Task<ClienteEntity?> ObtenerPorGuidAsync(Guid cli_guid, CancellationToken cancellationToken = default);
    Task<ClienteEntity?> ObtenerPorActualizarAsync(int cli_id, CancellationToken cancellationToken = default);
    Task<ClienteEntity?> ObtenerPorNumeroIdentificacionAsync(string cli_numero_identificacion, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ClienteEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(ClienteEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(ClienteEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int cli_id, string usuario, string ip, CancellationToken cancellationToken = default);
}
