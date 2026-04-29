using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class ClienteEntity
{
    public int cli_id { get; set; }
    public Guid cli_guid { get; set; }
    public int usu_id { get; set; }

    public string cli_tipo_identificacion { get; set; } = null!;
    public string cli_numero_identificacion { get; set; } = null!;
    public string? cli_nombres { get; set; }
    public string? cli_apellidos { get; set; }
    public string? cli_razon_social { get; set; }
    public string cli_correo { get; set; } = null!;
    public string? cli_telefono { get; set; }
    public string? cli_direccion { get; set; }

    public DateTime cli_fecha_ingreso { get; set; }
    public string cli_usuario_ingreso { get; set; } = null!;
    public string cli_ip_ingreso { get; set; } = null!;

    public DateTime? cli_fecha_eliminacion { get; set; }
    public string? cli_usuario_eliminacion { get; set; }
    public string? cli_ip_eliminacion { get; set; }

    public string cli_estado { get; set; } = null!;
    public long cli_row_version { get; set; }

    public UsuarioEntity usuario { get; set; } = null!;
    public ICollection<ReservaEntity> reservas { get; set; } = new HashSet<ReservaEntity>();
}
