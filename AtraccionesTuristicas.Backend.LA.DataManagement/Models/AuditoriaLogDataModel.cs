using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class AuditoriaLogDataModel
{
    public long LogId { get; set; }
    public Guid LogGuid { get; set; }
    public string Tabla { get; set; } = null!;
    public string Operacion { get; set; } = null!;
    public int? RegistroId { get; set; }
    public Guid? RegistroGuid { get; set; }
    public string? DatosAnteriores { get; set; }
    public string? DatosNuevos { get; set; }
    public DateTime FechaUtc { get; set; }
    public string Usuario { get; set; } = null!;
    public string Ip { get; set; } = null!;
    public string? OrigenCanal { get; set; }
}
