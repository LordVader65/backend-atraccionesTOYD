using AtraccionesTuristicas.Backend.LA.Business.DTOs.Incluye;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class IncluyeService : IIncluyeService
{
    private readonly IIncluyeDataService _dataService;

    public IncluyeService(IIncluyeDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<IncluyeResponse?> ObtenerPorIdAsync(int incluyeId, CancellationToken cancellationToken = default)
    {
        if (incluyeId <= 0) throw new ValidationException(new[] { "El incluyeId debe ser mayor a cero." });
        var data = await _dataService.ObtenerPorIdAsync(incluyeId, cancellationToken);
        return data is null ? null : IncluyeBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<IncluyeResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _dataService.ListarAsync(cancellationToken);
        return data.Select(IncluyeBusinessMapper.ToResponse).ToList();
    }

    public async Task<IncluyeResponse> CrearAsync(CrearIncluyeRequest request, CancellationToken cancellationToken = default)
    {
        var errors = IncluyeValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var created = await _dataService.CrearAsync(IncluyeBusinessMapper.ToDataModel(request), cancellationToken);
        return IncluyeBusinessMapper.ToResponse(created);
    }

    public async Task<IncluyeResponse> ActualizarAsync(ActualizarIncluyeRequest request, CancellationToken cancellationToken = default)
    {
        var errors = IncluyeValidator.ValidateUpdate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _dataService.ObtenerPorIdAsync(request.IncluyeId, cancellationToken);
        if (current is null) throw new NotFoundException("Incluye no encontrado.");

        current.Descripcion = request.Descripcion.Trim();
        current.Estado = request.Estado.Trim().ToUpperInvariant();

        var updated = await _dataService.ActualizarAsync(current, cancellationToken);
        if (updated is null) throw new NotFoundException("Incluye no encontrado.");
        return IncluyeBusinessMapper.ToResponse(updated);
    }

    public async Task EliminarLogicoAsync(int incluyeId, CancellationToken cancellationToken = default)
    {
        if (incluyeId <= 0) throw new ValidationException(new[] { "El incluyeId debe ser mayor a cero." });
        await _dataService.EliminarLogicoAsync(incluyeId, cancellationToken);
    }
}
