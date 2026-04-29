namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.IdiomaAtraccion;

public sealed class IdiomaAtraccionResponse
{
    public int IdiomaId { get; set; }
    public int AtraccionId { get; set; }
    public string? IdiomaDescripcion { get; set; }
    public string Estado { get; set; } = null!;
}
