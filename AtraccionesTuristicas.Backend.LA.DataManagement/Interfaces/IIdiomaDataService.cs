using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IIdiomaDataService
{
    Task<IdiomaDataModel?> ObtenerPorIdAsync(int idiomaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<IdiomaDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IdiomaDataModel> CrearAsync(IdiomaDataModel model, CancellationToken cancellationToken = default);
    Task<IdiomaDataModel?> ActualizarAsync(IdiomaDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int idiomaId, string usuario, string ip, CancellationToken cancellationToken = default);
}