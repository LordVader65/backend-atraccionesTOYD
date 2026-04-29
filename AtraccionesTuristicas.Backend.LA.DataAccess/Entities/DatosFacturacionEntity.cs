using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

public class DatosFacturacionEntity
{
    public int dfac_id { get; set; }
    public Guid dfac_guid { get; set; }
    public int fac_id { get; set; }

    public string dfac_tipo_identificacion { get; set; } = null!;
    public string dfac_numero_identificacion { get; set; } = null!;
    public string dfac_razon_social { get; set; } = null!;
    public string? dfac_nombre { get; set; }
    public string? dfac_apellido { get; set; }
    public string dfac_correo { get; set; } = null!;
    public string? dfac_telefono { get; set; }
    public string dfac_direccion { get; set; } = null!;

    public FacturaEntity factura { get; set; } = null!;
}