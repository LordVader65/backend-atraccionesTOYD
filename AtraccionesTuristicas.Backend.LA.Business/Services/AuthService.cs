using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Auth;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioDataService _usuarioDataService;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(IUsuarioDataService usuarioDataService, IJwtTokenService jwtTokenService)
    {
        _usuarioDataService = usuarioDataService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var errors = AuthValidator.ValidateLogin(request);
        if (errors.Count > 0)
        {
            throw new ValidationException(errors);
        }

        var usuario = await _usuarioDataService.ObtenerPorLoginAsync(request.Login, cancellationToken);
        if (usuario is null)
        {
            throw new UnauthorizedBusinessException("Usuario o contraseña inválidos.");
        }

        if (!string.Equals(usuario.Estado, "A", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedBusinessException("El usuario no se encuentra activo.");
        }

        if (string.IsNullOrWhiteSpace(usuario.PasswordHash) ||
            !BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash))
        {
            throw new UnauthorizedBusinessException("Usuario o contraseña inválidos.");
        }

        var roles = usuario.Roles
            .Where(x => string.Equals(x.Estado, "A", StringComparison.OrdinalIgnoreCase) && x.Rol is not null)
            .Select(x => x.Rol!.RolCodigo)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim().ToUpperInvariant())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var token = _jwtTokenService.GenerateToken(usuario.UsuarioId, usuario.UsuarioGuid, usuario.Login, roles);

        return AuthBusinessMapper.ToLoginResponse(usuario, roles, true, token);
    }
}
