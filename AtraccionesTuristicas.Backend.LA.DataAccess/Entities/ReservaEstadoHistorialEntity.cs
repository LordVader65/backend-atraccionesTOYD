using System;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class ReservaEstadoHistorialEntity
{
    public int reh_id { get; set; }
    public Guid reh_guid { get; set; }
    public int rev_id { get; set; }
    public string? reh_estado_anterior { get; set; }
    public string reh_estado_nuevo { get; set; } = null!;
    public string? reh_motivo { get; set; }
    public DateTime reh_fecha_utc { get; set; }
    public string reh_usuario { get; set; } = null!;
    public string reh_ip { get; set; } = null!;

    public ReservaEntity reserva { get; set; } = null!;
}

