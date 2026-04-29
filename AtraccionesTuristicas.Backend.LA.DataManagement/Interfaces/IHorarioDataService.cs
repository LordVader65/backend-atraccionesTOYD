using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IHorarioDataService
{
    Task<HorarioDataModel?> ObtenerPorIdAsync(int horarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<HorarioDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<HorarioDataModel>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<HorarioDataModel>> ListarDisponiblesAsync(int atraccionId, DateOnly fechaDesde, DateOnly fechaHasta, CancellationToken cancellationToken = default);
    Task<DataPageResult<HorarioDataModel>> BuscarAsync(HorarioFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<HorarioDataModel> CrearAsync(HorarioDataModel model, CancellationToken cancellationToken = default);
    Task<HorarioDataModel?> ActualizarAsync(HorarioDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int horarioId, string usuario, string ip, CancellationToken cancellationToken = default);
}
