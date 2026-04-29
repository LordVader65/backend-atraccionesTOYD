using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Atraccion;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IAtraccionService
{
    Task<AtraccionResponse?> ObtenerPorIdAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<AtraccionResponse?> ObtenerDetalleAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AtraccionResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<PagedResponse<AtraccionResponse>> BuscarAsync(AtraccionFiltroRequest request, CancellationToken cancellationToken = default);
    Task<AtraccionResponse> CrearAsync(CrearAtraccionRequest request, CancellationToken cancellationToken = default);
    Task<AtraccionResponse?> ActualizarAsync(ActualizarAtraccionRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int atraccionId, string usuario, string ip, CancellationToken cancellationToken = default);
    Task<AtraccionResponse?> ObtenerPorGuidAsync(Guid guid, CancellationToken cancellationToken = default);
    Task<AtraccionResponse?> ObtenerDetallePorGuidAsync(Guid guid, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AtraccionResponse>> ListarPorCiudadAsync(string ciudad, CancellationToken cancellationToken = default);
    Task<FiltrosDisponiblesResponse> ObtenerFiltrosAsync(string ciudad, CancellationToken cancellationToken = default);

}
