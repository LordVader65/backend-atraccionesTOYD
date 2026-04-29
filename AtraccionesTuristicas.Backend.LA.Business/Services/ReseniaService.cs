using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Resenia;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class ReseniaService : IReseniaService
{
    private readonly IReseniaDataService _reseniaDataService;
    private readonly IReservaDataService _reservaDataService;
    private readonly IAtraccionDataService _atraccionDataService;

    public ReseniaService(
        IReseniaDataService reseniaDataService,
        IReservaDataService reservaDataService,
        IAtraccionDataService atraccionDataService)
    {
        _reseniaDataService = reseniaDataService;
        _reservaDataService = reservaDataService;
        _atraccionDataService = atraccionDataService;
    }

    public async Task<ReseniaResponse?> ObtenerPorIdAsync(int reseniaId, CancellationToken cancellationToken = default)
    {
        var data = await _reseniaDataService.ObtenerPorIdAsync(reseniaId, cancellationToken);
        return data is null ? null : ReseniaBusinessMapper.ToResponse(data);
    }

    public async Task<ReseniaResponse?> ObtenerPorReservaIdAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        var data = await _reseniaDataService.ObtenerPorReservaIdAsync(reservaId, cancellationToken);
        return data is null ? null : ReseniaBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<ReseniaResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _reseniaDataService.ListarAsync(cancellationToken);
        return data.Select(ReseniaBusinessMapper.ToResponse).ToList();
    }

    public async Task<IReadOnlyCollection<ReseniaResponse>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        if (atraccionId <= 0) throw new ValidationException(new[] { "La atracción es obligatoria." });

        var atraccion = await _atraccionDataService.ObtenerPorIdAsync(atraccionId, cancellationToken);
        if (atraccion is null) throw new NotFoundException("Atraccion", atraccionId);

        var data = await _reseniaDataService.ListarPorAtraccionAsync(atraccionId, cancellationToken);
        return data.Select(ReseniaBusinessMapper.ToResponse).ToList();
    }

    public async Task<PagedResponse<ReseniaResponse>> BuscarAsync(ReseniaFiltroRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ReseniaValidator.ValidateFilter(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var filtro = ReseniaBusinessMapper.ToDataModel(request);
        var result = await _reseniaDataService.BuscarAsync(filtro, cancellationToken);
        return ReseniaBusinessMapper.ToPagedResponse(result);
    }

    public async Task<ReseniaResponse> CrearAsync(CrearReseniaRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ReseniaValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var atraccion = await _atraccionDataService.ObtenerPorIdAsync(request.AtraccionId, cancellationToken);
        if (atraccion is null) throw new NotFoundException("Atraccion", request.AtraccionId);

        var reserva = await _reservaDataService.ObtenerPorIdAsync(request.ReservaId, cancellationToken);
        if (reserva is null) throw new NotFoundException("Reserva", request.ReservaId);

        var existente = await _reseniaDataService.ObtenerPorReservaIdAsync(request.ReservaId, cancellationToken);
        if (existente is not null)
        {
            throw new BusinessException("Ya existe una reseña asociada a esa reserva.");
        }

        var model = ReseniaBusinessMapper.ToDataModel(request);
        var created = await _reseniaDataService.CrearAsync(model, cancellationToken);
        return ReseniaBusinessMapper.ToResponse(created);
    }

    public async Task<ReseniaResponse?> ActualizarAsync(ActualizarReseniaRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ReseniaValidator.ValidateUpdate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _reseniaDataService.ObtenerPorIdAsync(request.ReseniaId, cancellationToken);
        if (current is null) throw new NotFoundException("Resenia", request.ReseniaId);

        var model = ReseniaBusinessMapper.ToDataModel(request, current);
        var updated = await _reseniaDataService.ActualizarAsync(model, cancellationToken);
        if (updated is null) throw new BusinessException("No fue posible actualizar la reseña.");

        return ReseniaBusinessMapper.ToResponse(updated);
    }

    public async Task EliminarLogicoAsync(int reseniaId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var current = await _reseniaDataService.ObtenerPorIdAsync(reseniaId, cancellationToken);
        if (current is null) throw new NotFoundException("Resenia", reseniaId);

        await _reseniaDataService.EliminarLogicoAsync(reseniaId, usuario, ip, cancellationToken);
    }
}