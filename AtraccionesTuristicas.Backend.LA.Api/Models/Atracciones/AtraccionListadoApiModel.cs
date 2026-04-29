using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;

public class AtraccionListadoApiModel
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = null!;

    [JsonPropertyName("ciudad")]
    public string Ciudad { get; set; } = null!;

    [JsonPropertyName("pais")]
    public string Pais { get; set; } = null!;

    [JsonPropertyName("tipo_tagname")]
    public string TipoTagname { get; set; } = null!;

    [JsonPropertyName("tipo_nombre")]
    public string TipoNombre { get; set; } = null!;

    [JsonPropertyName("subtipo_tagname")]
    public string? SubtipoTagname { get; set; }

    [JsonPropertyName("subtipo_nombre")]
    public string? SubtipoNombre { get; set; }

    [JsonPropertyName("etiquetas")]
    public IReadOnlyCollection<string> Etiquetas { get; set; } = Array.Empty<string>();

    [JsonPropertyName("descripcion_corta")]
    public string DescripcionCorta { get; set; } = null!;

    [JsonPropertyName("imagen_principal")]
    public string ImagenPrincipal { get; set; } = null!;

    [JsonPropertyName("duracion_minutos")]
    public int DuracionMinutos { get; set; }

    [JsonPropertyName("precio_desde")]
    public decimal PrecioDesde { get; set; }

    [JsonPropertyName("moneda")]
    public string Moneda { get; set; } = "USD";

    [JsonPropertyName("calificacion")]
    public decimal Calificacion { get; set; }

    [JsonPropertyName("total_resenas")]
    public int TotalResenas { get; set; }

    [JsonPropertyName("idiomas_disponibles")]
    public IReadOnlyCollection<string> IdiomasDisponibles { get; set; } = Array.Empty<string>();

    [JsonPropertyName("disponibilidad")]
    public AtraccionDisponibilidadApiModel Disponibilidad { get; set; } = new();

    [JsonPropertyName("_links")]
    public LinkCollectionApiModel _Links { get; set; } = new();
}
