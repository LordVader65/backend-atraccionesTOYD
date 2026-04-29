namespace AtraccionesTuristicas.Backend.LA.DataManagement.Models;

public sealed class CrearReservaProcesoDataModel
{
    public Guid ClienteGuid { get; set; }
    public Guid HorarioGuid { get; set; }
    public string OrigenCanal { get; set; } = "web";
    public string? CodigoExterno { get; set; }
    public string? ProveedorExterno { get; set; }
    public string Usuario { get; set; } = "cliente";
    public string Ip { get; set; } = "0.0.0.0";
}

public sealed record CrearReservaProcesoResultDataModel(Guid ReservaGuid, string Codigo, string Estado, decimal Total, DateTime FechaExpiracionUtc);

public sealed class ConfirmarPagoProcesoDataModel
{
    public Guid ReservaGuid { get; set; }
    public string Metodo { get; set; } = null!;
    public decimal Monto { get; set; }
    public string? ReferenciaExterna { get; set; }
    public string? Autorizacion { get; set; }
    public string Usuario { get; set; } = "sistema";
    public string Ip { get; set; } = "0.0.0.0";
}

public sealed record ConfirmarPagoProcesoResultDataModel(Guid PagoGuid, string EstadoReserva);

public sealed class GenerarFacturaProcesoDataModel
{
    public Guid ReservaGuid { get; set; }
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

public sealed record GenerarFacturaProcesoResultDataModel(Guid FacturaGuid, string Numero, string Estado);

public sealed class CancelarReservaProcesoDataModel
{
    public Guid ReservaGuid { get; set; }
    public string Motivo { get; set; } = null!;
    public string CanceladaPor { get; set; } = "CLIENTE";
    public string Usuario { get; set; } = "cliente";
    public string Ip { get; set; } = "0.0.0.0";
}

public sealed record CancelarReservaProcesoResultDataModel(Guid ReservaGuid, string Estado, bool RequiereReembolso);

public sealed class CambiarEstadoAdminProcesoDataModel
{
    public Guid ReservaGuid { get; set; }
    public string EstadoNuevo { get; set; } = null!;
    public string Motivo { get; set; } = null!;
    public string Usuario { get; set; } = null!;
    public string Ip { get; set; } = null!;
}

public sealed record CambiarEstadoAdminProcesoResultDataModel(Guid ReservaGuid, string EstadoAnterior, string EstadoNuevo);

