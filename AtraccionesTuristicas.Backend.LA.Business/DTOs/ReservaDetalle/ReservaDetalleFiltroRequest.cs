namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.ReservaDetalle;

public sealed class ReservaDetalleFiltroRequest
{
    public int? ReservaId { get; set; }
    public int? TicketId { get; set; }
    public string? Estado { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
