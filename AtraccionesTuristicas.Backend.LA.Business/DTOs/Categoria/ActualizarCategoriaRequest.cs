namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Categoria;

public sealed class ActualizarCategoriaRequest
{
    public int CategoriaId { get; set; }
    public int? CategoriaPadreId { get; set; }
    public string Codigo { get; set; } = null!;
    public string Nombre { get; set; } = null!;
    public string Tipo { get; set; } = "TIPO";
    public string Estado { get; set; } = "A";
    public string UsuarioModificacion { get; set; } = null!;
    public string IpModificacion { get; set; } = null!;
}
