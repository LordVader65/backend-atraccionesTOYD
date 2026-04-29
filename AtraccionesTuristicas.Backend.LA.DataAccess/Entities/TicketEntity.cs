using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class TicketEntity
{
    public int tck_id { get; set; }
    public Guid tck_guid { get; set; }
    public int at_id { get; set; }
    public string tck_titulo { get; set; } = null!;
    public string? tck_descripcion { get; set; }
    public decimal tck_precio { get; set; }
    public string tck_moneda { get; set; } = null!;
    public string tck_tipo_participante { get; set; } = null!;
    public int tck_min_por_reserva { get; set; }
    public int? tck_max_por_reserva { get; set; }

    public DateTime tck_fecha_ingreso { get; set; }
    public string tck_usuario_ingreso { get; set; } = null!;
    public string tck_ip_ingreso { get; set; } = null!;

    public DateTime? tck_fecha_mod { get; set; }
    public string? tck_usuario_mod { get; set; }
    public string? tck_ip_mod { get; set; }

    public DateTime? tck_fecha_eliminacion { get; set; }
    public string? tck_usuario_eliminacion { get; set; }
    public string? tck_ip_eliminacion { get; set; }

    public string tck_estado { get; set; } = null!;
    public long tck_row_version { get; set; }

    public AtraccionEntity atraccion { get; set; } = null!;
    public ICollection<ReservaDetalleEntity> reserva_detalles { get; set; } = new HashSet<ReservaDetalleEntity>();
}