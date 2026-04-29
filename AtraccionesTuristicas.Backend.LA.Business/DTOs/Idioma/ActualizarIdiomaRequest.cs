namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Idioma;

public sealed class ActualizarIdiomaRequest
{
    public int IdiomaId { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public string Estado { get; set; } = "A";
}
