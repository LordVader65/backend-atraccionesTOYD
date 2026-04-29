using AtraccionesTuristicas.Backend.LA.Business.DTOs.ReservaDetalle;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class ReservaDetalleBusinessMapper
{
    public static ReservaDetalleResponse ToResponse(ReservaDetalleDataModel model)
    {
        return new ReservaDetalleResponse
        {
            ReservaDetalleId = model.ReservaDetalleId,
            ReservaDetalleGuid = model.ReservaDetalleGuid,
            ReservaId = model.ReservaId,
            TicketId = model.TicketId,
            Cantidad = model.Cantidad,
            PrecioUnitario = model.PrecioUnitario,
            Subtotal = model.Subtotal
        };
    }
}
