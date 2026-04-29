namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.UsuarioRol;

public sealed class AsignarRolUsuarioRequest
{
    public int UsuarioId { get; set; }
    public int RolId { get; set; }
    public string Estado { get; set; } = "A";
}

