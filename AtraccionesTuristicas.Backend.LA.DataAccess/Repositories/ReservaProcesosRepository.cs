using System.Text.Json;
using AtraccionesTuristicas.Backend.LA.DataAccess.Context;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories;

public class ReservaProcesosRepository : IReservaProcesosRepository
{
    private readonly AtraccionesDbContext _context;

    public ReservaProcesosRepository(AtraccionesDbContext context)
    {
        _context = context;
    }

    public async Task<CrearReservaResult> CrearReservaAsync(
        Guid cliGuid,
        Guid horGuid,
        JsonDocument lineas,
        string origenCanal,
        string? codigoExterno,
        string? proveedorExterno,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default)
    {
        await SetAppContextAsync(usuario, ip, origenCanal, cancellationToken);

        var json = lineas.RootElement.GetRawText();

        var query = _context.Database.SqlQuery<CrearReservaResult>($"""
            SELECT * FROM dbo.fn_crear_reserva(
                {cliGuid},
                {horGuid},
                {json}::jsonb,
                {origenCanal},
                {codigoExterno},
                {proveedorExterno},
                {usuario},
                {ip}
            )
            """);

        return await query.SingleAsync(cancellationToken);
    }

    public async Task<ConfirmarPagoResult> ConfirmarPagoAsync(
        Guid revGuid,
        string metodo,
        decimal monto,
        string? referenciaExterna,
        string? autorizacion,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default)
    {
        await SetAppContextAsync(usuario, ip, "api", cancellationToken);

        var query = _context.Database.SqlQuery<ConfirmarPagoResult>($"""
            SELECT * FROM dbo.fn_confirmar_pago(
                {revGuid},
                {metodo},
                {monto},
                {referenciaExterna},
                {autorizacion},
                {usuario},
                {ip}
            )
            """);

        return await query.SingleAsync(cancellationToken);
    }

    public async Task<GenerarFacturaResult> GenerarFacturaAsync(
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
        CancellationToken cancellationToken = default)
    {
        await SetAppContextAsync(usuario, ip, "api", cancellationToken);

        var query = _context.Database.SqlQuery<GenerarFacturaResult>($"""
            SELECT * FROM dbo.fn_generar_factura(
                {revGuid},
                {tipoIdentificacion},
                {numeroIdentificacion},
                {razonSocial},
                {nombre},
                {apellido},
                {correo},
                {telefono},
                {direccion},
                {usuario},
                {ip}
            )
            """);

        return await query.SingleAsync(cancellationToken);
    }

    public async Task<CancelarReservaResult> CancelarReservaAsync(
        Guid revGuid,
        string motivo,
        string canceladaPor,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default)
    {
        await SetAppContextAsync(usuario, ip, "api", cancellationToken);

        var query = _context.Database.SqlQuery<CancelarReservaResult>($"""
            SELECT * FROM dbo.fn_cancelar_reserva(
                {revGuid},
                {motivo},
                {canceladaPor},
                {usuario},
                {ip}
            )
            """);

        return await query.SingleAsync(cancellationToken);
    }

    public async Task<CambiarEstadoAdminResult> CambiarEstadoReservaAdminAsync(
        Guid revGuid,
        string estadoNuevo,
        string motivo,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default)
    {
        await SetAppContextAsync(usuario, ip, "api", cancellationToken);

        var query = _context.Database.SqlQuery<CambiarEstadoAdminResult>($"""
            SELECT * FROM dbo.fn_cambiar_estado_reserva_admin(
                {revGuid},
                {estadoNuevo},
                {motivo},
                {usuario},
                {ip}
            )
            """);

        return await query.SingleAsync(cancellationToken);
    }

    public async Task<int> VencerReservasPendientesAsync(string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await SetAppContextAsync(usuario, ip, "job", cancellationToken);

        var query = _context.Database.SqlQuery<int>($"""
            SELECT dbo.fn_vencer_reservas_pendientes({usuario}, {ip})
            """);

        return await query.SingleAsync(cancellationToken);
    }

    public async Task<Guid> RegistrarReseniaAsync(Guid revGuid, short rating, string? comentario, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await SetAppContextAsync(usuario, ip, "api", cancellationToken);

        var query = _context.Database.SqlQuery<Guid>($"""
            SELECT dbo.fn_registrar_resenia(
                {revGuid},
                {rating},
                {comentario},
                {usuario},
                {ip}
            ) AS "Value"
            """);

        return await query.SingleAsync(cancellationToken);
    }

    private async Task SetAppContextAsync(string usuario, string ip, string canal, CancellationToken cancellationToken)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.user', {usuario}, true);", cancellationToken);
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.ip', {ip}, true);", cancellationToken);
        await _context.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.canal', {canal}, true);", cancellationToken);
    }
}

