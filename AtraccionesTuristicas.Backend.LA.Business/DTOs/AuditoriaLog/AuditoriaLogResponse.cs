namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.AuditoriaLog;

public sealed class AuditoriaLogResponse
{
    public long LogId { get; set; }
    public Guid LogGuid { get; set; }
    public string Tabla { get; set; } = null!;
    public string Operacion { get; set; } = null!;
    public int? RegistroId { get; set; }
    public Guid? RegistroGuid { get; set; }
    public DateTime FechaUtc { get; set; }
    public string Usuario { get; set; } = null!;
    public string Ip { get; set; } = null!;
    public string? OrigenCanal { get; set; }
}
