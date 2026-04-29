namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Incluye;

public sealed class ActualizarIncluyeRequest
{
    public int IncluyeId { get; set; }
    public string Descripcion { get; set; } = null!;
    public string Tipo { get; set; } = "INCLUYE";
    public string Estado { get; set; } = "A";
}
