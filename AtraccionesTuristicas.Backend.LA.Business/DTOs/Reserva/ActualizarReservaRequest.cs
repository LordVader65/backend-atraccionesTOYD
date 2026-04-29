using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Reserva;

public class ActualizarReservaRequest
{
    public int ReservaId { get; set; }
    public int ClienteId { get; set; }
    public int HorarioId { get; set; }
    public string Codigo { get; set; } = null!;
    public decimal Subtotal { get; set; }
    public decimal ValorIva { get; set; }
    public decimal Total { get; set; }
    public string? OrigenCanal { get; set; }
    public string Estado { get; set; } = null!;
    public string? UsuarioModificacion { get; set; }
    public string? IpModificacion { get; set; }
}