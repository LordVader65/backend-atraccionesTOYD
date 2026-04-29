using System;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Destino;

public sealed class DestinoResponse
{
    public int DestinoId { get; set; }
    public Guid DestinoGuid { get; set; }
    public string Nombre { get; set; } = null!;
    public string Pais { get; set; } = null!;
    public string? ImagenUrl { get; set; }
    public string Estado { get; set; } = null!;
}
