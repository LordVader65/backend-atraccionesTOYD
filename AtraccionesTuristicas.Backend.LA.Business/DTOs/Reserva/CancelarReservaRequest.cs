using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Reserva;

public class CancelarReservaRequest
{
    public int ReservaId { get; set; }
    public string Usuario { get; set; } = null!;
    public string Ip { get; set; } = null!;
    public string Motivo { get; set; } = null!;
}