using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AtraccionesTuristicas.Backend.LA.Api.Models.Clientes;

public sealed class RegistrarClienteApiRequest
{
    [Required]
    [JsonPropertyName("login")]
    public string Login { get; set; } = null!;

    [Required]
    [JsonPropertyName("password")]
    public string Password { get; set; } = null!;

    [JsonPropertyName("nombre_mostrar")]
    public string? NombreMostrar { get; set; }

    [Required]
    [JsonPropertyName("correo_usuario")]
    public string CorreoUsuario { get; set; } = null!;

    [Required]
    [JsonPropertyName("tipo_identificacion")]
    public string TipoIdentificacion { get; set; } = null!;

    [Required]
    [JsonPropertyName("numero_identificacion")]
    public string NumeroIdentificacion { get; set; } = null!;

    [JsonPropertyName("nombres")]
    public string? Nombres { get; set; }

    [JsonPropertyName("apellidos")]
    public string? Apellidos { get; set; }

    [JsonPropertyName("razon_social")]
    public string? RazonSocial { get; set; }

    [Required]
    [JsonPropertyName("correo_cliente")]
    public string CorreoCliente { get; set; } = null!;

    [JsonPropertyName("telefono")]
    public string? Telefono { get; set; }

    [JsonPropertyName("direccion")]
    public string? Direccion { get; set; }
}
