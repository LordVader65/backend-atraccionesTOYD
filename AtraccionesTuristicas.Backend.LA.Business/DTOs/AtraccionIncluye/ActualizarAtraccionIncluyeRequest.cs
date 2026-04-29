namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.AtraccionIncluye;

public sealed class ActualizarAtraccionIncluyeRequest
{
    public int IncluyeId { get; set; }
    public int AtraccionId { get; set; }
    public string Estado { get; set; } = "A";
    public string UsuarioIngreso { get; set; } = null!;
}
