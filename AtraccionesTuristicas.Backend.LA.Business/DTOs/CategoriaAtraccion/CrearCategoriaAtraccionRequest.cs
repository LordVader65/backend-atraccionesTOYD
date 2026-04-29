namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.CategoriaAtraccion;

public sealed class CrearCategoriaAtraccionRequest
{
    public int CategoriaId { get; set; }
    public int AtraccionId { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string Estado { get; set; } = "A";
}
