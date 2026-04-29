using AtraccionesTuristicas.Backend.LA.Business.DTOs.Usuario;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IUsuarioService
{
    Task<UsuarioAdminResponse?> ObtenerPorIdAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<UsuarioAdminResponse?> ObtenerPorLoginAsync(string login, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UsuarioAdminResponse>> ListarAsync(string? estado = null, CancellationToken cancellationToken = default);
    Task<UsuarioAdminResponse> CrearAsync(CrearUsuarioAdminRequest request, CancellationToken cancellationToken = default);
    Task<UsuarioAdminResponse> ActualizarAsync(ActualizarUsuarioAdminRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int usuarioId, string usuario, string ip, CancellationToken cancellationToken = default);
}
