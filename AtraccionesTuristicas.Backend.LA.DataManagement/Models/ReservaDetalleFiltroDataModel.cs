using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class ReservaDetalleFiltroDataModel
{
    public int? ReservaId { get; set; }
    public int? TicketId { get; set; }
    public string? Estado { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}