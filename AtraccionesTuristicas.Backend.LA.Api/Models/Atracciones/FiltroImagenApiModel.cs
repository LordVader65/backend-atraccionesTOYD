using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class FiltroImagenApiModel
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = null!;
}
