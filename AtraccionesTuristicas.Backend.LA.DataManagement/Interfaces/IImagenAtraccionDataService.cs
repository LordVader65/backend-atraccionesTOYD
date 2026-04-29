using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IImagenAtraccionDataService
{
    Task<ImagenAtraccionDataModel?> ObtenerPorIdAsync(int imagenId, int atraccionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ImagenAtraccionDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<ImagenAtraccionDataModel> CrearAsync(ImagenAtraccionDataModel model, CancellationToken cancellationToken = default);
    Task<ImagenAtraccionDataModel?> ActualizarAsync(ImagenAtraccionDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int imagenId, int atraccionId, string usuario, CancellationToken cancellationToken = default);
}
