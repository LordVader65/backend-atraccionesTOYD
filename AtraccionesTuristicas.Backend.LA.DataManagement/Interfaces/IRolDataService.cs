using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IRolDataService
{
    Task<RolDataModel?> ObtenerPorIdAsync(int rolId, CancellationToken cancellationToken = default);
    Task<RolDataModel?> ObtenerPorDescripcionAsync(string rolDescripcion, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<RolDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<RolDataModel> CrearAsync(RolDataModel model, CancellationToken cancellationToken = default);
    Task<RolDataModel?> ActualizarAsync(RolDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int rolId, string usuario, string ip, CancellationToken cancellationToken = default);
}
