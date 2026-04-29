namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Categoria;

public sealed class CrearCategoriaRequest
{
    public int? CategoriaPadreId { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Tipo { get; set; } = "TIPO";
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
}
