using AtraccionesTuristicas.Backend.LA.Business.DTOs.ImagenAtraccion;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class ImagenAtraccionService : IImagenAtraccionService
{
    private readonly IImagenAtraccionDataService _dataService;

    public ImagenAtraccionService(IImagenAtraccionDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<IReadOnlyCollection<ImagenAtraccionResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _dataService.ListarAsync(cancellationToken);
        return data.Select(ImagenAtraccionBusinessMapper.ToResponse).ToList();
    }

    public async Task<ImagenAtraccionResponse> CrearAsync(CrearImagenAtraccionRequest request, CancellationToken cancellationToken = default)
    {
        var errors = ImagenAtraccionValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var existing = await _dataService.ObtenerPorIdAsync(request.ImagenId, request.AtraccionId, cancellationToken);
        if (existing is not null)
        {
            if (string.Equals(existing.Estado, "A", StringComparison.OrdinalIgnoreCase))
            {
                return ImagenAtraccionBusinessMapper.ToResponse(existing);
            }

            existing.Estado = "A";
            var updated = await _dataService.ActualizarAsync(existing, cancellationToken);
            if (updated is null) throw new NotFoundException("No se pudo actualizar la asociación.");
            return ImagenAtraccionBusinessMapper.ToResponse(updated);
        }

        var created = await _dataService.CrearAsync(ImagenAtraccionBusinessMapper.ToDataModel(request), cancellationToken);
        return ImagenAtraccionBusinessMapper.ToResponse(created);
    }

    public async Task EliminarLogicoAsync(int imagenId, int atraccionId, string usuario, CancellationToken cancellationToken = default)
    {
        if (imagenId <= 0 || atraccionId <= 0)
        {
            throw new ValidationException(new[] { "imagenId y atraccionId son obligatorios." });
        }

        if (string.IsNullOrWhiteSpace(usuario))
        {
            throw new ValidationException(new[] { "El usuario es obligatorio." });
        }

        await _dataService.EliminarLogicoAsync(imagenId, atraccionId, usuario.Trim(), cancellationToken);
    }
}
