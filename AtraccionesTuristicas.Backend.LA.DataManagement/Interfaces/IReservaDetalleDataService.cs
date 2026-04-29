using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IReservaDetalleDataService
{
    Task<ReservaDetalleDataModel?> ObtenerPorIdAsync(int reservaDetalleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReservaDetalleDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReservaDetalleDataModel>> ListarPorReservaAsync(int reservaId, CancellationToken cancellationToken = default);
    Task<DataPageResult<ReservaDetalleDataModel>> BuscarAsync(ReservaDetalleFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<ReservaDetalleDataModel> CrearAsync(ReservaDetalleDataModel model, CancellationToken cancellationToken = default);
    Task<ReservaDetalleDataModel?> ActualizarAsync(ReservaDetalleDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int reservaDetalleId, string usuario, string ip, CancellationToken cancellationToken = default);
}