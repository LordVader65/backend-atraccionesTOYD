namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.ImagenAtraccion;

public sealed class ImagenAtraccionResponse
{
    public int ImagenId { get; set; }
    public int AtraccionId { get; set; }
    public string? ImagenUrl { get; set; }
    public string Estado { get; set; } = null!;
}
