using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Reserva;

public class ReservaResponse
{
    public int ReservaId { get; set; }
    public Guid ReservaGuid { get; set; }
    public string Codigo { get; set; } = null!;
    public int ClienteId { get; set; }
    public int HorarioId { get; set; }
    public DateTime FechaReservaUtc { get; set; }
    public decimal Subtotal { get; set; }
    public decimal ValorIva { get; set; }
    public decimal Total { get; set; }
    public string? OrigenCanal { get; set; }
    public DateTime? FechaCancelacion { get; set; }
    public string? MotivoCancelacion { get; set; }
    public string Estado { get; set; } = null!;
}