using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IUsuarioDataService
{
    Task<UsuarioDataModel?> ObtenerPorIdAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<UsuarioDataModel?> ObtenerPorLoginAsync(string login, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<UsuarioDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<UsuarioDataModel> CrearAsync(UsuarioDataModel model, CancellationToken cancellationToken = default);
    Task<UsuarioDataModel?> ActualizarAsync(UsuarioDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int usuarioId, string usuario, string ip, CancellationToken cancellationToken = default);
}
