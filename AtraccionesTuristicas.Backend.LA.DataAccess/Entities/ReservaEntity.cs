using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class ReservaEntity
{
    public int rev_id { get; set; }
    public Guid rev_guid { get; set; }
    public string rev_codigo { get; set; } = null!;
    public int cli_id { get; set; }
    public int hor_id { get; set; }
    public DateTime rev_fecha_reserva_utc { get; set; }
    public DateTime? rev_fecha_expiracion_utc { get; set; }

    public decimal rev_subtotal { get; set; }
    public decimal rev_valor_iva { get; set; }
    public decimal rev_total { get; set; }
    public decimal rev_porcentaje_iva { get; set; }
    public string rev_moneda { get; set; } = null!;
    public string rev_origen_canal { get; set; } = null!;
    public string? rev_codigo_externo { get; set; }
    public string? rev_proveedor_externo { get; set; }
    public string? rev_observacion { get; set; }

    public string rev_usuario_ingreso { get; set; } = null!;
    public string rev_ip_ingreso { get; set; } = null!;

    public DateTime? rev_fecha_mod { get; set; }
    public string? rev_usuario_mod { get; set; }
    public string? rev_ip_mod { get; set; }

    public DateTime? rev_fecha_cancelacion_utc { get; set; }
    public string? rev_usuario_cancelacion { get; set; }
    public string? rev_ip_cancelacion { get; set; }
    public string? rev_motivo_cancelacion { get; set; }
    public string? rev_cancelada_por { get; set; }
    public bool rev_requiere_reembolso { get; set; }
    public long rev_row_version { get; set; }

    public string rev_estado { get; set; } = null!;

    public ClienteEntity cliente { get; set; } = null!;
    public HorarioEntity horario { get; set; } = null!;
    public ICollection<ReservaDetalleEntity> reserva_detalles { get; set; } = new HashSet<ReservaDetalleEntity>();
    public ICollection<PagoEntity> pagos { get; set; } = new HashSet<PagoEntity>();
    public ICollection<FacturaEntity> facturas { get; set; } = new HashSet<FacturaEntity>();
    public ICollection<ReservaEstadoHistorialEntity> reserva_estado_historial { get; set; } = new HashSet<ReservaEstadoHistorialEntity>();
    public ICollection<ReseniaEntity> resenias { get; set; } = new HashSet<ReseniaEntity>();
}
