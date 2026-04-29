using System;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Usuario;

public sealed class UsuarioAdminResponse
{
    public int UsuarioId { get; set; }
    public Guid UsuarioGuid { get; set; }
    public string Login { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public DateTime FechaRegistro { get; set; }
}

