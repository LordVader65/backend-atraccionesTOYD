using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class ReseniaDataModel
{
    public int ReseniaId { get; set; }
    public Guid ReseniaGuid { get; set; }
    public int AtraccionId { get; set; }
    public int ReservaId { get; set; }
    public string? Comentario { get; set; }
    public short Rating { get; set; }
    public DateTime FechaCreacion { get; set; }
    public string UsuarioCreacion { get; set; } = null!;
    public string IpCreacion { get; set; } = null!;
    public DateTime? FechaModificacion { get; set; }
    public string? UsuarioModificacion { get; set; }
    public string? IpModificacion { get; set; }
    public DateTime? FechaEliminacion { get; set; }
    public string? UsuarioEliminacion { get; set; }
    public string? IpEliminacion { get; set; }
    public string Estado { get; set; } = null!;
}
