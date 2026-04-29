using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IUsuarioRolDataService
{
    Task<UsuarioRolDataModel?> ObtenerPorIdAsync(int usuarioRolId, CancellationToken cancellationToken = default);
    Task<UsuarioRolDataModel?> ObtenerPorUsuarioRolAsync(int usuarioId, int rolId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UsuarioRolDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UsuarioRolDataModel>> ListarPorUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<UsuarioRolDataModel> CrearAsync(UsuarioRolDataModel model, CancellationToken cancellationToken = default);
    Task<UsuarioRolDataModel?> ActualizarAsync(UsuarioRolDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int usuarioRolId, CancellationToken cancellationToken = default);
}