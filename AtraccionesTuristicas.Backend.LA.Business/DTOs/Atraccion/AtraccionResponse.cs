using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Atraccion;

public class AtraccionResponse
{
    public int AtraccionId { get; set; }
    public Guid AtraccionGuid { get; set; }
    public int DestinoId { get; set; }
    public string? NumeroEstablecimiento { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public int TotalResenias { get; set; }
    public string? Direccion { get; set; }
    public int? DuracionMinutos { get; set; }
    public string? PuntoEncuentro { get; set; }
    public decimal? PrecioReferencia { get; set; }
    public bool IncluyeAcompaniante { get; set; }
    public bool IncluyeTransporte { get; set; }
    public bool Disponible { get; set; }
    public DateTime FechaIngreso { get; set; }
    public string Estado { get; set; } = null!;
    public string? DestinoNombre { get; set; }
}