using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class RolEntity
{
    public int rol_id { get; set; }
    public Guid rol_guid { get; set; }
    public string rol_codigo { get; set; } = null!;
    public string rol_descripcion { get; set; } = null!;

    public DateTime rol_fecha_ingreso { get; set; }
    public string rol_usuario_ingreso { get; set; } = null!;
    public string rol_ip_ingreso { get; set; } = null!;

    public DateTime? rol_fecha_eliminacion { get; set; }
    public string? rol_usuario_eliminacion { get; set; }
    public string? rol_ip_eliminacion { get; set; }

    public string rol_estado { get; set; } = null!;

    public ICollection<UsuarioRolEntity> usuario_roles { get; set; } = new HashSet<UsuarioRolEntity>();
}