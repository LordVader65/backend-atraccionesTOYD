using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IImagenDataService
{
    Task<ImagenDataModel?> ObtenerPorIdAsync(int imagenId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ImagenDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ImagenDataModel> CrearAsync(ImagenDataModel model, CancellationToken cancellationToken = default);
    Task<ImagenDataModel?> ActualizarAsync(ImagenDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int imagenId, string usuario, string ip, CancellationToken cancellationToken = default);
}
