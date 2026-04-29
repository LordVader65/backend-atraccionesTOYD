using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface ICategoriaDataService
{
    Task<CategoriaDataModel?> ObtenerPorIdAsync(int categoriaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CategoriaDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<CategoriaDataModel> CrearAsync(CategoriaDataModel model, CancellationToken cancellationToken = default);
    Task<CategoriaDataModel?> ActualizarAsync(CategoriaDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int categoriaId, string usuario, string ip, CancellationToken cancellationToken = default);
}