using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class UsuarioEntity
{
    public int usu_id { get; set; }
    public Guid usu_guid { get; set; }
    public string usu_login { get; set; } = null!;
    public string usu_password_hash { get; set; } = null!;

    public DateTime usu_fecha_registro { get; set; }
    public string usu_usuario_registro { get; set; } = null!;
    public string usu_ip_registro { get; set; } = null!;

    public DateTime? usu_fecha_mod { get; set; }
    public string? usu_usuario_mod { get; set; }
    public string? usu_ip_mod { get; set; }

    public DateTime? usu_fecha_eliminacion { get; set; }
    public string? usu_usuario_eliminacion { get; set; }
    public string? usu_ip_eliminacion { get; set; }

    public string usu_estado { get; set; } = null!;

    public ICollection<UsuarioRolEntity> usuario_roles { get; set; } = new HashSet<UsuarioRolEntity>();
    public ICollection<ClienteEntity> clientes { get; set; } = new HashSet<ClienteEntity>();
}