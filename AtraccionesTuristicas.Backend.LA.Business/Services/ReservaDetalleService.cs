using AtraccionesTuristicas.Backend.LA.Business.DTOs.ReservaDetalle;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class ReservaDetalleService : IReservaDetalleService
{
    private readonly IReservaDataService _reservaData;
    private readonly IReservaDetalleDataService _detalleData;

    public ReservaDetalleService(IReservaDataService reservaData, IReservaDetalleDataService detalleData)
    {
        _reservaData = reservaData;
        _detalleData = detalleData;
    }

    public async Task<IReadOnlyCollection<ReservaDetalleResponse>> ListarPorReservaGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default)
    {
        if (reservaGuid == Guid.Empty)
            throw new ValidationException(new[] { "El guid de la reserva es obligatorio." });

        var reserva = await _reservaData.ObtenerPorGuidAsync(reservaGuid, cancellationToken);
        if (reserva is null) throw new NotFoundException("Reserva", reservaGuid);

        var items = await _detalleData.ListarPorReservaAsync(reserva.ReservaId, cancellationToken);
        return items.Select(ReservaDetalleBusinessMapper.ToResponse).ToList();
    }
}
