using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class ReservaDataModel
{
    public int ReservaId { get; set; }
    public Guid ReservaGuid { get; set; }
    public string Codigo { get; set; } = null!;
    public int ClienteId { get; set; }
    public int HorarioId { get; set; }
    public DateTime FechaReservaUtc { get; set; }
    public DateTime? FechaExpiracionUtc { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ValorIva { get; set; }
    public decimal Total { get; set; }
    public decimal PorcentajeIva { get; set; }
    public string Moneda { get; set; } = null!;
    public string OrigenCanal { get; set; } = null!;
    public string? CodigoExterno { get; set; }
    public string? ProveedorExterno { get; set; }
    public string? Observacion { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
    public DateTime? FechaModificacion { get; set; }
    public string? UsuarioModificacion { get; set; }
    public string? IpModificacion { get; set; }
    public DateTime? FechaCancelacionUtc { get; set; }
    public string? UsuarioCancelacion { get; set; }
    public string? IpCancelacion { get; set; }
    public string? MotivoCancelacion { get; set; }
    public string? CanceladaPor { get; set; }
    public bool RequiereReembolso { get; set; }
    public long RowVersion { get; set; }
    public string Estado { get; set; } = null!;
    public ClienteDataModel? Cliente { get; set; }
    public HorarioDataModel? Horario { get; set; }
}