using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Reserva;

public class CrearReservaRequest
{
    public int ClienteId { get; set; }
    public int HorarioId { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ValorIva { get; set; }
    public decimal Total { get; set; }
    public string? OrigenCanal { get; set; }
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
}