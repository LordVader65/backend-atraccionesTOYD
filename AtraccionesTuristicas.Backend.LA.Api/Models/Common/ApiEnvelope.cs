using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Common;

public class ApiEnvelope<T>
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = null!;

    [JsonPropertyName("data")]
    public T? Data { get; set; }

    [JsonPropertyName("pagination")]
    public PaginationResponse? Pagination { get; set; }

    [JsonPropertyName("filter_stats")]
    public FilterStatsResponse? FilterStats { get; set; }

    [JsonPropertyName("sorters")]
    public IReadOnlyCollection<SorterResponse>? Sorters { get; set; }

    [JsonPropertyName("default_sorter")]
    public SorterResponse? DefaultSorter { get; set; }

    [JsonPropertyName("_links")]
    public object? _Links { get; set; }

    public static ApiEnvelope<T> Ok(
        T data,
        string message = "Consulta exitosa",
        int status = StatusCodes.Status200OK)
    {
        return new ApiEnvelope<T>
        {
            Status = status,
            Message = message,
            Data = data
        };
    }
}
