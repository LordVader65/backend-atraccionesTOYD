using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Cliente;

public class ClienteResponse
{
    public int ClienteId { get; set; }
    public Guid ClienteGuid { get; set; }
    public int UsuarioId { get; set; }

    public string TipoIdentificacion { get; set; } = null!;
    public string NumeroIdentificacion { get; set; } = null!;
    public string? Nombres { get; set; }
    public string? Apellidos { get; set; }
    public string? RazonSocial { get; set; }
    public string Correo { get; set; } = null!;
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }

    public DateTime FechaIngreso { get; set; }
    public string Estado { get; set; } = null!;
}