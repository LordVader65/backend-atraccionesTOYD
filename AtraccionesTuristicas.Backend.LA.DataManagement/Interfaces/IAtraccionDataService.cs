using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IAtraccionDataService
{
    Task<AtraccionDataModel?> ObtenerPorIdAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<AtraccionDataModel?> ObtenerDetalleAsync(int atraccionId, CancellationToken cancellationToken = default);
    Task<DataPageResult<AtraccionDataModel>> BuscarAsync(AtraccionFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AtraccionDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<AtraccionDataModel> CrearAsync(AtraccionDataModel model, CancellationToken cancellationToken = default);
    Task<AtraccionDataModel?> ActualizarAsync(AtraccionDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int atraccionId, string usuario, string ip, CancellationToken cancellationToken = default);
    Task<AtraccionDataModel?> ObtenerPorGuidAsync(Guid atraccionGuid, CancellationToken cancellationToken = default);
    Task<AtraccionDataModel?> ObtenerDetallePorGuidAsync(Guid atraccionGuid, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AtraccionDataModel>> ListarPorCiudadAsync(string ciudad, CancellationToken cancellationToken = default);
}
