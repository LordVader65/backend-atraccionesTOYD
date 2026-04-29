using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class UsuarioDataModel
{
    public int UsuarioId { get; set; }
    public Guid UsuarioGuid { get; set; }
    public string Login { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public DateTime FechaRegistro { get; set; }
    public string UsuarioRegistro { get; set; } = null!;
    public string IpRegistro { get; set; } = null!;
    public DateTime? FechaModificacion { get; set; }
    public string? UsuarioModificacion { get; set; }
    public string? IpModificacion { get; set; }
    public DateTime? FechaEliminacion { get; set; }
    public string? UsuarioEliminacion { get; set; }
    public string? IpEliminacion { get; set; }
    public string Estado { get; set; } = null!;
    public List<UsuarioRolDataModel> Roles { get; set; } = new();
}