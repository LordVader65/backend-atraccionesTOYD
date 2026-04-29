namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Destino;

public sealed class ActualizarDestinoRequest
{
    public int DestinoId { get; set; }
    public string Nombre { get; set; } = null!;
    public string Pais { get; set; } = null!;
    public string? ImagenUrl { get; set; }
    public string Estado { get; set; } = "A";
    public string UsuarioModificacion { get; set; } = null!;
    public string IpModificacion { get; set; } = null!;
}
