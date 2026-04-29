using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class AuditoriaLogEntity
{
    public long log_id { get; set; }
    public Guid log_guid { get; set; }

    public string log_tabla { get; set; } = null!;
    public string log_operacion { get; set; } = null!;
    public int? log_registro_id { get; set; }
    public Guid? log_registro_guid { get; set; }

    public string? log_datos_anteriores { get; set; }
    public string? log_datos_nuevos { get; set; }

    public DateTime log_fecha_utc { get; set; }
    public string log_usuario { get; set; } = null!;
    public string log_ip { get; set; } = null!;
    public string? log_origen_canal { get; set; }
}