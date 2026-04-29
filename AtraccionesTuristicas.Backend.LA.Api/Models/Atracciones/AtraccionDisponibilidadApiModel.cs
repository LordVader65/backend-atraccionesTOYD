using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class AtraccionDisponibilidadApiModel
{
    [JsonPropertyName("disponible")]
    public bool Disponible { get; set; }

    [JsonPropertyName("disponible_hoy")]
    public bool DisponibleHoy { get; set; }

    [JsonPropertyName("proxima_fecha_disponible")]
    public DateOnly? ProximaFechaDisponible { get; set; }

    [JsonPropertyName("cupos_disponibles")]
    public int? CuposDisponibles { get; set; }
}
