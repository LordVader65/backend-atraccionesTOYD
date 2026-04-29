namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Idioma;

public sealed class CrearIdiomaRequest
{
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
}
