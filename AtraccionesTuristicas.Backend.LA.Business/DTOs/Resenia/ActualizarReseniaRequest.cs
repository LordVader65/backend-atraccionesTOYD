using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Resenia;

public class ActualizarReseniaRequest
{
    public int ReseniaId { get; set; }
    public int AtraccionId { get; set; }
    public int ReservaId { get; set; }
    public string? Comentario { get; set; }
    public short Rating { get; set; }
    public string Estado { get; set; } = null!;
    public string? UsuarioModificacion { get; set; }
    public string? IpModificacion { get; set; }
}