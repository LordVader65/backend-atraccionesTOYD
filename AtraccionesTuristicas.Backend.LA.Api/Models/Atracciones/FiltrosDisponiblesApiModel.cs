using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class FiltrosDisponiblesApiModel
{
    [JsonPropertyName("destination_filters")]
    public IReadOnlyCollection<OpcionFiltroApiModel> DestinationFilters { get; set; } = Array.Empty<OpcionFiltroApiModel>();

    [JsonPropertyName("type_filters")]
    public IReadOnlyCollection<OpcionFiltroApiModel> TypeFilters { get; set; } = Array.Empty<OpcionFiltroApiModel>();

    [JsonPropertyName("label_filters")]
    public IReadOnlyCollection<OpcionFiltroApiModel> LabelFilters { get; set; } = Array.Empty<OpcionFiltroApiModel>();

    [JsonPropertyName("min_rating_filter")]
    public IReadOnlyCollection<OpcionFiltroApiModel> MinRatingFilter { get; set; } = Array.Empty<OpcionFiltroApiModel>();

    [JsonPropertyName("time_of_day_filters")]
    public IReadOnlyCollection<OpcionFiltroApiModel> TimeOfDayFilters { get; set; } = Array.Empty<OpcionFiltroApiModel>();

    [JsonPropertyName("supported_language_filters")]
    public IReadOnlyCollection<OpcionFiltroApiModel> SupportedLanguageFilters { get; set; } = Array.Empty<OpcionFiltroApiModel>();

    [JsonPropertyName("ufi_filters")]
    public IReadOnlyCollection<OpcionFiltroApiModel> UfiFilters { get; set; } = Array.Empty<OpcionFiltroApiModel>();
}
