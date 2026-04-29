using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class OpcionFiltroApiModel
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = null!;

    [JsonPropertyName("tagname")]
    public string Tagname { get; set; } = null!;

    [JsonPropertyName("product_count")]
    public int ProductCount { get; set; }

    [JsonPropertyName("image")]
    public FiltroImagenApiModel? Image { get; set; }

    [JsonPropertyName("child_filter_options")]
    public IReadOnlyCollection<OpcionFiltroApiModel>? ChildFilterOptions { get; set; }
}
