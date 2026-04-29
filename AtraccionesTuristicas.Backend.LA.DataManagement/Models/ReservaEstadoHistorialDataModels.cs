namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public sealed class ReservaEstadoHistorialDataModel
{
    public int HistorialId { get; set; }
    public Guid HistorialGuid { get; set; }
    public int ReservaId { get; set; }
    public string? EstadoAnterior { get; set; }
    public string EstadoNuevo { get; set; } = null!;
    public string? Motivo { get; set; }
    public DateTime FechaUtc { get; set; }
    public string Usuario { get; set; } = null!;
    public string Ip { get; set; } = null!;
}

