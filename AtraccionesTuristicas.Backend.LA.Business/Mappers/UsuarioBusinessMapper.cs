using AtraccionesTuristicas.Backend.LA.Business.DTOs.Usuario;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class UsuarioBusinessMapper
{
    private const int BCryptWorkFactor = 11;

    public static UsuarioAdminResponse ToAdminResponse(UsuarioDataModel model)
    {
        return new UsuarioAdminResponse
        {
            UsuarioId = model.UsuarioId,
            UsuarioGuid = model.UsuarioGuid,
            Login = model.Login,
            Estado = model.Estado,
            FechaRegistro = model.FechaRegistro
        };
    }

    public static UsuarioDataModel ToDataModel(CrearUsuarioAdminRequest request)
    {
        return new UsuarioDataModel
        {
            Login = request.Login.Trim().ToLowerInvariant(),
            PasswordHash = HashPassword(request.Password),
            FechaRegistro = DateTime.UtcNow,
            UsuarioRegistro = request.UsuarioRegistro.Trim(),
            IpRegistro = request.IpRegistro.Trim(),
            Estado = string.IsNullOrWhiteSpace(request.Estado) ? "A" : request.Estado.Trim().ToUpperInvariant()
        };
    }

    public static void ApplyUpdate(ActualizarUsuarioAdminRequest request, UsuarioDataModel current)
    {
        current.Login = request.Login.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            current.PasswordHash = HashPassword(request.Password);
        }
        current.Estado = string.IsNullOrWhiteSpace(request.Estado) ? current.Estado : request.Estado.Trim().ToUpperInvariant();
        current.FechaModificacion = DateTime.UtcNow;
        current.UsuarioModificacion = request.UsuarioModificacion.Trim();
        current.IpModificacion = request.IpModificacion.Trim();
    }

    private static string HashPassword(string plainPassword)
    {
        if (string.IsNullOrEmpty(plainPassword))
        {
            throw new ArgumentException("La contraseña no puede estar vacía.", nameof(plainPassword));
        }

        return BCrypt.Net.BCrypt.HashPassword(plainPassword, BCryptWorkFactor);
    }
}
