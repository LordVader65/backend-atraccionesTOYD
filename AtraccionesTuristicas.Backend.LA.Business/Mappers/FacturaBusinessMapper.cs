using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Factura;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class FacturaBusinessMapper
{
    public static FacturaFiltroDataModel ToDataModel(FacturaFiltroRequest request)
    {
        return new FacturaFiltroDataModel
        {
            Numero = request.Numero,
            ReservaId = request.ReservaId,
            Estado = request.Estado,
            FechaDesde = request.FechaDesde,
            FechaHasta = request.FechaHasta,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public static FacturaResponse ToResponse(FacturaDataModel model)
    {
        return new FacturaResponse
        {
            FacturaId = model.FacturaId,
            FacturaGuid = model.FacturaGuid,
            ReservaId = model.ReservaId,
            Numero = model.Numero,
            FechaEmision = model.FechaEmision,
            Total = model.Total,
            Observacion = model.Observacion,
            OrigenCanal = model.OrigenCanal,
            Estado = model.Estado,
            MotivoInhabilitacion = model.MotivoInhabilitacion
        };
    }

    public static PagedResponse<FacturaResponse> ToPagedResponse(DataPageResult<FacturaDataModel> result)
    {
        return new PagedResponse<FacturaResponse>
        {
            Items = result.Items.Select(ToResponse).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords
        };
    }
}
