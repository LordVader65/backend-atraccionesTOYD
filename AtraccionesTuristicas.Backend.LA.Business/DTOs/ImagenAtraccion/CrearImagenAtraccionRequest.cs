namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.ImagenAtraccion;

public sealed class CrearImagenAtraccionRequest
{
    public int ImagenId { get; set; }
    public int AtraccionId { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string Estado { get; set; } = "A";
}
