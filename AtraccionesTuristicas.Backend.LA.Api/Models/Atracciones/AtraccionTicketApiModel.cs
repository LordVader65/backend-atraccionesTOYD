using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class AtraccionTicketApiModel
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    [JsonPropertyName("guid")]
    public Guid Guid { get; set; }

    [JsonPropertyName("titulo")]
    public string Titulo { get; set; } = null!;

    [JsonPropertyName("descripcion")]
    public string? Descripcion { get; set; }

    [JsonPropertyName("precio")]
    public decimal Precio { get; set; }

    [JsonPropertyName("moneda")]
    public string Moneda { get; set; } = "USD";

    [JsonPropertyName("tipo_participante")]
    public string TipoParticipante { get; set; } = null!;

    [JsonPropertyName("min_por_reserva")]
    public int MinPorReserva { get; set; }

    [JsonPropertyName("max_por_reserva")]
    public int? MaxPorReserva { get; set; }
}
