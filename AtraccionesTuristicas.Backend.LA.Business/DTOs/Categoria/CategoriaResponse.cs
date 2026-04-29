using System;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Categoria;

public sealed class CategoriaResponse
{
    public int CategoriaId { get; set; }
    public Guid CategoriaGuid { get; set; }
    public int? CategoriaPadreId { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Tipo { get; set; } = null!;
    public string Estado { get; set; } = null!;
}
