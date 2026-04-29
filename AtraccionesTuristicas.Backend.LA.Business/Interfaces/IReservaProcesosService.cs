using AtraccionesTuristicas.Backend.LA.Business.DTOs.Procesos;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IReservaProcesosService
{
    Task<CrearReservaProcesoResponse> CrearReservaAsync(CrearReservaProcesoRequest request, CancellationToken cancellationToken = default);
    Task<ConfirmarPagoProcesoResponse> ConfirmarPagoAsync(Guid reservaGuid, ConfirmarPagoProcesoRequest request, CancellationToken cancellationToken = default);
    Task<GenerarFacturaProcesoResponse> GenerarFacturaAsync(Guid reservaGuid, GenerarFacturaProcesoRequest request, CancellationToken cancellationToken = default);
    Task<CancelarReservaProcesoResponse> CancelarReservaAsync(Guid reservaGuid, CancelarReservaProcesoRequest request, CancellationToken cancellationToken = default);
    Task<CambiarEstadoAdminProcesoResponse> CambiarEstadoAdminAsync(Guid reservaGuid, CambiarEstadoAdminProcesoRequest request, CancellationToken cancellationToken = default);
    Task<Guid> RegistrarReseniaAsync(RegistrarReseniaProcesoRequest request, CancellationToken cancellationToken = default);
    Task<int> VencerPendientesAsync(string usuario, string ip, CancellationToken cancellationToken = default);
}

