using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Ticket;

public class TicketResponse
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
    public string Estado { get; set; } = null!;
}
