using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface ITicketDataService
{
    Task<TicketDataModel?> ObtenerPorIdAsync(int ticketId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketDataModel>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketDataModel>> ListarDisponiblesPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<DataPageResult<TicketDataModel>> BuscarAsync(TicketFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<TicketDataModel> CrearAsync(TicketDataModel model, CancellationToken cancellationToken = default);
    Task<TicketDataModel?> ActualizarAsync(TicketDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int ticketId, string usuario, string ip, CancellationToken cancellationToken = default);
}
