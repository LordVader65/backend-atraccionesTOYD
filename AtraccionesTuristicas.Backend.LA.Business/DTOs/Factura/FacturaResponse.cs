using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Factura;

public class FacturaResponse
{
    public int FacturaId { get; set; }
    public Guid FacturaGuid { get; set; }
    public int ReservaId { get; set; }
    public string Numero { get; set; } = null!;
    public DateTime FechaEmision { get; set; }
    public decimal Total { get; set; }
    public string? Observacion { get; set; }
    public string? OrigenCanal { get; set; }
    public string Estado { get; set; } = null!;
    public string? MotivoInhabilitacion { get; set; }
}