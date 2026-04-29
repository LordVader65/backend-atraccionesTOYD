using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class UsuarioRolDataModel
{
    public int UsuarioRolId { get; set; }
    public int UsuarioId { get; set; }
    public int RolId { get; set; }
    public string Estado { get; set; } = null!;
    public string UsuarioRolUsuarioIngreso { get; set; } = null!;
    public RolDataModel? Rol { get; set; }
}
