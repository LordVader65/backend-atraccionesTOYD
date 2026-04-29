using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Factura;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IFacturaService
{
    Task<FacturaResponse?> ObtenerPorIdAsync(int facturaId, CancellationToken cancellationToken = default);
    Task<FacturaResponse?> ObtenerPorGuidAsync(Guid facturaGuid, CancellationToken cancellationToken = default);
    Task<FacturaResponse?> ObtenerPorNumeroAsync(string numero, CancellationToken cancellationToken = default);
    Task<FacturaResponse?> ObtenerPorReservaIdAsync(int reservaId, CancellationToken cancellationToken = default);
    Task<FacturaResponse?> ObtenerDetalleAsync(int facturaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<FacturaResponse>> ListarAsync(CancellationToken cancellationToken = default);
    Task<PagedResponse<FacturaResponse>> BuscarAsync(FacturaFiltroRequest request, CancellationToken cancellationToken = default);

    Task<PagedResponse<FacturaResponse>> BuscarPorClienteGuidAsync(Guid clienteGuid, FacturaFiltroRequest request, CancellationToken cancellationToken = default);
    Task<FacturaResponse?> AnularAsync(Guid facturaGuid, string usuario, string ip, string motivo, CancellationToken cancellationToken = default);
}
