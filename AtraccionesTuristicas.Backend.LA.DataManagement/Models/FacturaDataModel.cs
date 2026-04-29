using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class FacturaDataModel
{
    public int FacturaId { get; set; }
    public Guid FacturaGuid { get; set; }
    public int ReservaId { get; set; }
    public string Numero { get; set; } = null!;
    public DateTime FechaEmision { get; set; }
    public decimal Total { get; set; }
    public string? Observacion { get; set; }
    public string? OrigenCanal { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
    public DateTime? FechaModificacion { get; set; }
    public string? UsuarioModificacion { get; set; }
    public string? IpModificacion { get; set; }
    public DateTime? FechaEliminacion { get; set; }
    public string? UsuarioEliminacion { get; set; }
    public string? IpEliminacion { get; set; }
    public string Estado { get; set; } = null!;
    public string? MotivoInhabilitacion { get; set; }
    public long RowVersion { get; set; }
    public DatosFacturacionDataModel? DatosFacturacion { get; set; }
}
