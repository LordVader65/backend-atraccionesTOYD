namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.AuditoriaLog;

public sealed class AuditoriaLogFiltroRequest
{
    public string? Tabla { get; set; }
    public string? Operacion { get; set; }
    public string? Usuario { get; set; }
    public DateTime? FechaDesdeUtc { get; set; }
    public DateTime? FechaHastaUtc { get; set; }
    public Guid? RegistroGuid { get; set; }
    public int? RegistroId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
