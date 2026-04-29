using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public class ClienteDataModel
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
    public string UsuarioIngreso { get; set; } = null!;
    public string IpIngreso { get; set; } = null!;
    public DateTime? FechaEliminacion { get; set; }
    public string? UsuarioEliminacion { get; set; }
    public string? IpEliminacion { get; set; }
    public string Estado { get; set; } = null!;
    public long RowVersion { get; set; }
    public UsuarioDataModel? Usuario { get; set; }
}
