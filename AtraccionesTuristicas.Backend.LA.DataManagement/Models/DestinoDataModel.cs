using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class DestinoDataModel
{
    public int DestinoId { get; set; }
    public Guid DestinoGuid { get; set; }
    public string Nombre { get; set; } = null!;
    public string Pais { get; set; } = null!;
    public string? ImagenUrl { get; set; }
    public DateTime FechaIngreso { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
    public DateTime? FechaModificacion { get; set; }
    public string? UsuarioModificacion { get; set; }
    public string? IpModificacion { get; set; }
    public DateTime? FechaEliminacion { get; set; }
    public string? UsuarioEliminacion { get; set; }
    public string? IpEliminacion { get; set; }
    public string Estado { get; set; } = null!;
}