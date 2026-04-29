using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IImagenAtraccionRepository
{
    Task<ImagenAtraccionEntity?> ObtenerPorIdAsync(int img_id, int at_id, CancellationToken cancellationToken = default);
    Task<ImagenAtraccionEntity?> ObtenerPorActualizarAsync(int img_id, int at_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ImagenAtraccionEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(ImagenAtraccionEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(ImagenAtraccionEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int img_id, int at_id, string usuario, CancellationToken cancellationToken = default);
}
