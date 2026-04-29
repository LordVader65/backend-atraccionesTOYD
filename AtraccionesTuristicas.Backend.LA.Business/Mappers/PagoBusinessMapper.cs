using AtraccionesTuristicas.Backend.LA.Business.DTOs.Pago;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class PagoBusinessMapper
{
    public static PagoFiltroDataModel ToDataModel(PagoFiltroRequest request)
    {
        return new PagoFiltroDataModel
        {
            Estado = request.Estado,
            Metodo = request.Metodo,
            PagoGuid = request.PagoGuid,
            ReservaId = request.ReservaId,
            FechaDesdeUtc = request.FechaDesdeUtc,
            FechaHastaUtc = request.FechaHastaUtc,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public static PagoResponse ToResponse(PagoDataModel model)
    {
        return new PagoResponse
        {
            PagoId = model.PagoId,
            PagoGuid = model.PagoGuid,
            ReservaId = model.ReservaId,
            Metodo = model.Metodo,
            Estado = model.Estado,
            Monto = model.Monto,
            Moneda = model.Moneda,
            ReferenciaExterna = model.ReferenciaExterna,
            Autorizacion = model.Autorizacion,
            FechaIntento = model.FechaIntento,
            FechaConfirmacion = model.FechaConfirmacion,
            OrigenCanal = model.OrigenCanal
        };
    }
}

