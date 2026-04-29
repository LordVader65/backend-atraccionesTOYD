using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class AtraccionHorarioApiModel
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = null!;

    [JsonPropertyName("guid")]
    public Guid Guid { get; set; }

    [JsonPropertyName("fecha")]
    public DateOnly Fecha { get; set; }

    [JsonPropertyName("hora_inicio")]
    public TimeOnly HoraInicio { get; set; }

    [JsonPropertyName("hora_fin")]
    public TimeOnly? HoraFin { get; set; }

    [JsonPropertyName("capacidad_maxima")]
    public int CapacidadMaxima { get; set; }

    [JsonPropertyName("cupos_disponibles")]
    public int CuposDisponibles { get; set; }
}
