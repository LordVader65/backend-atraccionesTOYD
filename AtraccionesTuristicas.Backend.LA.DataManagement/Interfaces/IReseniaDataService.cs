using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IReseniaDataService
{
    Task<ReseniaDataModel?> ObtenerPorIdAsync(int reseniaId, CancellationToken cancellationToken = default);
    Task<ReseniaDataModel?> ObtenerPorReservaIdAsync(int reservaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReseniaDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ReseniaDataModel>> ListarPorAtraccionAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<DataPageResult<ReseniaDataModel>> BuscarAsync(ReseniaFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<ReseniaDataModel> CrearAsync(ReseniaDataModel model, CancellationToken cancellationToken = default);
    Task<ReseniaDataModel?> ActualizarAsync(ReseniaDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int reseniaId, string usuario, string ip, CancellationToken cancellationToken = default);
}