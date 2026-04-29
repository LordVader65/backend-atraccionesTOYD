using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class DatosFacturacionDataModel
{
    public int DatosFacturacionId { get; set; }
    public Guid DatosFacturacionGuid { get; set; }
    public int FacturaId { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Apellido { get; set; }
    public string Correo { get; set; } = null!;
    public string? Telefono { get; set; }
}
