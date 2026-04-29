using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Horario;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IHorarioService
{
    Task<HorarioResponse?> ObtenerPorIdAsync(int horarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<HorarioResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<HorarioResponse>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<HorarioResponse>> ListarDisponiblesAsync(int atraccionId, DateOnly fechaDesde, DateOnly fechaHasta, CancellationToken cancellationToken = default);
    Task<PagedResponse<HorarioResponse>> BuscarAsync(HorarioFiltroRequest request, CancellationToken cancellationToken = default);

    Task<HorarioAdminResponse> CrearAdminAsync(CrearHorarioAdminRequest request, CancellationToken cancellationToken = default);
    Task<HorarioAdminResponse> ActualizarAdminAsync(ActualizarHorarioAdminRequest request, CancellationToken cancellationToken = default);
    Task EliminarLogicoAdminAsync(int horarioId, string usuario, string ip, CancellationToken cancellationToken = default);
}
