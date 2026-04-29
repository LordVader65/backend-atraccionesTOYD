using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IUsuarioRepository
{
    Task<UsuarioEntity?> ObtenerPorIdAsync(int usu_id, CancellationToken cancellationToken = default);
    Task<UsuarioEntity?> ObtenerPorActualizarAsync(int usu_id, CancellationToken cancellationToken = default);
    Task<UsuarioEntity?> ObtenerPorLoginAsync(string usu_login, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UsuarioEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(UsuarioEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(UsuarioEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int usu_id, string usuario, string ip, CancellationToken cancellationToken = default);
}