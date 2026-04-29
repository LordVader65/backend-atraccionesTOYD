using AtraccionesTuristicas.Backend.LA.Business.DTOs.Rol;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IRolService
{
    Task<RolResponse?> ObtenerPorIdAsync(int rolId, CancellationToken cancellationToken = default);
    Task<RolResponse?> ObtenerPorDescripcionAsync(string descripcion, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<RolResponse>> ListarAsync(string? estado = "A", CancellationToken cancellationToken = default);
    Task<RolResponse> CrearAsync(CrearRolRequest request, CancellationToken cancellationToken = default);
    Task<RolResponse?> ActualizarAsync(ActualizarRolRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int rolId, string usuario, string ip, CancellationToken cancellationToken = default);
}
