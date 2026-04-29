namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IJwtTokenService
{
    JwtTokenResult GenerateToken(int usuarioId, Guid usuarioGuid, string login, IEnumerable<string> roles);
}

public sealed record JwtTokenResult(string AccessToken, int ExpiresInSeconds, string TokenType, DateTime ExpiresAtUtc);
