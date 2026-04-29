namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Usuario;

public sealed class CrearUsuarioAdminRequest
{
    public string Login { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Estado { get; set; } = "A";
    public string UsuarioRegistro { get; set; } = null!;
    public string IpRegistro { get; set; } = null!;
}

