using AtraccionesTuristicas.Backend.LA.Business.DTOs.Imagen;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class ImagenService : IImagenService
{
    private readonly IImagenDataService _dataService;

    public ImagenService(IImagenDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<ImagenResponse?> ObtenerPorIdAsync(int imagenId, CancellationToken cancellationToken = default)
    {
        if (imagenId <= 0) throw new ValidationException(new[] { "El imagenId debe ser mayor a cero." });
        var data = await _dataService.ObtenerPorIdAsync(imagenId, cancellationToken);
        return data is null ? null : ImagenBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<ImagenResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _dataService.ListarAsync(cancellationToken);
        return data.Select(ImagenBusinessMapper.ToResponse).ToList();
    }

    public async Task<ImagenResponse> CrearAsync(CrearImagenRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ImagenValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var created = await _dataService.CrearAsync(ImagenBusinessMapper.ToDataModel(request), cancellationToken);
        return ImagenBusinessMapper.ToResponse(created);
    }

    public async Task<ImagenResponse> ActualizarAsync(ActualizarImagenRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ImagenValidator.ValidateUpdate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _dataService.ObtenerPorIdAsync(request.ImagenId, cancellationToken);
        if (current is null) throw new NotFoundException("Imagen no encontrada.");

        ImagenBusinessMapper.ApplyUpdate(request, current);
        var updated = await _dataService.ActualizarAsync(current, cancellationToken);
        if (updated is null) throw new NotFoundException("Imagen no encontrada.");
        return ImagenBusinessMapper.ToResponse(updated);
    }

    public async Task EliminarLogicoAsync(int imagenId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        if (imagenId <= 0) throw new ValidationException(new[] { "El imagenId debe ser mayor a cero." });
        if (string.IsNullOrWhiteSpace(usuario)) throw new ValidationException(new[] { "El usuario es obligatorio." });
        if (string.IsNullOrWhiteSpace(ip)) throw new ValidationException(new[] { "La IP es obligatoria." });

        await _dataService.EliminarLogicoAsync(imagenId, usuario.Trim(), ip.Trim(), cancellationToken);
    }
}
