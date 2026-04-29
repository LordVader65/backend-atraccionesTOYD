using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Atraccion;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class AtraccionService : IAtraccionService
{
    private readonly IAtraccionDataService _atraccionDataService;
    private readonly IDestinoDataService _destinoDataService;

    public AtraccionService(
        IAtraccionDataService atraccionDataService,
        IDestinoDataService destinoDataService)
    {
        _atraccionDataService = atraccionDataService;
        _destinoDataService = destinoDataService;
    }

    public async Task<AtraccionResponse?> ObtenerPorIdAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        var data = await _atraccionDataService.ObtenerPorIdAsync(atraccionId, cancellationToken);
        return data is null ? null : AtraccionBusinessMapper.ToResponse(data);
    }

    public async Task<AtraccionResponse?> ObtenerDetalleAsync(int atraccionId, CancellationToken cancellationToken = default)
    {
        var data = await _atraccionDataService.ObtenerDetalleAsync(atraccionId, cancellationToken);
        return data is null ? null : AtraccionBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<AtraccionResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _atraccionDataService.ListarAsync(cancellationToken);
        return data.Select(AtraccionBusinessMapper.ToResponse).ToList();
    }

    public async Task<PagedResponse<AtraccionResponse>> BuscarAsync(AtraccionFiltroRequest request, CancellationToken cancellationToken = default)
    {
        var errors = AtraccionValidator.ValidateFilter(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var filtro = AtraccionBusinessMapper.ToDataModel(request);
        var result = await _atraccionDataService.BuscarAsync(filtro, cancellationToken);
        return AtraccionBusinessMapper.ToPagedResponse(result);
    }

    public async Task<AtraccionResponse> CrearAsync(CrearAtraccionRequest request, CancellationToken cancellationToken = default)
    {
        var errors = AtraccionValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var destino = await _destinoDataService.ObtenerPorIdAsync(request.DestinoId, cancellationToken);
        if (destino is null) throw new NotFoundException("Destino", request.DestinoId);

        var model = AtraccionBusinessMapper.ToDataModel(request);
        var created = await _atraccionDataService.CrearAsync(model, cancellationToken);
        return AtraccionBusinessMapper.ToResponse(created);
    }

    public async Task<AtraccionResponse?> ActualizarAsync(ActualizarAtraccionRequest request, CancellationToken cancellationToken = default)
    {
        var errors = AtraccionValidator.ValidateUpdate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _atraccionDataService.ObtenerPorIdAsync(request.AtraccionId, cancellationToken);
        if (current is null) throw new NotFoundException("Atraccion", request.AtraccionId);

        var destino = await _destinoDataService.ObtenerPorIdAsync(request.DestinoId, cancellationToken);
        if (destino is null) throw new NotFoundException("Destino", request.DestinoId);

        var model = AtraccionBusinessMapper.ToDataModel(request, current);
        var updated = await _atraccionDataService.ActualizarAsync(model, cancellationToken);
        if (updated is null) throw new BusinessException("No fue posible actualizar la atracción.");

        return AtraccionBusinessMapper.ToResponse(updated);
    }

    public async Task EliminarLogicoAsync(int atraccionId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        var current = await _atraccionDataService.ObtenerPorIdAsync(atraccionId, cancellationToken);
        if (current is null) throw new NotFoundException("Atraccion", atraccionId);

        if (!string.Equals(current.Estado, "A", StringComparison.OrdinalIgnoreCase))
        {
            throw new BusinessException("Solo se puede eliminar lógicamente una atracción activa.");
        }

        await _atraccionDataService.EliminarLogicoAsync(atraccionId, usuario, ip, cancellationToken);
    }

    public async Task<AtraccionResponse?> ObtenerPorGuidAsync(Guid guid, CancellationToken cancellationToken = default)
    {
        var data = await _atraccionDataService.ObtenerPorGuidAsync(guid, cancellationToken);
        return data is null ? null : AtraccionBusinessMapper.ToResponse(data);
    }

    public async Task<AtraccionResponse?> ObtenerDetallePorGuidAsync(Guid guid, CancellationToken cancellationToken = default)
    {
        var data = await _atraccionDataService.ObtenerDetallePorGuidAsync(guid, cancellationToken);
        return data is null ? null : AtraccionBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<AtraccionResponse>> ListarPorCiudadAsync(string ciudad, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ciudad))
        {
            throw new ValidationException(new[] { "La ciudad es obligatoria." });
        }

        var data = await _atraccionDataService.ListarPorCiudadAsync(ciudad.Trim(), cancellationToken);
        return data.Select(AtraccionBusinessMapper.ToResponse).ToList();
    }

    public async Task<FiltrosDisponiblesResponse> ObtenerFiltrosAsync(string ciudad, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(ciudad))
        {
            throw new ValidationException(new[] { "La ciudad es obligatoria." });
        }

        var atracciones = await _atraccionDataService.ListarPorCiudadAsync(ciudad.Trim(), cancellationToken);
        return AtraccionBusinessMapper.ToFiltrosResponse(atracciones, ciudad.Trim());
    }
}
