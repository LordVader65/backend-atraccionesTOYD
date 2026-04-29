using AtraccionesTuristicas.Backend.LA.Business.DTOs.AtraccionIncluye;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class AtraccionIncluyeService : IAtraccionIncluyeService
{
    private readonly IAtraccionIncluyeDataService _dataService;

    public AtraccionIncluyeService(IAtraccionIncluyeDataService dataService)
    {
        _dataService = dataService;
    }

    public async Task<IReadOnlyCollection<AtraccionIncluyeResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var list = await _dataService.ListarAsync(cancellationToken);
        return list.Select(AtraccionIncluyeBusinessMapper.ToResponse).ToList();
    }

    public async Task<AtraccionIncluyeResponse?> ObtenerAsync(int incluyeId, int atraccionId, CancellationToken cancellationToken = default)
    {
        var model = await _dataService.ObtenerPorIdAsync(incluyeId, atraccionId, cancellationToken);
        return model is null ? null : AtraccionIncluyeBusinessMapper.ToResponse(model);
    }

    public async Task<AtraccionIncluyeResponse> CrearAsync(CrearAtraccionIncluyeRequest request, CancellationToken cancellationToken = default)
    {
        var errors = AtraccionIncluyeValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ArgumentException(string.Join(" | ", errors));

        var created = await _dataService.CrearAsync(AtraccionIncluyeBusinessMapper.ToDataModel(request), cancellationToken);
        return AtraccionIncluyeBusinessMapper.ToResponse(created);
    }

    public Task EliminarLogicoAsync(int incluyeId, int atraccionId, string usuario, CancellationToken cancellationToken = default)
    {
        if (incluyeId <= 0) throw new ArgumentException("El incluyeId debe ser mayor a cero.", nameof(incluyeId));
        if (atraccionId <= 0) throw new ArgumentException("El atraccionId debe ser mayor a cero.", nameof(atraccionId));
        if (string.IsNullOrWhiteSpace(usuario)) throw new ArgumentException("El usuario es obligatorio.", nameof(usuario));

        return _dataService.EliminarLogicoAsync(incluyeId, atraccionId, usuario.Trim(), cancellationToken);
    }
}

