using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface ICategoriaAtraccionDataService
{
    Task<CategoriaAtraccionDataModel?> ObtenerPorIdAsync(int categoriaId, int atraccionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CategoriaAtraccionDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<CategoriaAtraccionDataModel> CrearAsync(CategoriaAtraccionDataModel model, CancellationToken cancellationToken = default);
    Task<CategoriaAtraccionDataModel?> ActualizarAsync(CategoriaAtraccionDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int categoriaId, int atraccionId, string usuario, CancellationToken cancellationToken = default);
}