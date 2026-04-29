using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class AtraccionTicketApiModel
{
    [JsonPropertyName("tck_guid")]
    public Guid TckGuid { get; set; }

    [JsonPropertyName("tipo")]
    public string Tipo { get; set; } = null!;

    [JsonPropertyName("precio")]
    public decimal Precio { get; set; }

    [JsonPropertyName("moneda")]
    public string Moneda { get; set; } = "USD";
}
