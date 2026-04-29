using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class IdiomaAtraccionEntity
{
    public int id_id { get; set; }
    public int at_id { get; set; }

    public DateTime ia_fecha_ingreso { get; set; }
    public string ia_usuario_ingreso { get; set; } = null!;
    public string ia_estado { get; set; } = null!;

    public IdiomaEntity idioma { get; set; } = null!;
    public AtraccionEntity atraccion { get; set; } = null!;
}