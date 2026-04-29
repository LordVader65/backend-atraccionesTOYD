using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IIncluyeDataService
{
    Task<IncluyeDataModel?> ObtenerPorIdAsync(int incluyeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<IncluyeDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IncluyeDataModel> CrearAsync(IncluyeDataModel model, CancellationToken cancellationToken = default);
    Task<IncluyeDataModel?> ActualizarAsync(IncluyeDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int incluyeId, CancellationToken cancellationToken = default);
}
