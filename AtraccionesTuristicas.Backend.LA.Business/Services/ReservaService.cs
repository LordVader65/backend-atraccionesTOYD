using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Reserva;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class ReservaService : IReservaService
{
    private readonly IReservaDataService _reservaDataService;
    private readonly IClienteDataService _clienteDataService;
    private readonly IHorarioDataService _horarioDataService;

    public ReservaService(
        IReservaDataService reservaDataService,
        IClienteDataService clienteDataService,
        IHorarioDataService horarioDataService)
    {
        _reservaDataService = reservaDataService;
        _clienteDataService = clienteDataService;
        _horarioDataService = horarioDataService;
    }

    public async Task<ReservaResponse?> ObtenerPorIdAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        var data = await _reservaDataService.ObtenerPorIdAsync(reservaId, cancellationToken);
        return data is null ? null : ReservaBusinessMapper.ToResponse(data);
    }

    public async Task<ReservaResponse?> ObtenerPorGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default)
    {
        var data = await _reservaDataService.ObtenerPorGuidAsync(reservaGuid, cancellationToken);
        return data is null ? null : ReservaBusinessMapper.ToResponse(data);
    }

    public async Task<ReservaResponse?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new ValidationException(new[] { "El código de reserva es obligatorio." });
        }

        var data = await _reservaDataService.ObtenerPorCodigoAsync(codigo.Trim(), cancellationToken);
        return data is null ? null : ReservaBusinessMapper.ToResponse(data);
    }

    public async Task<ReservaResponse?> ObtenerDetalleAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        var data = await _reservaDataService.ObtenerDetalleAsync(reservaId, cancellationToken);
        return data is null ? null : ReservaBusinessMapper.ToResponse(data);
    }

    public async Task<ReservaResponse?> ObtenerDetallePorGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default)
    {
        var data = await _reservaDataService.ObtenerDetallePorGuidAsync(reservaGuid, cancellationToken);
        return data is null ? null : ReservaBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<ReservaResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _reservaDataService.ListarAsync(cancellationToken);
        return data.Select(ReservaBusinessMapper.ToResponse).ToList();
    }

    public async Task<PagedResponse<ReservaResponse>> BuscarAsync(ReservaFiltroRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ReservaValidator.ValidateFilter(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var filtro = ReservaBusinessMapper.ToDataModel(request);
        var result = await _reservaDataService.BuscarAsync(filtro, cancellationToken);
        return ReservaBusinessMapper.ToPagedResponse(result);
    }

    public async Task<ReservaResponse> CrearAsync(CrearReservaRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ReservaValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var cliente = await _clienteDataService.ObtenerPorIdAsync(request.ClienteId, cancellationToken);
        if (cliente is null) throw new NotFoundException("Cliente", request.ClienteId);
        if (!string.Equals(cliente.Estado, "A", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("No se puede crear una reserva para un cliente inactivo.");
        }

        var horario = await _horarioDataService.ObtenerPorIdAsync(request.HorarioId, cancellationToken);
        if (horario is null) throw new NotFoundException("Horario", request.HorarioId);
        if (!string.Equals(horario.Estado, "A", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("No se puede reservar un horario inactivo.");
        }
        if (horario.CuposDisponibles <= 0)
        {
            throw new BusinessException("El horario seleccionado no tiene cupos disponibles.");
        }

        var model = ReservaBusinessMapper.ToDataModel(request);
        var created = await _reservaDataService.CrearAsync(model, cancellationToken);
        return ReservaBusinessMapper.ToResponse(created);
    }

    public async Task<ReservaResponse?> ActualizarAsync(ActualizarReservaRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ReservaValidator.ValidateUpdate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _reservaDataService.ObtenerPorIdAsync(request.ReservaId, cancellationToken);
        if (current is null) throw new NotFoundException("Reserva", request.ReservaId);

        var cliente = await _clienteDataService.ObtenerPorIdAsync(request.ClienteId, cancellationToken);
        if (cliente is null) throw new NotFoundException("Cliente", request.ClienteId);

        var horario = await _horarioDataService.ObtenerPorIdAsync(request.HorarioId, cancellationToken);
        if (horario is null) throw new NotFoundException("Horario", request.HorarioId);

        var model = ReservaBusinessMapper.ToDataModel(request, current);
        var updated = await _reservaDataService.ActualizarAsync(model, cancellationToken);
        if (updated is null) throw new BusinessException("No fue posible actualizar la reserva.");

        return ReservaBusinessMapper.ToResponse(updated);
    }

    public async Task CancelarAsync(CancelarReservaRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ReservaValidator.ValidateCancel(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _reservaDataService.ObtenerPorIdAsync(request.ReservaId, cancellationToken);
        if (current is null) throw new NotFoundException("Reserva", request.ReservaId);

        if (string.Equals(current.Estado, "C", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("La reserva ya se encuentra cancelada.");
        }

        if (string.Equals(current.Estado, "I", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("No se puede cancelar una reserva inactiva.");
        }

        await _reservaDataService.CancelarAsync(request.ReservaId, request.Usuario, request.Ip, request.Motivo, cancellationToken);
    }

    public async Task EliminarLogicoAsync(int reservaId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var current = await _reservaDataService.ObtenerPorIdAsync(reservaId, cancellationToken);
        if (current is null) throw new NotFoundException("Reserva", reservaId);

        await _reservaDataService.EliminarLogicoAsync(reservaId, usuario, ip, cancellationToken);
    }
}