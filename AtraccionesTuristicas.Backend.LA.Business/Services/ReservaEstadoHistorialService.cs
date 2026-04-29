using AtraccionesTuristicas.Backend.LA.Business.DTOs.ReservaEstadoHistorial;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class ReservaEstadoHistorialService : IReservaEstadoHistorialService
{
    private readonly IReservaDataService _reservaData;
    private readonly IReservaEstadoHistorialDataService _historialData;

    public ReservaEstadoHistorialService(IReservaDataService reservaData, IReservaEstadoHistorialDataService historialData)
    {
        _reservaData = reservaData;
        _historialData = historialData;
    }

    public async Task<IReadOnlyCollection<ReservaEstadoHistorialResponse>> ListarPorReservaGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default)
    {
        if (reservaGuid == Guid.Empty)
            throw new ValidationException(new[] { "El guid de la reserva es obligatorio." });

        var reserva = await _reservaData.ObtenerPorGuidAsync(reservaGuid, cancellationToken);
        if (reserva is null) throw new NotFoundException("Reserva", reservaGuid);

        var items = await _historialData.ListarPorReservaAsync(reserva.ReservaId, cancellationToken);
        return items.Select(ReservaEstadoHistorialBusinessMapper.ToResponse).ToList();
    }
}

