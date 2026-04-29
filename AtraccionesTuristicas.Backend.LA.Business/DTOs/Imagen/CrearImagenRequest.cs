namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Imagen;

public sealed class CrearImagenRequest
{
    public string Url { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
}
