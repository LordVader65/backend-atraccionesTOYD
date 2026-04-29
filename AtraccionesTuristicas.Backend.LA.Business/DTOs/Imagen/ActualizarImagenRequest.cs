namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Imagen;

public sealed class ActualizarImagenRequest
{
    public int ImagenId { get; set; }
    public string Url { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string Estado { get; set; } = "A";
}
