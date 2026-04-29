using AtraccionesTuristicas.Backend.LA.Business.DTOs.CategoriaAtraccion;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface ICategoriaAtraccionService
{
    Task<IReadOnlyCollection<CategoriaAtraccionResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<CategoriaAtraccionResponse> CrearAsync(CrearCategoriaAtraccionRequest request, CancellationToken cancellationToken = default);
    Task<CategoriaAtraccionResponse> ActualizarAsync(ActualizarCategoriaAtraccionRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int categoriaId, int atraccionId, string usuario, CancellationToken cancellationToken = default);
}
