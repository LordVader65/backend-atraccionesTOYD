using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Factura;

public sealed class AnularFacturaRequest
{
    public string Motivo { get; set; } = null!;
}

