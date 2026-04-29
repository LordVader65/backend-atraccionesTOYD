using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class ReservaFiltroDataModel
{
    public string? Codigo { get; set; }
    public int? ClienteId { get; set; }
    public int? HorarioId { get; set; }
    public string? Estado { get; set; }
    public DateTime? FechaDesdeUtc { get; set; }
    public DateTime? FechaHastaUtc { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
