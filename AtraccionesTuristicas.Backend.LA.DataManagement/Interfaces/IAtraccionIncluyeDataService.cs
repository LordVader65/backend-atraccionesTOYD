using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IAtraccionIncluyeDataService
{
    Task<AtraccionIncluyeDataModel?> ObtenerPorIdAsync(int incluyeId, int atraccionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<AtraccionIncluyeDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<AtraccionIncluyeDataModel> CrearAsync(AtraccionIncluyeDataModel model, CancellationToken cancellationToken = default);
    Task<AtraccionIncluyeDataModel?> ActualizarAsync(AtraccionIncluyeDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int incluyeId, int atraccionId, string usuario, CancellationToken cancellationToken = default);
}
