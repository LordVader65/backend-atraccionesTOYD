using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Resenia;

public class ReseniaFiltroRequest
{
    public int? AtraccionId { get; set; }
    public int? ReservaId { get; set; }
    public short? Rating { get; set; }
    public string? Estado { get; set; }
    public string? Texto { get; set; }

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
