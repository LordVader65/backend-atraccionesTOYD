namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.IdiomaAtraccion;

public sealed class CrearIdiomaAtraccionRequest
{
    public int IdiomaId { get; set; }
    public int AtraccionId { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string Estado { get; set; } = "A";
}
