using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Ticket;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class TicketService : ITicketService
{
    private readonly ITicketDataService _ticketDataService;
    private readonly IAtraccionDataService _atraccionDataService;

    public TicketService(ITicketDataService ticketDataService, IAtraccionDataService atraccionDataService)
    {
        _ticketDataService = ticketDataService;
        _atraccionDataService = atraccionDataService;
    }

    public async Task<TicketResponse?> ObtenerPorIdAsync(int ticketId, CancellationToken cancellationToken = default)
    {
        var data = await _ticketDataService.ObtenerPorIdAsync(ticketId, cancellationToken);
        return data is null ? null : TicketBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<TicketResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _ticketDataService.ListarAsync(cancellationToken);
        return data.Select(TicketBusinessMapper.ToResponse).ToList();
    }

    public async Task<IReadOnlyCollection<TicketResponse>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        if (atraccionId <= 0) throw new ValidationException(new[] { "La atracción es obligatoria." });

        var atraccion = await _atraccionDataService.ObtenerPorIdAsync(atraccionId, cancellationToken);
        if (atraccion is null) throw new NotFoundException("Atraccion", atraccionId);

        var data = await _ticketDataService.ListarPorAtraccionAsync(atraccionId, cancellationToken);
        return data.Select(TicketBusinessMapper.ToResponse).ToList();
    }

    public async Task<IReadOnlyCollection<TicketResponse>> ListarDisponiblesPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        if (atraccionId <= 0) throw new ValidationException(new[] { "La atracción es obligatoria." });

        var atraccion = await _atraccionDataService.ObtenerPorIdAsync(atraccionId, cancellationToken);
        if (atraccion is null) throw new NotFoundException("Atraccion", atraccionId);

        var data = await _ticketDataService.ListarDisponiblesPorAtraccionAsync(atraccionId, cancellationToken);
        return data.Select(TicketBusinessMapper.ToResponse).ToList();
    }

    public async Task<PagedResponse<TicketResponse>> BuscarAsync(TicketFiltroRequest request, CancellationToken cancellationToken = default)
    {
        var errors = TicketValidator.ValidateFilter(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var filtro = TicketBusinessMapper.ToDataModel(request);
        var result = await _ticketDataService.BuscarAsync(filtro, cancellationToken);
        return TicketBusinessMapper.ToPagedResponse(result);
    }

    public async Task<TicketAdminResponse> CrearAdminAsync(CrearTicketAdminRequest request, CancellationToken cancellationToken = default)
    {
        var errors = TicketValidator.ValidateCreateAdmin(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var atraccion = await _atraccionDataService.ObtenerPorIdAsync(request.AtraccionId, cancellationToken);
        if (atraccion is null) throw new NotFoundException("Atraccion", request.AtraccionId);

        var created = await _ticketDataService.CrearAsync(TicketBusinessMapper.ToDataModel(request), cancellationToken);
        return TicketBusinessMapper.ToAdminResponse(created);
    }

    public async Task<TicketAdminResponse> ActualizarAdminAsync(ActualizarTicketAdminRequest request, CancellationToken cancellationToken = default)
    {
        var errors = TicketValidator.ValidateUpdateAdmin(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _ticketDataService.ObtenerPorIdAsync(request.TicketId, cancellationToken);
        if (current is null) throw new NotFoundException("Ticket", request.TicketId);

        var atraccion = await _atraccionDataService.ObtenerPorIdAsync(request.AtraccionId, cancellationToken);
        if (atraccion is null) throw new NotFoundException("Atraccion", request.AtraccionId);

        TicketBusinessMapper.ApplyUpdate(request, current);
        var updated = await _ticketDataService.ActualizarAsync(current, cancellationToken);
        if (updated is null) throw new NotFoundException("Ticket", request.TicketId);
        return TicketBusinessMapper.ToAdminResponse(updated);
    }

    public Task EliminarLogicoAdminAsync(int ticketId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        if (ticketId <= 0) throw new ValidationException(new[] { "El ticketId debe ser mayor a cero." });
        if (string.IsNullOrWhiteSpace(usuario)) throw new ValidationException(new[] { "El usuario es obligatorio." });
        if (string.IsNullOrWhiteSpace(ip)) throw new ValidationException(new[] { "La IP es obligatoria." });

        return _ticketDataService.EliminarLogicoAsync(ticketId, usuario.Trim(), ip.Trim(), cancellationToken);
    }
}
