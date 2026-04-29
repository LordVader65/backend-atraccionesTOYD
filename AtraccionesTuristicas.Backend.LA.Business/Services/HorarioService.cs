using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Horario;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class HorarioService : IHorarioService
{
    private readonly IHorarioDataService _horarioDataService;
    private readonly IAtraccionDataService _atraccionDataService;

    public HorarioService(IHorarioDataService horarioDataService, IAtraccionDataService atraccionDataService)
    {
        _horarioDataService = horarioDataService;
        _atraccionDataService = atraccionDataService;
    }

    public async Task<HorarioResponse?> ObtenerPorIdAsync(int horarioId, CancellationToken cancellationToken = default)
    {
        var data = await _horarioDataService.ObtenerPorIdAsync(horarioId, cancellationToken);
        return data is null ? null : HorarioBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<HorarioResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _horarioDataService.ListarAsync(cancellationToken);
        return data.Select(HorarioBusinessMapper.ToResponse).ToList();
    }

    public async Task<IReadOnlyCollection<HorarioResponse>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        if (atraccionId <= 0) throw new ValidationException(new[] { "La atracción es obligatoria." });

        var data = await _horarioDataService.ListarPorAtraccionAsync(atraccionId, cancellationToken);
        return data.Select(HorarioBusinessMapper.ToResponse).ToList();
    }

    public async Task<IReadOnlyCollection<HorarioResponse>> ListarDisponiblesAsync(int atraccionId, DateOnly fechaDesde, DateOnly fechaHasta, CancellationToken cancellationToken = default)
    {
        if (atraccionId <= 0) throw new ValidationException(new[] { "La atracción es obligatoria." });
        if (fechaDesde > fechaHasta) throw new ValidationException(new[] { "La fecha desde no puede ser mayor que la fecha hasta." });

        var data = await _horarioDataService.ListarDisponiblesAsync(atraccionId, fechaDesde, fechaHasta, cancellationToken);
        return data.Select(HorarioBusinessMapper.ToResponse).ToList();
    }

    public async Task<PagedResponse<HorarioResponse>> BuscarAsync(HorarioFiltroRequest request, CancellationToken cancellationToken = default)
    {
        var errors = HorarioValidator.ValidateFilter(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var filtro = HorarioBusinessMapper.ToDataModel(request);
        var result = await _horarioDataService.BuscarAsync(filtro, cancellationToken);
        return HorarioBusinessMapper.ToPagedResponse(result);
    }

    public async Task<HorarioAdminResponse> CrearAdminAsync(CrearHorarioAdminRequest request, CancellationToken cancellationToken = default)
    {
        var errors = HorarioValidator.ValidateCreateAdmin(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var atraccion = await _atraccionDataService.ObtenerPorIdAsync(request.AtraccionId, cancellationToken);
        if (atraccion is null) throw new NotFoundException("Atraccion", request.AtraccionId);

        var created = await _horarioDataService.CrearAsync(HorarioBusinessMapper.ToDataModel(request), cancellationToken);
        return HorarioBusinessMapper.ToAdminResponse(created);
    }

    public async Task<HorarioAdminResponse> ActualizarAdminAsync(ActualizarHorarioAdminRequest request, CancellationToken cancellationToken = default)
    {
        var errors = HorarioValidator.ValidateUpdateAdmin(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _horarioDataService.ObtenerPorIdAsync(request.HorarioId, cancellationToken);
        if (current is null) throw new NotFoundException("Horario", request.HorarioId);

        var atraccion = await _atraccionDataService.ObtenerPorIdAsync(request.AtraccionId, cancellationToken);
        if (atraccion is null) throw new NotFoundException("Atraccion", request.AtraccionId);

        HorarioBusinessMapper.ApplyUpdate(request, current);
        var updated = await _horarioDataService.ActualizarAsync(current, cancellationToken);
        if (updated is null) throw new NotFoundException("Horario", request.HorarioId);
        return HorarioBusinessMapper.ToAdminResponse(updated);
    }

    public Task EliminarLogicoAdminAsync(int horarioId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        if (horarioId <= 0) throw new ValidationException(new[] { "El horarioId debe ser mayor a cero." });
        if (string.IsNullOrWhiteSpace(usuario)) throw new ValidationException(new[] { "El usuario es obligatorio." });
        if (string.IsNullOrWhiteSpace(ip)) throw new ValidationException(new[] { "La IP es obligatoria." });

        return _horarioDataService.EliminarLogicoAsync(horarioId, usuario.Trim(), ip.Trim(), cancellationToken);
    }
}