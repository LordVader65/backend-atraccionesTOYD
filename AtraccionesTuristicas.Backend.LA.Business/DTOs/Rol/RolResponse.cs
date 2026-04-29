namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Rol;

public sealed class RolResponse
{
    public int RolId { get; set; }
    public Guid RolGuid { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public string Estado { get; set; } = null!;
    public DateTime FechaIngreso { get; set; }
}
