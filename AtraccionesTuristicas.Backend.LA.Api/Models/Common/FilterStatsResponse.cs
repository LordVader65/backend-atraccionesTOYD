using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Common;

public class FilterStatsResponse
{
    [JsonPropertyName("filtered_product_count")]
    public long FilteredProductCount { get; set; }

    [JsonPropertyName("unfiltered_product_count")]
    public long UnfilteredProductCount { get; set; }
}
