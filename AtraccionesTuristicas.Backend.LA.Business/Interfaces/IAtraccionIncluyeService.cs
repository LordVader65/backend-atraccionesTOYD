using AtraccionesTuristicas.Backend.LA.Business.DTOs.AtraccionIncluye;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IAtraccionIncluyeService
{
    Task<IReadOnlyCollection<AtraccionIncluyeResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<AtraccionIncluyeResponse?> ObtenerAsync(int incluyeId, int atraccionId, CancellationToken cancellationToken = default);
    Task<AtraccionIncluyeResponse> CrearAsync(CrearAtraccionIncluyeRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int incluyeId, int atraccionId, string usuario, CancellationToken cancellationToken = default);
}

