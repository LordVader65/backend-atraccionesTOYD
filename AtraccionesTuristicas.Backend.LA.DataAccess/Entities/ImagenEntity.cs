using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class ImagenEntity
{
    public int img_id { get; set; }
    public Guid img_guid { get; set; }
    public string img_url { get; set; } = null!;
    public string? img_descripcion { get; set; }

    public DateTime img_fecha_ingreso { get; set; }
    public string img_usuario_ingreso { get; set; } = null!;
    public string img_ip_ingreso { get; set; } = null!;

    public DateTime? img_fecha_eliminacion { get; set; }
    public string? img_usuario_eliminacion { get; set; }
    public string? img_ip_eliminacion { get; set; }

    public string img_estado { get; set; } = null!;

    public ICollection<ImagenAtraccionEntity> imagen_atracciones { get; set; } = new HashSet<ImagenAtraccionEntity>();
}