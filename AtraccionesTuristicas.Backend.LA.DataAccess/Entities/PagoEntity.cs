using System;
using System.Collections.Generic;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class PagoEntity
{
    public int pag_id { get; set; }
    public Guid pag_guid { get; set; }
    public int rev_id { get; set; }
    public string pag_metodo { get; set; } = null!;
    public string pag_estado { get; set; } = null!;
    public decimal pag_monto { get; set; }
    public string pag_moneda { get; set; } = null!;
    public string? pag_referencia_externa { get; set; }
    public string? pag_autorizacion { get; set; }
    public string? pag_mensaje_respuesta { get; set; }
    public DateTime pag_fecha_intento { get; set; }
    public DateTime? pag_fecha_confirmacion { get; set; }
    public string pag_origen_canal { get; set; } = null!;
    public string pag_usuario_ingreso { get; set; } = null!;
    public string pag_ip_ingreso { get; set; } = null!;

    public ReservaEntity reserva { get; set; } = null!;
    public ICollection<FacturaEntity> facturas { get; set; } = new HashSet<FacturaEntity>();
}

