using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class RolDataModel
{
    public int RolId { get; set; }
    public Guid RolGuid { get; set; }
    public string RolCodigo { get; set; } = null!;
    public string RolDescripcion { get; set; } = null!;
    public DateTime RolFechaIngreso { get; set; }
    public string RolUsuarioIngreso { get; set; } = null!;
    public string RolIpIngreso { get; set; } = null!;
    public DateTime? RolFechaEliminacion { get; set; }
    public string? RolUsuarioEliminacion { get; set; }
    public string? RolIpEliminacion { get; set; }
    public string RolEstado { get; set; } = null!;
}
