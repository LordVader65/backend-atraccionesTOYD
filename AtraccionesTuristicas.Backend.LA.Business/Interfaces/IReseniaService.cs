using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Resenia;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IReseniaService
{
    Task<ReseniaResponse?> ObtenerPorIdAsync(int reseniaId, CancellationToken cancellationToken = default);
    Task<ReseniaResponse?> ObtenerPorReservaIdAsync(int reservaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReseniaResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReseniaResponse>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<PagedResponse<ReseniaResponse>> BuscarAsync(ReseniaFiltroRequest request, CancellationToken cancellationToken = default);
    Task<ReseniaResponse> CrearAsync(CrearReseniaRequest request, CancellationToken cancellationToken = default);
    Task<ReseniaResponse?> ActualizarAsync(ActualizarReseniaRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int reseniaId, string usuario, string ip, CancellationToken cancellationToken = default);
}