namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.CategoriaAtraccion;

public sealed class CategoriaAtraccionResponse
{
    public int CategoriaId { get; set; }
    public int AtraccionId { get; set; }
    public string? CategoriaNombre { get; set; }
    public string Estado { get; set; } = null!;
}
