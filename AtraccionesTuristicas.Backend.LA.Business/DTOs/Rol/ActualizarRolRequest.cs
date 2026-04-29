namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Rol;

public sealed class ActualizarRolRequest
{
    public int RolId { get; set; }
    public string Codigo { get; set; } = null!;
    public string Descripcion { get; set; } = null!;
    public string Estado { get; set; } = null!;
}
