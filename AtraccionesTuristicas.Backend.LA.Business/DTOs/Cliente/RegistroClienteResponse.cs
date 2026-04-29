namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Cliente;

public sealed class RegistroClienteResponse
{
    public int UsuarioId { get; set; }
    public Guid UsuarioGuid { get; set; }
    public string Login { get; set; } = null!;

    public int ClienteId { get; set; }
    public Guid ClienteGuid { get; set; }

    public IReadOnlyCollection<string> Roles { get; set; } = Array.Empty<string>();
}
