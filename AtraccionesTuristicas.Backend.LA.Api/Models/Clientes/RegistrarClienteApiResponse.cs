using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Clientes;

public sealed class RegistrarClienteApiResponse
{
    [JsonPropertyName("usu_id")]
    public int UsuarioId { get; set; }

    [JsonPropertyName("usu_guid")]
    public Guid UsuarioGuid { get; set; }

    [JsonPropertyName("login")]
    public string Login { get; set; } = null!;

    [JsonPropertyName("cli_id")]
    public int ClienteId { get; set; }

    [JsonPropertyName("cli_guid")]
    public Guid ClienteGuid { get; set; }

    [JsonPropertyName("roles")]
    public IReadOnlyCollection<string> Roles { get; set; } = Array.Empty<string>();
}
