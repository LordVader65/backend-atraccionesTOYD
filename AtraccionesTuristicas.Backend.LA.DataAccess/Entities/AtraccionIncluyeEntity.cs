using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class AtraccionIncluyeEntity
{
    public int inc_id { get; set; }
    public int at_id { get; set; }

    public DateTime ai_fecha_ingreso { get; set; }
    public string ai_usuario_ingreso { get; set; } = null!;
    public string ai_estado { get; set; } = null!;

    public IncluyeEntity incluye { get; set; } = null!;
    public AtraccionEntity atraccion { get; set; } = null!;
}
