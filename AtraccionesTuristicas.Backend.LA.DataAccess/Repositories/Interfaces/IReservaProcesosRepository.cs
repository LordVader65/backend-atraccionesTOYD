using System.Text.Json;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IReservaProcesosRepository
{
    Task<CrearReservaResult> CrearReservaAsync(
        Guid cliGuid,
        Guid horGuid,
        JsonDocument lineas,
        string origenCanal,
        string? codigoExterno,
        string? proveedorExterno,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default);

    Task<ConfirmarPagoResult> ConfirmarPagoAsync(
        Guid revGuid,
        string metodo,
        decimal monto,
        string? referenciaExterna,
        string? autorizacion,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default);

    Task<GenerarFacturaResult> GenerarFacturaAsync(
        Guid revGuid,
        string tipoIdentificacion,
        string numeroIdentificacion,
        string razonSocial,
        string? nombre,
        string? apellido,
        string correo,
        string? telefono,
        string direccion,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default);

    Task<CancelarReservaResult> CancelarReservaAsync(
        Guid revGuid,
        string motivo,
        string canceladaPor,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default);

    Task<CambiarEstadoAdminResult> CambiarEstadoReservaAdminAsync(
        Guid revGuid,
        string estadoNuevo,
        string motivo,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default);

    Task<int> VencerReservasPendientesAsync(string usuario, string ip, CancellationToken cancellationToken = default);

    Task<Guid> RegistrarReseniaAsync(Guid revGuid, short rating, string? comentario, string usuario, string ip, CancellationToken cancellationToken = default);
}

public sealed record CrearReservaResult(Guid rev_guid, string rev_codigo, string rev_estado, decimal rev_total, DateTime rev_fecha_expiracion_utc);
public sealed record ConfirmarPagoResult(Guid pag_guid, string rev_estado);
public sealed record GenerarFacturaResult(Guid fac_guid, string fac_numero, string fac_estado);
public sealed record CancelarReservaResult(Guid rev_guid, string rev_estado, bool requiere_reembolso);
public sealed record CambiarEstadoAdminResult(Guid rev_guid, string estado_anterior, string estado_nuevo);

