using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class IdiomaDataModel
{
    public int IdiomaId { get; set; }
    public Guid IdiomaGuid { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public DateTime FechaIngreso { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
    public string Estado { get; set; } = null!;
}
