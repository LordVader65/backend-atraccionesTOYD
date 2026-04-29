using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Cliente;

public class ClienteFiltroRequest
{
    public string? Texto { get; set; }
    public string? TipoIdentificacion { get; set; }
    public string? Estado { get; set; }

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
