using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Auth;

public class LoginApiRequest
{
    [Required]
    [JsonPropertyName("login")]
    public string Login { get; set; } = null!;

    [Required]
    [JsonPropertyName("password")]
    public string Password { get; set; } = null!;
}
