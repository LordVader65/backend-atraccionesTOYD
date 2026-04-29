using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class ReservaDetalleEntity
{
    public int rdet_id { get; set; }
    public Guid rdet_guid { get; set; }
    public int rev_id { get; set; }
    public int tck_id { get; set; }

    public int rdet_cantidad { get; set; }
    public decimal rdet_precio_unit { get; set; }
    public decimal rdet_subtotal { get; set; }

    public DateTime rdet_fecha_ingreso { get; set; }
    public string rdet_usuario_ingreso { get; set; } = null!;
    public string rdet_ip_ingreso { get; set; } = null!;

    public string rdet_estado { get; set; } = null!;

    public ReservaEntity reserva { get; set; } = null!;
    public TicketEntity ticket { get; set; } = null!;
}
