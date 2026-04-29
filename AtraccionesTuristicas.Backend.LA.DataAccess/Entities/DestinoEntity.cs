using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class DestinoEntity
{
    public int des_id { get; set; }
    public Guid des_guid { get; set; }
    public string des_nombre { get; set; } = null!;
    public string des_pais { get; set; } = null!;
    public string? des_imagen_url { get; set; }

    public DateTime des_fecha_ingreso { get; set; }
    public string des_usuario_ingreso { get; set; } = null!;
    public string des_ip_ingreso { get; set; } = null!;

    public DateTime? des_fecha_mod { get; set; }
    public string? des_usuario_mod { get; set; }
    public string? des_ip_mod { get; set; }

    public DateTime? des_fecha_eliminacion { get; set; }
    public string? des_usuario_eliminacion { get; set; }
    public string? des_ip_eliminacion { get; set; }

    public string des_estado { get; set; } = null!;

    public ICollection<AtraccionEntity> atracciones { get; set; } = new HashSet<AtraccionEntity>();
}
