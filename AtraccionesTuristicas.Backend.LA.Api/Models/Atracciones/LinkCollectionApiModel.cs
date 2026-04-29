using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class LinkCollectionApiModel
{
    [JsonPropertyName("self")]
    public string? Self { get; set; }

    [JsonPropertyName("detalle")]
    public string? Detalle { get; set; }

    [JsonPropertyName("listado")]
    public string? Listado { get; set; }

    [JsonPropertyName("next")]
    public string? Next { get; set; }

    [JsonPropertyName("prev")]
    public string? Prev { get; set; }
}
