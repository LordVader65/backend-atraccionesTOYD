using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Reserva;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class ReservaBusinessMapper
{
    public static ReservaFiltroDataModel ToDataModel(ReservaFiltroRequest request)
    {
        return new ReservaFiltroDataModel
        {
            Codigo = request.Codigo,
            ClienteId = request.ClienteId,
            HorarioId = request.HorarioId,
            Estado = request.Estado,
            FechaDesdeUtc = request.FechaDesdeUtc,
            FechaHastaUtc = request.FechaHastaUtc,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public static ReservaDataModel ToDataModel(CrearReservaRequest request)
    {
        return new ReservaDataModel
        {
            ClienteId = request.ClienteId,
            HorarioId = request.HorarioId,
            FechaReservaUtc = DateTime.UtcNow,
            Subtotal = request.Subtotal,
            ValorIva = request.ValorIva,
            Total = request.Total,
            OrigenCanal = request.OrigenCanal ?? "web",
            Moneda = "USD",
            PorcentajeIva = 15,
            UsuarioIngreso = request.UsuarioIngreso,
            IpIngreso = request.IpIngreso,
            Estado = "PENDIENTE_PAGO"
        };
    }

    public static ReservaDataModel ToDataModel(ActualizarReservaRequest request, ReservaDataModel current)
    {
        return new ReservaDataModel
        {
            ReservaId = current.ReservaId,
            ReservaGuid = current.ReservaGuid,
            Codigo = request.Codigo,
            ClienteId = request.ClienteId,
            HorarioId = request.HorarioId,
            FechaReservaUtc = current.FechaReservaUtc,
            Subtotal = request.Subtotal,
            ValorIva = request.ValorIva,
            Total = request.Total,
            OrigenCanal = request.OrigenCanal,
            UsuarioIngreso = current.UsuarioIngreso,
            IpIngreso = current.IpIngreso,
            FechaModificacion = DateTime.UtcNow,
            UsuarioModificacion = request.UsuarioModificacion,
            IpModificacion = request.IpModificacion,
            FechaCancelacionUtc = current.FechaCancelacionUtc,
            UsuarioCancelacion = current.UsuarioCancelacion,
            IpCancelacion = current.IpCancelacion,
            MotivoCancelacion = current.MotivoCancelacion,
            Estado = request.Estado,
            Cliente = current.Cliente,
            Horario = current.Horario
        };
    }

    public static ReservaResponse ToResponse(ReservaDataModel model)
    {
        return new ReservaResponse
        {
            ReservaId = model.ReservaId,
            ReservaGuid = model.ReservaGuid,
            Codigo = model.Codigo,
            ClienteId = model.ClienteId,
            HorarioId = model.HorarioId,
            FechaReservaUtc = model.FechaReservaUtc,
            Subtotal = model.Subtotal,
            ValorIva = model.ValorIva,
            Total = model.Total,
            OrigenCanal = model.OrigenCanal,
            FechaCancelacion = model.FechaCancelacionUtc,
            MotivoCancelacion = model.MotivoCancelacion,
            Estado = model.Estado
        };
    }

    public static PagedResponse<ReservaResponse> ToPagedResponse(DataPageResult<ReservaDataModel> result)
    {
        return new PagedResponse<ReservaResponse>
        {
            Items = result.Items.Select(ToResponse).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords
        };
    }
}
