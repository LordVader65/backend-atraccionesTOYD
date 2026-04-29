using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Factura;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class FacturaService : IFacturaService
{
    private readonly IFacturaDataService _facturaDataService;
    private readonly IClienteDataService _clienteDataService;

    public FacturaService(IFacturaDataService facturaDataService, IClienteDataService clienteDataService)
    {
        _facturaDataService = facturaDataService;
        _clienteDataService = clienteDataService;
    }

    public async Task<FacturaResponse?> ObtenerPorIdAsync(int facturaId, CancellationToken cancellationToken = default)
    {
        var data = await _facturaDataService.ObtenerPorIdAsync(facturaId, cancellationToken);
        return data is null ? null : FacturaBusinessMapper.ToResponse(data);
    }

    public async Task<FacturaResponse?> ObtenerPorGuidAsync(Guid facturaGuid, CancellationToken cancellationToken = default)
    {
        if (facturaGuid == Guid.Empty)
        {
            throw new ValidationException(new[] { "El guid de factura es obligatorio." });
        }

        var data = await _facturaDataService.ObtenerPorGuidAsync(facturaGuid, cancellationToken);
        return data is null ? null : FacturaBusinessMapper.ToResponse(data);
    }

    public async Task<FacturaResponse?> ObtenerPorNumeroAsync(string numero, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(numero))
        {
            throw new ValidationException(new[] { "El número de factura es obligatorio." });
        }

        var data = await _facturaDataService.ObtenerPorNumeroAsync(numero.Trim(), cancellationToken);
        return data is null ? null : FacturaBusinessMapper.ToResponse(data);
    }

    public async Task<FacturaResponse?> ObtenerPorReservaIdAsync(int reservaId, CancellationToken cancellationToken = default)
    {
        if (reservaId <= 0)
        {
            throw new ValidationException(new[] { "La reserva es obligatoria." });
        }

        var data = await _facturaDataService.ObtenerPorReservaIdAsync(reservaId, cancellationToken);
        return data is null ? null : FacturaBusinessMapper.ToResponse(data);
    }

    public async Task<FacturaResponse?> ObtenerDetalleAsync(int facturaId, CancellationToken cancellationToken = default)
    {
        var data = await _facturaDataService.ObtenerDetalleAsync(facturaId, cancellationToken);
        return data is null ? null : FacturaBusinessMapper.ToResponse(data);
    }

    public async Task<IReadOnlyCollection<FacturaResponse>> ListarAsync(CancellationToken cancellationToken = default)
    {
        var data = await _facturaDataService.ListarAsync(cancellationToken);
        return data.Select(FacturaBusinessMapper.ToResponse).ToList();
    }

    public async Task<PagedResponse<FacturaResponse>> BuscarAsync(FacturaFiltroRequest request, CancellationToken cancellationToken = default)
    {
        var errors = FacturaValidator.ValidateFilter(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var filtro = FacturaBusinessMapper.ToDataModel(request);
        var result = await _facturaDataService.BuscarAsync(filtro, cancellationToken);
        return FacturaBusinessMapper.ToPagedResponse(result);
    }

    public async Task<PagedResponse<FacturaResponse>> BuscarPorClienteGuidAsync(
        Guid clienteGuid,
        FacturaFiltroRequest request,
        CancellationToken cancellationToken = default)
    {
        if (clienteGuid == Guid.Empty)
        {
            throw new ValidationException(new[] { "El guid del cliente es obligatorio." });
        }

        var errors = FacturaValidator.ValidateFilter(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var cliente = await _clienteDataService.ObtenerPorGuidAsync(clienteGuid, cancellationToken);
        if (cliente is null)
        {
            throw new NotFoundException("Cliente no encontrado.");
        }

        var result = await _facturaDataService.BuscarPorClienteAsync(
            cliente.ClienteId,
            string.IsNullOrWhiteSpace(request.Estado) ? null : request.Estado.Trim(),
            request.FechaDesde,
            request.FechaHasta,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        return FacturaBusinessMapper.ToPagedResponse(result);
    }

    public async Task<FacturaResponse?> AnularAsync(
        Guid facturaGuid,
        string usuario,
        string ip,
        string motivo,
        CancellationToken cancellationToken = default)
    {
        if (facturaGuid == Guid.Empty)
        {
            throw new ValidationException(new[] { "El guid de factura es obligatorio." });
        }

        if (string.IsNullOrWhiteSpace(usuario))
        {
            throw new ValidationException(new[] { "El usuario es obligatorio." });
        }

        if (string.IsNullOrWhiteSpace(ip))
        {
            throw new ValidationException(new[] { "La IP es obligatoria." });
        }

        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new ValidationException(new[] { "El motivo de anulación es obligatorio." });
        }

        var current = await _facturaDataService.ObtenerPorGuidAsync(facturaGuid, cancellationToken);
        if (current is null) return null;

        if (string.Equals(current.Estado, "ANULADA", StringComparison.OrdinalIgnoreCase))
        {
            return FacturaBusinessMapper.ToResponse(current);
        }

        current.Estado = "ANULADA";
        current.MotivoInhabilitacion = motivo.Trim();
        current.FechaModificacion = DateTime.UtcNow;
        current.UsuarioModificacion = usuario.Trim();
        current.IpModificacion = ip.Trim();

        var updated = await _facturaDataService.ActualizarAsync(current, cancellationToken);
        return updated is null ? null : FacturaBusinessMapper.ToResponse(updated);
    }
}
