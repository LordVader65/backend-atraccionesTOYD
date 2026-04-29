using System;
using System.Collections.Generic;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Auth;

public class LoginResponse
{
    public int UsuarioId { get; set; }
    public Guid UsuarioGuid { get; set; }
    public string Login { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public bool Autenticado { get; set; }
    public IReadOnlyCollection<string> Roles { get; set; } = Array.Empty<string>();
    public string AccessToken { get; set; } = null!;
    public string TokenType { get; set; } = "Bearer";
    public int ExpiresInSeconds { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
}
