using AtraccionesTuristicas.Backend.LA.Business.DTOs.IdiomaAtraccion;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class IdiomaAtraccionService : IIdiomaAtraccionService
{
    private readonly IIdiomaAtraccionDataService _dataService;

    public IdiomaAtraccionService(IIdiomaAtraccionDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<IReadOnlyCollection<IdiomaAtraccionResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _dataService.ListarAsync(cancellationToken);
        return data.Select(IdiomaAtraccionBusinessMapper.ToResponse).ToList();
    }

    public async Task<IdiomaAtraccionResponse> CrearAsync(CrearIdiomaAtraccionRequest request, CancellationToken cancellationToken = default)
    {
        var errors = IdiomaAtraccionValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var existing = await _dataService.ObtenerPorIdAsync(request.IdiomaId, request.AtraccionId, cancellationToken);
        if (existing is not null)
        {
            if (string.Equals(existing.Estado, "A", StringComparison.OrdinalIgnoreCase))
            {
                return IdiomaAtraccionBusinessMapper.ToResponse(existing);
            }

            existing.Estado = "A";
            var updated = await _dataService.ActualizarAsync(existing, cancellationToken);
            if (updated is null) throw new NotFoundException("No se pudo actualizar la asociación.");
            return IdiomaAtraccionBusinessMapper.ToResponse(updated);
        }

        var created = await _dataService.CrearAsync(IdiomaAtraccionBusinessMapper.ToDataModel(request), cancellationToken);
        return IdiomaAtraccionBusinessMapper.ToResponse(created);
    }

    public async Task EliminarLogicoAsync(int idiomaId, int atraccionId, string usuario, CancellationToken cancellationToken = default)
    {
        if (idiomaId <= 0 || atraccionId <= 0)
        {
            throw new ValidationException(new[] { "idiomaId y atraccionId son obligatorios." });
        }

        if (string.IsNullOrWhiteSpace(usuario))
        {
            throw new ValidationException(new[] { "El usuario es obligatorio." });
        }

        await _dataService.EliminarLogicoAsync(idiomaId, atraccionId, usuario.Trim(), cancellationToken);
    }
}
