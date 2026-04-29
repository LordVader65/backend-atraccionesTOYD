using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Horario;

public class HorarioResponse
{
    public int HorarioId { get; set; }
    public Guid HorarioGuid { get; set; }
    public int AtraccionId { get; set; }
    public DateOnly Fecha { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly? HoraFin { get; set; }
    public int CapacidadMaxima { get; set; }
    public int CuposDisponibles { get; set; }
    public int CuposBloqueados { get; set; }
    public DateTime FechaIngreso { get; set; }
    public string Estado { get; set; } = null!;
    public string? AtraccionNombre { get; set; }
}
