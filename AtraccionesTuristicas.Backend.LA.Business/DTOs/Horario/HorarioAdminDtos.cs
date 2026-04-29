namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Horario;

public sealed class CrearHorarioAdminRequest
{
    public int AtraccionId { get; set; }
    public DateOnly Fecha { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly? HoraFin { get; set; }
    public int CapacidadMaxima { get; set; }
    public int CuposDisponibles { get; set; }
    public int CuposBloqueados { get; set; }
    public string Estado { get; set; } = "A";
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
}

public sealed class ActualizarHorarioAdminRequest
{
    public int HorarioId { get; set; }
    public int AtraccionId { get; set; }
    public DateOnly Fecha { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly? HoraFin { get; set; }
    public int CapacidadMaxima { get; set; }
    public int CuposDisponibles { get; set; }
    public int CuposBloqueados { get; set; }
    public string Estado { get; set; } = "A";
    public string UsuarioModificacion { get; set; } = null!;
    public string IpModificacion { get; set; } = null!;
}

public sealed class HorarioAdminResponse : HorarioResponse
{
}

