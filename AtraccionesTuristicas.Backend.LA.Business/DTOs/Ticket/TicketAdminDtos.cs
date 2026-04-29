namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Ticket;

public sealed class CrearTicketAdminRequest
{
    public int AtraccionId { get; set; }
    public string Titulo { get; set; } = null!;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public string Moneda { get; set; } = "USD";
    public string TipoParticipante { get; set; } = "ADULTO";
    public int MinPorReserva { get; set; } = 1;
    public int? MaxPorReserva { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
}

public sealed class ActualizarTicketAdminRequest
{
    public int TicketId { get; set; }
    public int AtraccionId { get; set; }
    public string Titulo { get; set; } = null!;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public string Moneda { get; set; } = "USD";
    public string TipoParticipante { get; set; } = "ADULTO";
    public int MinPorReserva { get; set; } = 1;
    public int? MaxPorReserva { get; set; }
    public string Estado { get; set; } = "A";
    public string UsuarioModificacion { get; set; } = null!;
    public string IpModificacion { get; set; } = null!;
}

public sealed class TicketAdminResponse : TicketResponse
{
}

