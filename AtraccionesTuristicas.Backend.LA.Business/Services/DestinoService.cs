using AtraccionesTuristicas.Backend.LA.Business.DTOs.Destino;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class DestinoService : IDestinoService
{
    private readonly IDestinoDataService _dataService;

    public DestinoService(IDestinoDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<DestinoResponse?> ObtenerPorIdAsync(int destinoId, CancellationToken cancellationToken = default)
    {
        if (destinoId <= 0) throw new ValidationException(new[] { "El destinoId debe ser mayor a cero." });
        var data = await _dataService.ObtenerPorIdAsync(destinoId, cancellationToken);
        return data is null ? null : DestinoBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<DestinoResponse>> ListarAsync(string? estado = null, CancellationToken cancellationToken = default)
    {
        var data = await _dataService.ListarAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(estado))
        {
            data = data.Where(x => string.Equals(x.Estado, estado.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        }
        return data.Select(DestinoBusinessMapper.ToResponse).ToList();
    }

    public async Task<DestinoResponse> CrearAsync(CrearDestinoRequest request, CancellationToken cancellationToken = default)
    {
        var errors = DestinoValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var created = await _dataService.CrearAsync(DestinoBusinessMapper.ToDataModel(request), cancellationToken);
        return DestinoBusinessMapper.ToResponse(created);
    }

    public async Task<DestinoResponse> ActualizarAsync(ActualizarDestinoRequest request, CancellationToken cancellationToken = default)
    {
        var errors = DestinoValidator.ValidateUpdate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _dataService.ObtenerPorIdAsync(request.DestinoId, cancellationToken);
        if (current is null) throw new NotFoundException("Destino no encontrado.");

        DestinoBusinessMapper.ApplyUpdate(request, current);
        var updated = await _dataService.ActualizarAsync(current, cancellationToken);
        if (updated is null) throw new NotFoundException("Destino no encontrado.");
        return DestinoBusinessMapper.ToResponse(updated);
    }

    public async Task EliminarLogicoAsync(int destinoId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        if (destinoId <= 0) throw new ValidationException(new[] { "El destinoId debe ser mayor a cero." });
        if (string.IsNullOrWhiteSpace(usuario)) throw new ValidationException(new[] { "El usuario es obligatorio." });
        if (string.IsNullOrWhiteSpace(ip)) throw new ValidationException(new[] { "La IP es obligatoria." });

        await _dataService.EliminarLogicoAsync(destinoId, usuario.Trim(), ip.Trim(), cancellationToken);
    }
}
