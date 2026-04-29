using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IImagenRepository
{
    Task<ImagenEntity?> ObtenerPorIdAsync(int img_id, CancellationToken cancellationToken = default);
    Task<ImagenEntity?> ObtenerPorActualizarAsync(int img_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<ImagenEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(ImagenEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(ImagenEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int img_id, string usuario, string ip, CancellationToken cancellationToken = default);
}