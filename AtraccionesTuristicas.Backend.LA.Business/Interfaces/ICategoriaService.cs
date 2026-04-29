using AtraccionesTuristicas.Backend.LA.Business.DTOs.Categoria;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface ICategoriaService
{
    Task<CategoriaResponse?> ObtenerPorIdAsync(int categoriaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CategoriaResponse>> ListarAsync(string? estado = null, CancellationToken cancellationToken = default);
    Task<CategoriaResponse> CrearAsync(CrearCategoriaRequest request, CancellationToken cancellationToken = default);
    Task<CategoriaResponse> ActualizarAsync(ActualizarCategoriaRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int categoriaId, string usuario, string ip, CancellationToken cancellationToken = default);
}
