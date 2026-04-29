using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class UsuarioRolEntity
{
    public int usu_rol_id { get; set; }
    public int usu_id { get; set; }
    public int rol_id { get; set; }
    public string usu_rol_estado { get; set; } = null!;
    public string usu_rol_usuario_ing { get; set; } = null!;

    public UsuarioEntity usuario { get; set; } = null!;
    public RolEntity rol { get; set; } = null!;
}