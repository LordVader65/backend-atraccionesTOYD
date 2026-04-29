using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class TicketDataModel
{
    public int TicketId { get; set; }
    public Guid TicketGuid { get; set; }
    public int AtraccionId { get; set; }
    public string Titulo { get; set; } = null!;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public string Moneda { get; set; } = null!;
    public string TipoParticipante { get; set; } = null!;
    public int MinPorReserva { get; set; }
    public int? MaxPorReserva { get; set; }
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
    public long RowVersion { get; set; }
    public AtraccionDataModel? Atraccion { get; set; }
}
