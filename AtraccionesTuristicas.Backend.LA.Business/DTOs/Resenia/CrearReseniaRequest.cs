using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Resenia;

public class CrearReseniaRequest
{
    public int AtraccionId { get; set; }
    public int ReservaId { get; set; }
    public string? Comentario { get; set; }
    public short Rating { get; set; }
    public string UsuarioCreacion { get; set; } = null!;
    public string IpCreacion { get; set; } = null!;
}
