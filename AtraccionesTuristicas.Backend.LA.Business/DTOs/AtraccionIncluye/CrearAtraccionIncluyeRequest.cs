namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.AtraccionIncluye;

public sealed class CrearAtraccionIncluyeRequest
{
    public int IncluyeId { get; set; }
    public int AtraccionId { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string Estado { get; set; } = "A";
}
