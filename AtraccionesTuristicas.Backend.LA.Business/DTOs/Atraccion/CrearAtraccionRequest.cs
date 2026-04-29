using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Atraccion;

public class CrearAtraccionRequest
{
    public int DestinoId { get; set; }
    public string? NumeroEstablecimiento { get; set; }
    public string Nombre { get; set; } = null!;
    public string? Descripcion { get; set; }
    public string? Direccion { get; set; }
    public int? DuracionMinutos { get; set; }
    public string? PuntoEncuentro { get; set; }
    public decimal? PrecioReferencia { get; set; }
    public bool IncluyeAcompaniante { get; set; }
    public bool IncluyeTransporte { get; set; }
    public bool Disponible { get; set; }

    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
}