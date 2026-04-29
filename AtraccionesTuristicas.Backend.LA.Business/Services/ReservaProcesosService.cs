using System.Text.Json;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Procesos;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class ReservaProcesosService : IReservaProcesosService
{
    private readonly IReservaProcesosDataService _data;

    public ReservaProcesosService(IReservaProcesosDataService data)
    {
        _data = data;
    }

    public async Task<CrearReservaProcesoResponse> CrearReservaAsync(CrearReservaProcesoRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Lineas.Count == 0) throw new ValidationException(new[] { "Debe enviar al menos una línea de ticket." });

        var payload = request.Lineas.Select(x => new { tck_guid = x.TicketGuid, cantidad = x.Cantidad }).ToList();
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(payload));

        var model = new CrearReservaProcesoDataModel
        {
            ClienteGuid = request.ClienteGuid,
            HorarioGuid = request.HorarioGuid,
            OrigenCanal = request.OrigenCanal,
            CodigoExterno = request.CodigoExterno,
            ProveedorExterno = request.ProveedorExterno,
            Usuario = request.Usuario,
            Ip = request.Ip
        };

        var result = await _data.CrearReservaAsync(model, json, cancellationToken);

        return new CrearReservaProcesoResponse(result.ReservaGuid, result.Codigo, result.Estado, result.Total, result.FechaExpiracionUtc);
    }

    public async Task<ConfirmarPagoProcesoResponse> ConfirmarPagoAsync(Guid reservaGuid, ConfirmarPagoProcesoRequest request, CancellationToken cancellationToken = default)
    {
        var model = new ConfirmarPagoProcesoDataModel
        {
            ReservaGuid = reservaGuid,
            Metodo = request.Metodo,
            Monto = request.Monto,
            ReferenciaExterna = request.ReferenciaExterna,
            Autorizacion = request.Autorizacion,
            Usuario = request.Usuario,
            Ip = request.Ip
        };

        var result = await _data.ConfirmarPagoAsync(model, cancellationToken);
        return new ConfirmarPagoProcesoResponse(result.PagoGuid, result.EstadoReserva);
    }

    public async Task<GenerarFacturaProcesoResponse> GenerarFacturaAsync(Guid reservaGuid, GenerarFacturaProcesoRequest request, CancellationToken cancellationToken = default)
    {
        var model = new GenerarFacturaProcesoDataModel
        {
            ReservaGuid = reservaGuid,
            TipoIdentificacion = request.TipoIdentificacion,
            NumeroIdentificacion = request.NumeroIdentificacion,
            RazonSocial = request.RazonSocial,
            Nombre = request.Nombre,
            Apellido = request.Apellido,
            Correo = request.Correo,
            Telefono = request.Telefono,
            Direccion = request.Direccion,
            Usuario = request.Usuario,
            Ip = request.Ip
        };

        var result = await _data.GenerarFacturaAsync(model, cancellationToken);
        return new GenerarFacturaProcesoResponse(result.FacturaGuid, result.Numero, result.Estado);
    }

    public async Task<CancelarReservaProcesoResponse> CancelarReservaAsync(Guid reservaGuid, CancelarReservaProcesoRequest request, CancellationToken cancellationToken = default)
    {
        var model = new CancelarReservaProcesoDataModel
        {
            ReservaGuid = reservaGuid,
            Motivo = request.Motivo,
            CanceladaPor = request.CanceladaPor,
            Usuario = request.Usuario,
            Ip = request.Ip
        };

        var result = await _data.CancelarReservaAsync(model, cancellationToken);
        return new CancelarReservaProcesoResponse(result.ReservaGuid, result.Estado, result.RequiereReembolso);
    }

    public async Task<CambiarEstadoAdminProcesoResponse> CambiarEstadoAdminAsync(Guid reservaGuid, CambiarEstadoAdminProcesoRequest request, CancellationToken cancellationToken = default)
    {
        var model = new CambiarEstadoAdminProcesoDataModel
        {
            ReservaGuid = reservaGuid,
            EstadoNuevo = request.EstadoNuevo,
            Motivo = request.Motivo,
            Usuario = request.Usuario,
            Ip = request.Ip
        };

        var result = await _data.CambiarEstadoAdminAsync(model, cancellationToken);
        return new CambiarEstadoAdminProcesoResponse(result.ReservaGuid, result.EstadoAnterior, result.EstadoNuevo);
    }

    public Task<Guid> RegistrarReseniaAsync(RegistrarReseniaProcesoRequest request, CancellationToken cancellationToken = default)
    {
        return _data.RegistrarReseniaAsync(request.ReservaGuid, request.Rating, request.Comentario, request.Usuario, request.Ip, cancellationToken);
    }

    public Task<int> VencerPendientesAsync(string usuario, string ip, CancellationToken cancellationToken = default)
    {
        return _data.VencerPendientesAsync(usuario, ip, cancellationToken);
    }
}

