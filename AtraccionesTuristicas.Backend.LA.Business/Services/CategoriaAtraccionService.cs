using AtraccionesTuristicas.Backend.LA.Business.DTOs.CategoriaAtraccion;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class CategoriaAtraccionService : ICategoriaAtraccionService
{
    private readonly ICategoriaAtraccionDataService _dataService;

    public CategoriaAtraccionService(ICategoriaAtraccionDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<IReadOnlyCollection<CategoriaAtraccionResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _dataService.ListarAsync(cancellationToken);
        return data.Select(CategoriaAtraccionBusinessMapper.ToResponse).ToList();
    }

    public async Task<CategoriaAtraccionResponse> CrearAsync(CrearCategoriaAtraccionRequest request, CancellationToken cancellationToken = default)
    {
        var errors = CategoriaAtraccionValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var existing = await _dataService.ObtenerPorIdAsync(request.CategoriaId, request.AtraccionId, cancellationToken);
        if (existing is not null)
        {
            if (string.Equals(existing.Estado, "A", StringComparison.OrdinalIgnoreCase))
            {
                return CategoriaAtraccionBusinessMapper.ToResponse(existing);
            }

            existing.Estado = "A";
            var updated = await _dataService.ActualizarAsync(existing, cancellationToken);
            if (updated is null) throw new NotFoundException("No se pudo actualizar la asociación.");
            return CategoriaAtraccionBusinessMapper.ToResponse(updated);
        }

        var created = await _dataService.CrearAsync(CategoriaAtraccionBusinessMapper.ToDataModel(request), cancellationToken);
        return CategoriaAtraccionBusinessMapper.ToResponse(created);
    }

    public async Task<CategoriaAtraccionResponse> ActualizarAsync(ActualizarCategoriaAtraccionRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _dataService.ObtenerPorIdAsync(request.CategoriaId, request.AtraccionId, cancellationToken);
        if (existing is null) throw new NotFoundException("Asociación no encontrada.");

        existing.Estado = request.Estado.Trim().ToUpperInvariant();
        var updated = await _dataService.ActualizarAsync(existing, cancellationToken);
        if (updated is null) throw new NotFoundException("Asociación no encontrada.");
        return CategoriaAtraccionBusinessMapper.ToResponse(updated);
    }

    public async Task EliminarLogicoAsync(int categoriaId, int atraccionId, string usuario, CancellationToken cancellationToken = default)
    {
        if (categoriaId <= 0 || atraccionId <= 0)
        {
            throw new ValidationException(new[] { "categoriaId y atraccionId son obligatorios." });
        }

        if (string.IsNullOrWhiteSpace(usuario))
        {
            throw new ValidationException(new[] { "El usuario es obligatorio." });
        }

        await _dataService.EliminarLogicoAsync(categoriaId, atraccionId, usuario.Trim(), cancellationToken);
    }
}
