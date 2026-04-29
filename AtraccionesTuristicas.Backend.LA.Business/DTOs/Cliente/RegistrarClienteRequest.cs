namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Cliente;

public sealed class RegistrarClienteRequest
{
    public string Login { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string? NombreMostrar { get; set; }
    public string CorreoUsuario { get; set; } = null!;

    public string TipoIdentificacion { get; set; } = null!;
    public string NumeroIdentificacion { get; set; } = null!;
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public string? RazonSocial { get; set; }
    public string CorreoCliente { get; set; } = null!;
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }

    public string UsuarioRegistro { get; set; } = null!;
    public string IpRegistro { get; set; } = null!;
}
