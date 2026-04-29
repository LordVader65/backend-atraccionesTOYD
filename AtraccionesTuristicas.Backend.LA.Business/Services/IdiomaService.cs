using AtraccionesTuristicas.Backend.LA.Business.DTOs.Idioma;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class IdiomaService : IIdiomaService
{
    private readonly IIdiomaDataService _dataService;

    public IdiomaService(IIdiomaDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<IdiomaResponse?> ObtenerPorIdAsync(int idiomaId, CancellationToken cancellationToken = default)
    {
        if (idiomaId <= 0) throw new ValidationException(new[] { "El idiomaId debe ser mayor a cero." });
        var data = await _dataService.ObtenerPorIdAsync(idiomaId, cancellationToken);
        return data is null ? null : IdiomaBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<IdiomaResponse>> ListarAsync(string? estado = null, CancellationToken cancellationToken = default)
    {
        var data = await _dataService.ListarAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(estado))
        {
            data = data.Where(x => string.Equals(x.Estado, estado.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        }
        return data.Select(IdiomaBusinessMapper.ToResponse).ToList();
    }

    public async Task<IdiomaResponse> CrearAsync(CrearIdiomaRequest request, CancellationToken cancellationToken = default)
    {
        var errors = IdiomaValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var created = await _dataService.CrearAsync(IdiomaBusinessMapper.ToDataModel(request), cancellationToken);
        return IdiomaBusinessMapper.ToResponse(created);
    }

    public async Task<IdiomaResponse> ActualizarAsync(ActualizarIdiomaRequest request, CancellationToken cancellationToken = default)
    {
        var errors = IdiomaValidator.ValidateUpdate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _dataService.ObtenerPorIdAsync(request.IdiomaId, cancellationToken);
        if (current is null) throw new NotFoundException("Idioma no encontrado.");

        IdiomaBusinessMapper.ApplyUpdate(request, current);
        var updated = await _dataService.ActualizarAsync(current, cancellationToken);
        if (updated is null) throw new NotFoundException("Idioma no encontrado.");
        return IdiomaBusinessMapper.ToResponse(updated);
    }

    public async Task EliminarLogicoAsync(int idiomaId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        if (idiomaId <= 0) throw new ValidationException(new[] { "El idiomaId debe ser mayor a cero." });
        if (string.IsNullOrWhiteSpace(usuario)) throw new ValidationException(new[] { "El usuario es obligatorio." });
        if (string.IsNullOrWhiteSpace(ip)) throw new ValidationException(new[] { "La IP es obligatoria." });

        await _dataService.EliminarLogicoAsync(idiomaId, usuario.Trim(), ip.Trim(), cancellationToken);
    }
}
