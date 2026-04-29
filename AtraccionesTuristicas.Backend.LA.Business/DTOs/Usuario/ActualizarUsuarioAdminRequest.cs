namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Usuario;

public sealed class ActualizarUsuarioAdminRequest
{
    public int UsuarioId { get; set; }
    public string Login { get; set; } = null!;
    public string? Password { get; set; }
    public string Estado { get; set; } = null!;
    public string UsuarioModificacion { get; set; } = null!;
    public string IpModificacion { get; set; } = null!;
}

