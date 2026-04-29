using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Common;

public class ApiErrorResponse
{
    [JsonPropertyName("status")]
    public int Status { get; set; }

    [JsonPropertyName("error")]
    public string Error { get; set; } = null!;

    [JsonPropertyName("details")]
    public IReadOnlyCollection<string> Details { get; set; } = Array.Empty<string>();

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("path")]
    public string Path { get; set; } = null!;

    public static ApiErrorResponse Create(
        int status,
        string error,
        string path,
        IReadOnlyCollection<string>? details = null)
    {
        return new ApiErrorResponse
        {
            Status = status,
            Error = error,
            Details = details ?? Array.Empty<string>(),
            Timestamp = DateTime.UtcNow,
            Path = path
        };
    }
}
