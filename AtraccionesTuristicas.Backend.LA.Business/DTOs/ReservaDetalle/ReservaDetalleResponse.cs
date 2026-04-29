namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.ReservaDetalle;

public sealed class ReservaDetalleResponse
{
    public int ReservaDetalleId { get; set; }
    public Guid ReservaDetalleGuid { get; set; }
    public int ReservaId { get; set; }
    public int TicketId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
