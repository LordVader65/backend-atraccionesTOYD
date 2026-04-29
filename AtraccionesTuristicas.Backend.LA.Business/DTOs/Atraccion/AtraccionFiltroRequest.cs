using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Atraccion;

public class AtraccionFiltroRequest
{
    public string? Texto { get; set; }
    public int? DestinoId { get; set; }
    public bool? Disponible { get; set; }
    public string? Estado { get; set; }

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
