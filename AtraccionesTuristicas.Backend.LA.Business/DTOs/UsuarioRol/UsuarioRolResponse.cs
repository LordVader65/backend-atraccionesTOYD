namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.UsuarioRol;

public sealed class UsuarioRolResponse
{
    public int UsuarioRolId { get; set; }
    public int UsuarioId { get; set; }
    public int RolId { get; set; }
    public string? RolDescripcion { get; set; }
    public string Estado { get; set; } = null!;
}
