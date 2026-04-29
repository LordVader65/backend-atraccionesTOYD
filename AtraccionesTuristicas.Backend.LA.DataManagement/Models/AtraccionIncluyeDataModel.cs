using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class AtraccionIncluyeDataModel
{
    public int IncluyeId { get; set; }
    public int AtraccionId { get; set; }
    public DateTime FechaIngreso { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public IncluyeDataModel? Incluye { get; set; }
}
