using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class CategoriaEntity
{
    public int cat_id { get; set; }
    public Guid cat_guid { get; set; }
    public int? cat_parent_id { get; set; }
    public string cat_codigo { get; set; } = null!;
    public string cat_nombre { get; set; } = null!;
    public string cat_tipo { get; set; } = "TIPO";

    public DateTime cat_fecha_ingreso { get; set; }
    public string cat_usuario_ingreso { get; set; } = null!;
    public string cat_ip_ingreso { get; set; } = null!;

    public DateTime? cat_fecha_mod { get; set; }
    public string? cat_usuario_mod { get; set; }
    public string? cat_ip_mod { get; set; }

    public DateTime? cat_fecha_eliminacion { get; set; }
    public string? cat_usuario_eliminacion { get; set; }
    public string? cat_ip_eliminacion { get; set; }

    public string cat_estado { get; set; } = null!;

    public CategoriaEntity? categoria_padre { get; set; }
    public ICollection<CategoriaEntity> categorias_hijas { get; set; } = new HashSet<CategoriaEntity>();
    public ICollection<CategoriaAtraccionEntity> categoria_atracciones { get; set; } = new HashSet<CategoriaAtraccionEntity>();
}