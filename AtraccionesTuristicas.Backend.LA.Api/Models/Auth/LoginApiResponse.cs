using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Auth;

public class LoginApiResponse
{
    [JsonPropertyName("usu_guid")]
    public Guid UsuarioGuid { get; set; }

    [JsonPropertyName("login")]
    public string Login { get; set; } = null!;

    [JsonPropertyName("estado")]
    public string Estado { get; set; } = null!;

    [JsonPropertyName("roles")]
    public IReadOnlyCollection<string> Roles { get; set; } = Array.Empty<string>();

    [JsonPropertyName("access_token")]
    public string AccessToken { get; set; } = null!;

    [JsonPropertyName("token_type")]
    public string TokenType { get; set; } = "Bearer";

    [JsonPropertyName("expires_in")]
    public int ExpiresInSeconds { get; set; }

    [JsonPropertyName("expires_at_utc")]
    public DateTime ExpiresAtUtc { get; set; }
}
