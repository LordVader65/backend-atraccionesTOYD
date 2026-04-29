using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IReservaDataService
{
    Task<ReservaDataModel?> ObtenerPorIdAsync(int reservaId, CancellationToken cancellationToken = default);
    Task<ReservaDataModel?> ObtenerPorGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default);
    Task<ReservaDataModel?> ObtenerPorCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task<ReservaDataModel?> ObtenerDetalleAsync(int reservaId, CancellationToken cancellationToken = default);
    Task<ReservaDataModel?> ObtenerDetallePorGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReservaDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<DataPageResult<ReservaDataModel>> BuscarAsync(ReservaFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<ReservaDataModel> CrearAsync(ReservaDataModel model, CancellationToken cancellationToken = default);
    Task<ReservaDataModel?> ActualizarAsync(ReservaDataModel model, CancellationToken cancellationToken = default);
    Task CancelarAsync(int reservaId, string usuario, string ip, string motivo, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int reservaId, string usuario, string ip, CancellationToken cancellationToken = default);
}