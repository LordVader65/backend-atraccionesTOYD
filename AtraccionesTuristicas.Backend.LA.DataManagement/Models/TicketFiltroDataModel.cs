using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class TicketFiltroDataModel
{
    public int? AtraccionId { get; set; }
    public string? TipoParticipante { get; set; }
    public string? Estado { get; set; }
    public decimal? PrecioMin { get; set; }
    public decimal? PrecioMax { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
