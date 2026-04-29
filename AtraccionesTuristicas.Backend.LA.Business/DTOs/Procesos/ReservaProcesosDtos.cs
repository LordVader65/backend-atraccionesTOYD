namespace AtraccionesTuristicas.Backend.LA.Business.DTOs.Procesos;

public sealed class ReservaLineaRequest
{
    public Guid TicketGuid { get; set; }
    public int Cantidad { get; set; }
}

public sealed class CrearReservaProcesoRequest
{
    public Guid ClienteGuid { get; set; }
    public Guid HorarioGuid { get; set; }
    public IReadOnlyCollection<ReservaLineaRequest> Lineas { get; set; } = Array.Empty<ReservaLineaRequest>();
    public string OrigenCanal { get; set; } = "web";
    public string? CodigoExterno { get; set; }
    public string? ProveedorExterno { get; set; }
    public string Usuario { get; set; } = "cliente";
    public string Ip { get; set; } = "0.0.0.0";
}

public sealed record CrearReservaProcesoResponse(Guid ReservaGuid, string Codigo, string Estado, decimal Total, DateTime FechaExpiracionUtc);

public sealed class ConfirmarPagoProcesoRequest
{
    public string Metodo { get; set; } = null!;
    public decimal Monto { get; set; }
    public string? ReferenciaExterna { get; set; }
    public string? Autorizacion { get; set; }
    public string Usuario { get; set; } = "sistema";
    public string Ip { get; set; } = "0.0.0.0";
}

public sealed record ConfirmarPagoProcesoResponse(Guid PagoGuid, string EstadoReserva);

public sealed class GenerarFacturaProcesoRequest
{
    public string TipoIdentificacion { get; set; } = null!;
    public string NumeroIdentificacion { get; set; } = null!;
    public string RazonSocial { get; set; } = null!;
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string Correo { get; set; } = null!;
    public string? Telefono { get; set; }
    public string Direccion { get; set; } = null!;
    public string Usuario { get; set; } = "sistema";
    public string Ip { get; set; } = "0.0.0.0";
}

public sealed record GenerarFacturaProcesoResponse(Guid FacturaGuid, string Numero, string Estado);

public sealed class CancelarReservaProcesoRequest
{
    public string Motivo { get; set; } = null!;
    public string CanceladaPor { get; set; } = "CLIENTE";
    public string Usuario { get; set; } = "cliente";
    public string Ip { get; set; } = "0.0.0.0";
}

public sealed record CancelarReservaProcesoResponse(Guid ReservaGuid, string Estado, bool RequiereReembolso);

public sealed class CambiarEstadoAdminProcesoRequest
{
    public string EstadoNuevo { get; set; } = null!;
    public string Motivo { get; set; } = null!;
    public string Usuario { get; set; } = null!;
    public string Ip { get; set; } = null!;
}

public sealed record CambiarEstadoAdminProcesoResponse(Guid ReservaGuid, string EstadoAnterior, string EstadoNuevo);

public sealed class RegistrarReseniaProcesoRequest
{
    public Guid ReservaGuid { get; set; }
    public short Rating { get; set; }
    public string? Comentario { get; set; }
    public string Usuario { get; set; } = "cliente";
    public string Ip { get; set; } = "0.0.0.0";
}

