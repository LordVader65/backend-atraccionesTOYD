using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class CategoriaAtraccionEntity
{
    public int cat_id { get; set; }
    public int at_id { get; set; }

    public DateTime ca_fecha_ingreso { get; set; }
    public string ca_usuario_ingreso { get; set; } = null!;
    public string ca_estado { get; set; } = null!;

    public CategoriaEntity categoria { get; set; } = null!;
    public AtraccionEntity atraccion { get; set; } = null!;
}
