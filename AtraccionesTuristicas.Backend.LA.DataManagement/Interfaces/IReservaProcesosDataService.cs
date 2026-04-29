using System.Text.Json;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IReservaProcesosDataService
{
    Task<CrearReservaProcesoResultDataModel> CrearReservaAsync(CrearReservaProcesoDataModel model, JsonDocument lineas, CancellationToken cancellationToken = default);
    Task<ConfirmarPagoProcesoResultDataModel> ConfirmarPagoAsync(ConfirmarPagoProcesoDataModel model, CancellationToken cancellationToken = default);
    Task<GenerarFacturaProcesoResultDataModel> GenerarFacturaAsync(GenerarFacturaProcesoDataModel model, CancellationToken cancellationToken = default);
    Task<CancelarReservaProcesoResultDataModel> CancelarReservaAsync(CancelarReservaProcesoDataModel model, CancellationToken cancellationToken = default);
    Task<CambiarEstadoAdminProcesoResultDataModel> CambiarEstadoAdminAsync(CambiarEstadoAdminProcesoDataModel model, CancellationToken cancellationToken = default);
    Task<int> VencerPendientesAsync(string usuario, string ip, CancellationToken cancellationToken = default);
    Task<Guid> RegistrarReseniaAsync(Guid reservaGuid, short rating, string? comentario, string usuario, string ip, CancellationToken cancellationToken = default);
}

