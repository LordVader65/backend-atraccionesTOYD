namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public sealed class PagoDataModel
{
    public int PagoId { get; set; }
    public Guid PagoGuid { get; set; }
    public int ReservaId { get; set; }
    public string Metodo { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public decimal Monto { get; set; }
    public string Moneda { get; set; } = null!;
    public string? ReferenciaExterna { get; set; }
    public string? Autorizacion { get; set; }
    public string? MensajeRespuesta { get; set; }
    public DateTime FechaIntento { get; set; }
    public DateTime? FechaConfirmacion { get; set; }
    public string OrigenCanal { get; set; } = null!;
}

public sealed class PagoFiltroDataModel
{
    public string? Estado { get; set; }
    public string? Metodo { get; set; }
    public Guid? PagoGuid { get; set; }
    public int? ReservaId { get; set; }
    public DateTime? FechaDesdeUtc { get; set; }
    public DateTime? FechaHastaUtc { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

