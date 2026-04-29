namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Incluye;

public sealed class CrearIncluyeRequest
{
    public string Descripcion { get; set; } = null!;
    public string Tipo { get; set; } = "INCLUYE";
}
