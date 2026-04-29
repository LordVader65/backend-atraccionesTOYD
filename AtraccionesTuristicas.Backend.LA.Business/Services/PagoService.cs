using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Pago;
using AtraccionesTuristicas.Backend.LA.Business.Exceptions;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using AtraccionesTuristicas.Backend.LA.Business.Mappers;
using AtraccionesTuristicas.Backend.LA.Business.Validators;
using AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

namespace AtraccionesTuristicas.Backend.LA.Business.Services;

public class PagoService : IPagoService
{
    private readonly IPagoDataService _pagoData;
    private readonly IReservaDataService _reservaData;

    public PagoService(IPagoDataService pagoData, IReservaDataService reservaData)
    {
        _pagoData = pagoData;
        _reservaData = reservaData;
    }

    public async Task<PagoResponse?> ObtenerPorGuidAsync(Guid pagoGuid, CancellationToken cancellationToken = default)
    {
        if (pagoGuid == Guid.Empty) throw new ValidationException(new[] { "El guid del pago es obligatorio." });

        var model = await _pagoData.ObtenerPorGuidAsync(pagoGuid, cancellationToken);
        return model is null ? null : PagoBusinessMapper.ToResponse(model);
    }

    public async Task<PagedResponse<PagoResponse>> BuscarAsync(PagoFiltroRequest request, CancellationToken cancellationToken = default)
    {
        var errors = PagoValidator.ValidateFilter(request);
        if (errors.Count > 0) throw new ValidationException(errors);

        var filtro = PagoBusinessMapper.ToDataModel(request);
        var result = await _pagoData.BuscarAsync(filtro, cancellationToken);

        return new PagedResponse<PagoResponse>
        {
            Items = result.Items.Select(PagoBusinessMapper.ToResponse).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords
        };
    }

    public async Task<IReadOnlyCollection<PagoResponse>> ListarPorReservaGuidAsync(Guid reservaGuid, CancellationToken cancellationToken = default)
    {
        if (reservaGuid == Guid.Empty) throw new ValidationException(new[] { "El guid de la reserva es obligatorio." });

        var reserva = await _reservaData.ObtenerPorGuidAsync(reservaGuid, cancellationToken);
        if (reserva is null) throw new NotFoundException("Reserva", reservaGuid);

        var items = await _pagoData.ListarPorReservaAsync(reserva.ReservaId, cancellationToken);
        return items.Select(PagoBusinessMapper.ToResponse).ToList();
    }
}

