using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class AtraccionHorarioApiModel
{
    [JsonPropertyName("hor_fecha")]
    public DateOnly Fecha { get; set; }

    [JsonPropertyName("hor_hora_inicio")]
    public TimeOnly HoraInicio { get; set; }

    [JsonPropertyName("hor_hora_fin")]
    public TimeOnly? HoraFin { get; set; }

    [JsonPropertyName("cupos")]
    public int Cupos { get; set; }
}
