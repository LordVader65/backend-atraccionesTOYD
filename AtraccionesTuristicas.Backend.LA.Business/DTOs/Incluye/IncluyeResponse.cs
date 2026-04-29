using System;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Incluye;

public sealed class IncluyeResponse
{
    public int IncluyeId { get; set; }
    public Guid IncluyeGuid { get; set; }
    public string Descripcion { get; set; } = null!;
    public string Tipo { get; set; } = null!;
    public string Estado { get; set; } = null!;
}
