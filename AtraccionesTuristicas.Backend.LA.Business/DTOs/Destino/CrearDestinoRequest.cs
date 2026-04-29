namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Destino;

public sealed class CrearDestinoRequest
{
    public string Nombre { get; set; } = null!;
    public string Pais { get; set; } = null!;
    public string? ImagenUrl { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
}
