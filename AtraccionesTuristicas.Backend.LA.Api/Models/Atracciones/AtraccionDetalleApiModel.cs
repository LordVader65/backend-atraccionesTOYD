using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class AtraccionDetalleApiModel : AtraccionListadoApiModel
{
    [JsonPropertyName("descripcion")]
    public string Descripcion { get; set; } = null!;

    [JsonPropertyName("imagenes")]
    public IReadOnlyCollection<string> Imagenes { get; set; } = Array.Empty<string>();

    [JsonPropertyName("incluye")]
    public IReadOnlyCollection<string> Incluye { get; set; } = Array.Empty<string>();

    [JsonPropertyName("no_incluye")]
    public IReadOnlyCollection<string> NoIncluye { get; set; } = Array.Empty<string>();

    [JsonPropertyName("punto_encuentro")]
    public string? PuntoEncuentro { get; set; }

    [JsonPropertyName("incluye_transporte")]
    public bool IncluyeTransporte { get; set; }

    [JsonPropertyName("incluye_acompaniante")]
    public bool IncluyeAcompaniante { get; set; }

    [JsonPropertyName("tickets")]
    public IReadOnlyCollection<AtraccionTicketApiModel> Tickets { get; set; } = Array.Empty<AtraccionTicketApiModel>();

    [JsonPropertyName("horarios_proximos")]
    public IReadOnlyCollection<AtraccionHorarioApiModel> HorariosProximos { get; set; } = Array.Empty<AtraccionHorarioApiModel>();
}
