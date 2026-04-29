using AtraccionesTuristicas.Backend.LA.Business.DTOs.UsuarioRol;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IUsuarioRolService
{
    Task<IReadOnlyCollection<UsuarioRolResponse>> ListarPorUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<UsuarioRolResponse> AsignarAsync(AsignarRolUsuarioRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int usuarioRolId, CancellationToken cancellationToken = default);
}
