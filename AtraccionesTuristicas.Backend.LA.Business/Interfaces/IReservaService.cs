using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Reserva;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IReservaService
{
    Task<ReservaResponse?> ObtenerPorIdAsync(int reservaId, CancellationToken cancellationToken = default);
    Task<ReservaResponse?> ObtenerPorGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default);
    Task<ReservaResponse?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<ReservaResponse?> ObtenerDetalleAsync(int reservaId, CancellationToken cancellationToken = default);
    Task<ReservaResponse?> ObtenerDetallePorGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReservaResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<PagedResponse<ReservaResponse>> BuscarAsync(ReservaFiltroRequest request, CancellationToken cancellationToken = default);
    Task<ReservaResponse> CrearAsync(CrearReservaRequest request, CancellationToken cancellationToken = default);
    Task<ReservaResponse?> ActualizarAsync(ActualizarReservaRequest request, CancellationToken cancellationToken = default);
    Task CancelarAsync(CancelarReservaRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int reservaId, string usuario, string ip, CancellationToken cancellationToken = default);
}