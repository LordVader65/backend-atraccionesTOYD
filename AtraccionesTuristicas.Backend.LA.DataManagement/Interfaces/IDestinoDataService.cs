using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IDestinoDataService
{
    Task<DestinoDataModel?> ObtenerPorIdAsync(int destinoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<DestinoDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<DestinoDataModel> CrearAsync(DestinoDataModel model, CancellationToken cancellationToken = default);
    Task<DestinoDataModel?> ActualizarAsync(DestinoDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int destinoId, string usuario, string ip, CancellationToken cancellationToken = default);
}
