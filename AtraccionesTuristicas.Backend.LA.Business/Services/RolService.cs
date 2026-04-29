using AtraccionesTuristicas.Backend.LA.Business.DTOs.Rol;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class RolService : IRolService
{
    private readonly IRolDataService _data;

    public RolService(IRolDataService data)
    {
        _data = data;
    }

    public async Task<RolResponse?> ObtenerPorIdAsync(int rolId, CancellationToken cancellationToken = default)
    {
        var model = await _data.ObtenerPorIdAsync(rolId, cancellationToken);
        return model is null ? null : RolBusinessMapper.ToResponse(model);
    }

    public async Task<RolResponse?> ObtenerPorDescripcionAsync(string descripcion, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ValidationException(new[] { "La descripción del rol es obligatoria." });

        var model = await _data.ObtenerPorDescripcionAsync(descripcion.Trim(), cancellationToken);
        return model is null ? null : RolBusinessMapper.ToResponse(model);
    }

    public async Task<IReadOnlyCollection<RolResponse>> ListarAsync(string? estado = "A", CancellationToken cancellationToken = default)
    {
        var items = await _data.ListarAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(estado))
        {
            items = items.Where(x => string.Equals(x.RolEstado, estado, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return items.Select(RolBusinessMapper.ToResponse).ToList();
    }

    public async Task<RolResponse> CrearAsync(CrearRolRequest request, CancellationToken cancellationToken = default)
    {
        var errors = RolValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var existente = await _data.ObtenerPorDescripcionAsync(request.Descripcion.Trim(), cancellationToken);
        if (existente is not null)
            throw new BusinessException("Ya existe un rol con la misma descripción.");

        var creado = await _data.CrearAsync(RolBusinessMapper.ToDataModel(request), cancellationToken);
        return RolBusinessMapper.ToResponse(creado);
    }

    public async Task<RolResponse?> ActualizarAsync(ActualizarRolRequest request, CancellationToken cancellationToken = default)
    {
        var errors = RolValidator.ValidateUpdate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var actual = await _data.ObtenerPorIdAsync(request.RolId, cancellationToken);
        if (actual is null) throw new NotFoundException("Rol", request.RolId);

        var porDescripcion = await _data.ObtenerPorDescripcionAsync(request.Descripcion.Trim(), cancellationToken);
        if (porDescripcion is not null && porDescripcion.RolId != request.RolId)
            throw new BusinessException("Ya existe otro rol con la misma descripción.");

        var actualizado = await _data.ActualizarAsync(RolBusinessMapper.ToDataModel(request, actual), cancellationToken);
        return actualizado is null ? null : RolBusinessMapper.ToResponse(actualizado);
    }

    public async Task EliminarLogicoAsync(int rolId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        if (rolId <= 0) throw new ValidationException(new[] { "El rolId debe ser mayor a cero." });
        if (string.IsNullOrWhiteSpace(usuario)) throw new ValidationException(new[] { "El usuario es obligatorio." });
        if (string.IsNullOrWhiteSpace(ip)) throw new ValidationException(new[] { "La IP es obligatoria." });

        var actual = await _data.ObtenerPorIdAsync(rolId, cancellationToken);
        if (actual is null) throw new NotFoundException("Rol", rolId);

        await _data.EliminarLogicoAsync(rolId, usuario.Trim(), ip.Trim(), cancellationToken);
    }
}
