using System.Text.Json;
using AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Services;

public class ReservaProcesosDataService : IReservaProcesosDataService
{
    private readonly IReservaProcesosRepository _repo;
    private readonly IUnitOfWork _uow;

    public ReservaProcesosDataService(IReservaProcesosRepository repo, IUnitOfWork uow)
    {
        _repo = repo;
        _uow = uow;
    }

    public async Task<CrearReservaProcesoResultDataModel> CrearReservaAsync(CrearReservaProcesoDataModel model, JsonDocument lineas, CancellationToken cancellationToken = default)
    {
        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await _repo.CrearReservaAsync(
                model.ClienteGuid,
                model.HorarioGuid,
                lineas,
                model.OrigenCanal,
                model.CodigoExterno,
                model.ProveedorExterno,
                model.Usuario,
                model.Ip,
                cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
            return new CrearReservaProcesoResultDataModel(
                result.rev_guid,
                result.rev_codigo,
                result.rev_estado,
                result.rev_total,
                result.rev_fecha_expiracion_utc);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<ConfirmarPagoProcesoResultDataModel> ConfirmarPagoAsync(ConfirmarPagoProcesoDataModel model, CancellationToken cancellationToken = default)
    {
        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await _repo.ConfirmarPagoAsync(
                model.ReservaGuid,
                model.Metodo,
                model.Monto,
                model.ReferenciaExterna,
                model.Autorizacion,
                model.Usuario,
                model.Ip,
                cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
            return new ConfirmarPagoProcesoResultDataModel(result.pag_guid, result.rev_estado);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<GenerarFacturaProcesoResultDataModel> GenerarFacturaAsync(GenerarFacturaProcesoDataModel model, CancellationToken cancellationToken = default)
    {
        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await _repo.GenerarFacturaAsync(
                model.ReservaGuid,
                model.TipoIdentificacion,
                model.NumeroIdentificacion,
                model.RazonSocial,
                model.Nombre,
                model.Apellido,
                model.Correo,
                model.Telefono,
                model.Direccion,
                model.Usuario,
                model.Ip,
                cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
            return new GenerarFacturaProcesoResultDataModel(result.fac_guid, result.fac_numero, result.fac_estado);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<CancelarReservaProcesoResultDataModel> CancelarReservaAsync(CancelarReservaProcesoDataModel model, CancellationToken cancellationToken = default)
    {
        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await _repo.CancelarReservaAsync(
                model.ReservaGuid,
                model.Motivo,
                model.CanceladaPor,
                model.Usuario,
                model.Ip,
                cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
            return new CancelarReservaProcesoResultDataModel(result.rev_guid, result.rev_estado, result.requiere_reembolso);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<CambiarEstadoAdminProcesoResultDataModel> CambiarEstadoAdminAsync(CambiarEstadoAdminProcesoDataModel model, CancellationToken cancellationToken = default)
    {
        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            var result = await _repo.CambiarEstadoReservaAdminAsync(
                model.ReservaGuid,
                model.EstadoNuevo,
                model.Motivo,
                model.Usuario,
                model.Ip,
                cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
            return new CambiarEstadoAdminProcesoResultDataModel(result.rev_guid, result.estado_anterior, result.estado_nuevo);
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<int> VencerPendientesAsync(string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            var count = await _repo.VencerReservasPendientesAsync(usuario, ip, cancellationToken);
            await _uow.CommitTransactionAsync(cancellationToken);
            return count;
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Guid> RegistrarReseniaAsync(Guid reservaGuid, short rating, string? comentario, string usuario, string ip, CancellationToken cancellationToken = default)
    {
        await _uow.BeginTransactionAsync(cancellationToken);
        try
        {
            var guid = await _repo.RegistrarReseniaAsync(reservaGuid, rating, comentario, usuario, ip, cancellationToken);
            await _uow.CommitTransactionAsync(cancellationToken);
            return guid;
        }
        catch
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }
}

