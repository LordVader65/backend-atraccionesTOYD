using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class ImagenAtraccionEntity
{
    public int img_id { get; set; }
    public int at_id { get; set; }

    public bool ima_es_principal { get; set; }
    public int ima_orden { get; set; }
    public DateTime ima_fecha_ingreso { get; set; }
    public string ima_usuario_ingreso { get; set; } = null!;
    public string ima_estado { get; set; } = null!;

    public ImagenEntity imagen { get; set; } = null!;
    public AtraccionEntity atraccion { get; set; } = null!;
}