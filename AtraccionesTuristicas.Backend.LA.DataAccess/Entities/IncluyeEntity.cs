using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class IncluyeEntity
{
    public int inc_id { get; set; }
    public Guid inc_guid { get; set; }
    public string inc_descripcion { get; set; } = null!;
    public string inc_tipo { get; set; } = "INCLUYE";
    public string inc_estado { get; set; } = null!;

    public ICollection<AtraccionIncluyeEntity> atraccion_incluyes { get; set; } = new HashSet<AtraccionIncluyeEntity>();
}