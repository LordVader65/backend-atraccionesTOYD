using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class IdiomaEntity
{
    public int id_id { get; set; }
    public Guid id_guid { get; set; }
    public string id_codigo { get; set; } = null!;
    public string id_descripcion { get; set; } = null!;

    public DateTime id_fecha_ingreso { get; set; }
    public string id_usuario_ingreso { get; set; } = null!;
    public string id_ip_ingreso { get; set; } = null!;

    public string id_estado { get; set; } = null!;

    public ICollection<IdiomaAtraccionEntity> idioma_atracciones { get; set; } = new HashSet<IdiomaAtraccionEntity>();
}
