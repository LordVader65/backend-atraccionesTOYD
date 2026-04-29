using AtraccionesTuristicas.Backend.LA.Business.DTOs.Categoria;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ICategoriaDataService _dataService;

    public CategoriaService(ICategoriaDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<CategoriaResponse?> ObtenerPorIdAsync(int categoriaId, CancellationToken cancellationToken = default)
    {
        if (categoriaId <= 0) throw new ValidationException(new[] { "El categoriaId debe ser mayor a cero." });
        var data = await _dataService.ObtenerPorIdAsync(categoriaId, cancellationToken);
        return data is null ? null : CategoriaBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<CategoriaResponse>> ListarAsync(string? estado = null, CancellationToken cancellationToken = default)
    {
        var data = await _dataService.ListarAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(estado))
        {
            data = data.Where(x => string.Equals(x.Estado, estado.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        }
        return data.Select(CategoriaBusinessMapper.ToResponse).ToList();
    }

    public async Task<CategoriaResponse> CrearAsync(CrearCategoriaRequest request, CancellationToken cancellationToken = default)
    {
        var errors = CategoriaValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var created = await _dataService.CrearAsync(CategoriaBusinessMapper.ToDataModel(request), cancellationToken);
        return CategoriaBusinessMapper.ToResponse(created);
    }

    public async Task<CategoriaResponse> ActualizarAsync(ActualizarCategoriaRequest request, CancellationToken cancellationToken = default)
    {
        var errors = CategoriaValidator.ValidateUpdate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _dataService.ObtenerPorIdAsync(request.CategoriaId, cancellationToken);
        if (current is null) throw new NotFoundException("Categoría no encontrada.");

        CategoriaBusinessMapper.ApplyUpdate(request, current);
        var updated = await _dataService.ActualizarAsync(current, cancellationToken);
        if (updated is null) throw new NotFoundException("Categoría no encontrada.");
        return CategoriaBusinessMapper.ToResponse(updated);
    }

    public async Task EliminarLogicoAsync(int categoriaId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        if (categoriaId <= 0) throw new ValidationException(new[] { "El categoriaId debe ser mayor a cero." });
        if (string.IsNullOrWhiteSpace(usuario)) throw new ValidationException(new[] { "El usuario es obligatorio." });
        if (string.IsNullOrWhiteSpace(ip)) throw new ValidationException(new[] { "La IP es obligatoria." });

        await _dataService.EliminarLogicoAsync(categoriaId, usuario.Trim(), ip.Trim(), cancellationToken);
    }
}
