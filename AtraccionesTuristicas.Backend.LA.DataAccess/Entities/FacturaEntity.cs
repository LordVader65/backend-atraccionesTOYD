using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class FacturaEntity
{
    public int fac_id { get; set; }
    public Guid fac_guid { get; set; }
    public int rev_id { get; set; }
    public int? pag_id { get; set; }
    public string fac_numero { get; set; } = null!;
    public DateTime fac_fecha_emision { get; set; }
    public decimal fac_subtotal { get; set; }
    public decimal fac_valor_iva { get; set; }
    public decimal fac_total { get; set; }
    public string fac_moneda { get; set; } = null!;
    public string? fac_observacion { get; set; }
    public string fac_origen_canal { get; set; } = null!;

    public string fac_usuario_ingreso { get; set; } = null!;
    public string fac_ip_ingreso { get; set; } = null!;

    public DateTime? fac_fecha_mod { get; set; }
    public string? fac_usuario_mod { get; set; }
    public string? fac_ip_mod { get; set; }

    public DateTime? fac_fecha_eliminacion { get; set; }
    public string? fac_usuario_eliminacion { get; set; }
    public string? fac_ip_eliminacion { get; set; }

    public string fac_estado { get; set; } = null!;
    public string? fac_estado_sri { get; set; }
    public string? fac_clave_acceso { get; set; }
    public string? fac_url_pdf { get; set; }
    public string? fac_url_xml { get; set; }
    public string? fac_motivo_inhabilitacion { get; set; }
    public long fac_row_version { get; set; }

    public ReservaEntity reserva { get; set; } = null!;
    public PagoEntity? pago { get; set; }
    public ICollection<DatosFacturacionEntity> datos_facturacion { get; set; } = new HashSet<DatosFacturacionEntity>();
}