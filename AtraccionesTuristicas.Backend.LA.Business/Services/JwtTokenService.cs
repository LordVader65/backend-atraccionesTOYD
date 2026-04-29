using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AtraccionesTuristicas.Backend.LA.Business.Configuration;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtOptions _options;

    public JwtTokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value ?? throw new ArgumentNullException(nameof(options));

        if (string.IsNullOrWhiteSpace(_options.SecretKey))
        {
            throw new InvalidOperationException("La configuración 'JwtSettings:SecretKey' es obligatoria.");
        }
    }

    public JwtTokenResult GenerateToken(int usuarioId, Guid usuarioGuid, string login, IEnumerable<string> roles)
    {
        var expirationMinutes = _options.ExpirationMinutes <= 0 ? 60 : _options.ExpirationMinutes;
        var nowUtc = DateTime.UtcNow;
        var expiresAtUtc = nowUtc.AddMinutes(expirationMinutes);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuarioGuid.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("name", login),
            new Claim("usu_id", usuarioId.ToString())
        };

        foreach (var rol in roles.Where(r => !string.IsNullOrWhiteSpace(r)).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            claims.Add(new Claim("role", rol));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: nowUtc,
            expires: expiresAtUtc,
            signingCredentials: creds);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        return new JwtTokenResult(accessToken, expirationMinutes * 60, "Bearer", expiresAtUtc);
    }
}
