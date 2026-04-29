using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class IncluyeDataModel
{
    public int IncluyeId { get; set; }
    public Guid IncluyeGuid { get; set; }
    public string Descripcion { get; set; } = null!;
    public string Tipo { get; set; } = "INCLUYE";
    public string Estado { get; set; } = null!;
}
