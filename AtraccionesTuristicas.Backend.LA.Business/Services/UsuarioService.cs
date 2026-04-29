using AtraccionesTuristicas.Backend.LA.Business.DTOs.Usuario;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioDataService _usuarioDataService;

    public UsuarioService(IUsuarioDataService usuarioDataService)
    {
        _usuarioDataService = usuarioDataService;
    }

    public async Task<UsuarioAdminResponse?> ObtenerPorIdAsync(int usuarioId, CancellationToken cancellationToken = default)
    {
        if (usuarioId <= 0)
        {
            throw new ValidationException(new[] { "El usuarioId debe ser mayor a cero." });
        }

        var data = await _usuarioDataService.ObtenerPorIdAsync(usuarioId, cancellationToken);
        return data is null ? null : UsuarioBusinessMapper.ToAdminResponse(data);
    }

    public async Task<UsuarioAdminResponse?> ObtenerPorLoginAsync(string login, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ValidationException(new[] { "El login es obligatorio." });
        }

        var data = await _usuarioDataService.ObtenerPorLoginAsync(login.Trim(), cancellationToken);
        return data is null ? null : UsuarioBusinessMapper.ToAdminResponse(data);
    }

    public async Task<IReadOnlyCollection<UsuarioAdminResponse>> ListarAsync(string? estado = null, CancellationToken cancellationToken = default)
    {
        var data = await _usuarioDataService.ListarAsync(cancellationToken);

        if (!string.IsNullOrWhiteSpace(estado))
        {
            data = data.Where(x => string.Equals(x.Estado, estado.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return data.Select(UsuarioBusinessMapper.ToAdminResponse).ToList();
    }

    public async Task<UsuarioAdminResponse> CrearAsync(CrearUsuarioAdminRequest request, CancellationToken cancellationToken = default)
    {
        var errors = UsuarioValidator.ValidateCreate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var existing = await _usuarioDataService.ObtenerPorLoginAsync(request.Login.Trim(), cancellationToken);
        if (existing is not null)
        {
            throw new ValidationException(new[] { "Ya existe un usuario con el mismo login." });
        }

        var model = UsuarioBusinessMapper.ToDataModel(request);
        var created = await _usuarioDataService.CrearAsync(model, cancellationToken);
        return UsuarioBusinessMapper.ToAdminResponse(created);
    }

    public async Task<UsuarioAdminResponse> ActualizarAsync(ActualizarUsuarioAdminRequest request, CancellationToken cancellationToken = default)
    {
        var errors = UsuarioValidator.ValidateUpdate(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var current = await _usuarioDataService.ObtenerPorIdAsync(request.UsuarioId, cancellationToken);
        if (current is null)
        {
            throw new NotFoundException("Usuario no encontrado.");
        }

        var other = await _usuarioDataService.ObtenerPorLoginAsync(request.Login.Trim(), cancellationToken);
        if (other is not null && other.UsuarioId != request.UsuarioId)
        {
            throw new ValidationException(new[] { "Ya existe un usuario con el mismo login." });
        }

        UsuarioBusinessMapper.ApplyUpdate(request, current);

        var updated = await _usuarioDataService.ActualizarAsync(current, cancellationToken);
        if (updated is null)
        {
            throw new NotFoundException("Usuario no encontrado.");
        }

        return UsuarioBusinessMapper.ToAdminResponse(updated);
    }

    public async Task EliminarLogicoAsync(int usuarioId, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        if (usuarioId <= 0) throw new ValidationException(new[] { "El usuarioId debe ser mayor a cero." });
        if (string.IsNullOrWhiteSpace(usuario)) throw new ValidationException(new[] { "El usuario es obligatorio." });
        if (string.IsNullOrWhiteSpace(ip)) throw new ValidationException(new[] { "La IP es obligatoria." });

        await _usuarioDataService.EliminarLogicoAsync(usuarioId, usuario.Trim(), ip.Trim(), cancellationToken);
    }
}
