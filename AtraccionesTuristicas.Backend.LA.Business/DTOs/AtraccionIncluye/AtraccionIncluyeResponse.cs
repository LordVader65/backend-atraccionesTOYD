namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.AtraccionIncluye;

public sealed class AtraccionIncluyeResponse
{
    public int IncluyeId { get; set; }
    public int AtraccionId { get; set; }
    public string? IncluyeDescripcion { get; set; }
    public string Estado { get; set; } = null!;
}
