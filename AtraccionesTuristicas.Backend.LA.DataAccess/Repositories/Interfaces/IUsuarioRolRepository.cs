using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IUsuarioRolRepository
{
    Task<UsuarioRolEntity?> ObtenerPorIdAsync(int usu_rol_id, CancellationToken cancellationToken = default);
    Task<UsuarioRolEntity?> ObtenerPorActualizarAsync(int usu_rol_id, CancellationToken cancellationToken = default);
    Task<UsuarioRolEntity?> ObtenerPorUsuarioRolAsync(int usu_id, int rol_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UsuarioRolEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UsuarioRolEntity>> ListarPorUsuarioAsync(int usu_id, CancellationToken cancellationToken = default);
    Task InsertarAsync(UsuarioRolEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(UsuarioRolEntity entity, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int usu_rol_id, CancellationToken cancellationToken = default);
}
