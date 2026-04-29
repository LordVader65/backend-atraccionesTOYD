using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class HorarioEntity
{
    public int hor_id { get; set; }
    public Guid hor_guid { get; set; }
    public int at_id { get; set; }
    public DateOnly hor_fecha { get; set; }
    public TimeOnly hor_hora_inicio { get; set; }
    public TimeOnly? hor_hora_fin { get; set; }
    public int hor_capacidad_maxima { get; set; }
    public int hor_cupos_disponibles { get; set; }
    public int hor_cupos_bloqueados { get; set; }

    public DateTime hor_fecha_ingreso { get; set; }
    public string hor_usuario_ingreso { get; set; } = null!;
    public string hor_ip_ingreso { get; set; } = null!;

    public DateTime? hor_fecha_mod { get; set; }
    public string? hor_usuario_mod { get; set; }
    public string? hor_ip_mod { get; set; }

    public DateTime? hor_fecha_eliminacion { get; set; }
    public string? hor_usuario_eliminacion { get; set; }
    public string? hor_ip_eliminacion { get; set; }

    public string hor_estado { get; set; } = null!;
    public long hor_row_version { get; set; }

    public AtraccionEntity atraccion { get; set; } = null!;
    public ICollection<ReservaEntity> reservas { get; set; } = new HashSet<ReservaEntity>();
}