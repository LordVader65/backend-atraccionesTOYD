using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IClienteDataService
{
    Task<ClienteDataModel?> ObtenerPorIdAsync(int clienteId, CancellationToken cancellationToken = default);
    Task<ClienteDataModel?> ObtenerPorGuidAsync(Guid clienteGuid, CancellationToken cancellationToken = default);
    Task<ClienteDataModel?> ObtenerPorNumeroIdentificacionAsync(string numeroIdentificacion, CancellationToken cancellationToken = default);
    Task<DataPageResult<ClienteDataModel>> BuscarAsync(ClienteFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ClienteDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ClienteDataModel> CrearAsync(ClienteDataModel model, CancellationToken cancellationToken = default);
    Task<ClienteDataModel?> ActualizarAsync(ClienteDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int clienteId, string usuario, string ip, CancellationToken cancellationToken = default);
}