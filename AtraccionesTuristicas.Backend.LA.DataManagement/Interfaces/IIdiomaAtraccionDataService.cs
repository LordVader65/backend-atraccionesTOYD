using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IIdiomaAtraccionDataService
{
    Task<IdiomaAtraccionDataModel?> ObtenerPorIdAsync(int idiomaId, int atraccionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<IdiomaAtraccionDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IdiomaAtraccionDataModel> CrearAsync(IdiomaAtraccionDataModel model, CancellationToken cancellationToken = default);
    Task<IdiomaAtraccionDataModel?> ActualizarAsync(IdiomaAtraccionDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int idiomaId, int atraccionId, string usuario, CancellationToken cancellationToken = default);
}
