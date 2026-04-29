using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IFacturaDataService
{
    Task<FacturaDataModel?> ObtenerPorIdAsync(int facturaId, CancellationToken cancellationToken = default);
    Task<FacturaDataModel?> ObtenerPorGuidAsync(Guid facturaGuid, CancellationToken cancellationToken = default);
    Task<FacturaDataModel?> ObtenerPorNumeroAsync(string numero, CancellationToken cancellationToken = default);
    Task<FacturaDataModel?> ObtenerPorReservaIdAsync(int reservaId, CancellationToken cancellationToken = default);
    Task<FacturaDataModel?> ObtenerDetalleAsync(int facturaId, CancellationToken cancellationToken = default);
    Task<FacturaDataModel?> ObtenerDetallePorGuidAsync(Guid facturaGuid, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<FacturaDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<DataPageResult<FacturaDataModel>> BuscarAsync(FacturaFiltroDataModel filtro, CancellationToken cancellationToken = default);
    Task<DataPageResult<FacturaDataModel>> BuscarPorClienteAsync(int clienteId, string? estado, DateTime? fechaDesde, DateTime? fechaHasta, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<FacturaDataModel> CrearAsync(FacturaDataModel model, CancellationToken cancellationToken = default);
    Task<FacturaDataModel?> ActualizarAsync(FacturaDataModel model, CancellationToken cancellationToken = default);
    Task EliminarLogicoAsync(int facturaId, string usuario, string ip, string motivo, CancellationToken cancellationToken = default);
}
