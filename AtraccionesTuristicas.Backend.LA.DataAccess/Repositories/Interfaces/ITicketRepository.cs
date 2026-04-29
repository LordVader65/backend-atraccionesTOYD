using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface ITicketRepository
{
    Task<TicketEntity?> ObtenerPorIdAsync(int tck_id, CancellationToken cancellationToken = default);
    Task<TicketEntity?> ObtenerPorActualizarAsync(int tck_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketEntity>> ListarPorAtraccionAsync(int at_id, CancellationToken cancellationToken = default);
    Task InsertarAsync(TicketEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(TicketEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int tck_id, string usuario, string ip, CancellationToken cancellationToken = default);
}
