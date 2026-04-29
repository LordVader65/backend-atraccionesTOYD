using AtraccionesTuristicas.Backend.LA.Business.DTOs.UsuarioRol;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class UsuarioRolService : IUsuarioRolService
{
    private readonly IUsuarioRolDataService _usuarioRolDataService;
    private readonly IUsuarioDataService _usuarioDataService;
    private readonly IRolDataService _rolDataService;

    public UsuarioRolService(IUsuarioRolDataService usuarioRolDataService, IUsuarioDataService usuarioDataService, IRolDataService rolDataService)
    {
        _usuarioRolDataService = usuarioRolDataService;
        _usuarioDataService = usuarioDataService;
        _rolDataService = rolDataService;
    }

    public async Task<IReadOnlyCollection<UsuarioRolResponse>> ListarPorUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        if (usuarioId <= 0)
        {
            throw new ValidationException(new[] { "El usuarioId debe ser mayor a cero." });
        }

        var usuario = await _usuarioDataService.ObtenerPorIdAsync(usuarioId, cancellationToken);
        if (usuario is null)
        {
            throw new NotFoundException("Usuario no encontrado.");
        }

        var data = await _usuarioRolDataService.ListarPorUsuarioAsync(usuarioId, cancellationToken);
        return data.Select(UsuarioRolBusinessMapper.ToResponse).ToList();
    }

    public async Task<UsuarioRolResponse> AsignarAsync(AsignarRolUsuarioRequest request, CancellationToken cancellationToken = default)
    {
        var errors = UsuarioRolValidator.ValidateAsignar(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var usuario = await _usuarioDataService.ObtenerPorIdAsync(request.UsuarioId, cancellationToken);
        if (usuario is null) throw new NotFoundException("Usuario no encontrado.");

        var rol = await _rolDataService.ObtenerPorIdAsync(request.RolId, cancellationToken);
        if (rol is null) throw new NotFoundException("Rol no encontrado.");

        var existing = await _usuarioRolDataService.ObtenerPorUsuarioRolAsync(request.UsuarioId, request.RolId, cancellationToken);
        if (existing is not null)
        {
            if (string.Equals(existing.Estado, "A", StringComparison.OrdinalIgnoreCase))
            {
                return UsuarioRolBusinessMapper.ToResponse(existing);
            }

            existing.Estado = "A";
            var updated = await _usuarioRolDataService.ActualizarAsync(existing, cancellationToken);
            if (updated is null) throw new NotFoundException("No se pudo actualizar la asignación.");
            return UsuarioRolBusinessMapper.ToResponse(updated);
        }

        var created = await _usuarioRolDataService.CrearAsync(UsuarioRolBusinessMapper.ToDataModel(request), cancellationToken);
        return UsuarioRolBusinessMapper.ToResponse(created);
    }

    public async Task EliminarLogicoAsync(int usuarioRolId, CancellationToken cancellationToken = default)
    {
        if (usuarioRolId <= 0) throw new ValidationException(new[] { "El usuarioRolId debe ser mayor a cero." });
        await _usuarioRolDataService.EliminarLogicoAsync(usuarioRolId, cancellationToken);
    }
}
