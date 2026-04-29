namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.CategoriaAtraccion;

public sealed class ActualizarCategoriaAtraccionRequest
{
    public int CategoriaId { get; set; }
    public int AtraccionId { get; set; }
    public string Estado { get; set; } = "A";
    public string UsuarioIngreso { get; set; } = null!;
}
