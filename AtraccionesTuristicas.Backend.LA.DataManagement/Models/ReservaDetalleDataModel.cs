using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class ReservaDetalleDataModel
{
    public int ReservaDetalleId { get; set; }
    public Guid ReservaDetalleGuid { get; set; }
    public int ReservaId { get; set; }
    public int TicketId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public DateTime FechaIngreso { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public TicketDataModel? Ticket { get; set; }
}
