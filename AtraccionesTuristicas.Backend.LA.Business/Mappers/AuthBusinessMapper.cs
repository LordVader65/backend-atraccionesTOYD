using AtraccionesTuristicas.Backend.LA.Business.DTOs.Auth;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class AuthBusinessMapper
{
    public static LoginResponse ToLoginResponse(
        UsuarioDataModel usuario,
        IReadOnlyCollection<string> roles,
        bool autenticado,
        JwtTokenResult? token = null)
    {
        return new LoginResponse
        {
            UsuarioId = usuario.UsuarioId,
            UsuarioGuid = usuario.UsuarioGuid,
            Login = usuario.Login,
            Estado = usuario.Estado,
            Autenticado = autenticado,
            Roles = roles,
            AccessToken = token?.AccessToken ?? string.Empty,
            TokenType = token?.TokenType ?? "Bearer",
            ExpiresInSeconds = token?.ExpiresInSeconds ?? 0,
            ExpiresAtUtc = token?.ExpiresAtUtc ?? default
        };
    }
}
