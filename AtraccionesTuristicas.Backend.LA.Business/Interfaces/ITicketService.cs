using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Ticket;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface ITicketService
{
    Task<TicketResponse?> ObtenerPorIdAsync(int ticketId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketResponse>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<TicketResponse>> ListarDisponiblesPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<PagedResponse<TicketResponse>> BuscarAsync(TicketFiltroRequest request, CancellationToken cancellationToken = default);

    Task<TicketAdminResponse> CrearAdminAsync(CrearTicketAdminRequest request, CancellationToken cancellationToken = default);
    Task<TicketAdminResponse> ActualizarAdminAsync(ActualizarTicketAdminRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAdminAsync(int ticketId, string usuario, string ip, CancellationToken cancellationToken = default);
}
