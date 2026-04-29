using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Resenia;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class ReseniaBusinessMapper
{
    public static ReseniaFiltroDataModel ToDataModel(ReseniaFiltroRequest request)
    {
        return new ReseniaFiltroDataModel
        {
            AtraccionId = request.AtraccionId,
            ReservaId = request.ReservaId,
            Rating = request.Rating,
            Estado = request.Estado,
            Texto = request.Texto,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public static ReseniaDataModel ToDataModel(CrearReseniaRequest request)
    {
        return new ReseniaDataModel
        {
            AtraccionId = request.AtraccionId,
            ReservaId = request.ReservaId,
            Comentario = request.Comentario,
            Rating = request.Rating,
            FechaCreacion = DateTime.UtcNow,
            UsuarioCreacion = request.UsuarioCreacion,
            IpCreacion = request.IpCreacion,
            Estado = "A"
        };
    }

    public static ReseniaDataModel ToDataModel(ActualizarReseniaRequest request, ReseniaDataModel current)
    {
        return new ReseniaDataModel
        {
            ReseniaId = current.ReseniaId,
            ReseniaGuid = current.ReseniaGuid,
            AtraccionId = request.AtraccionId,
            ReservaId = request.ReservaId,
            Comentario = request.Comentario,
            Rating = request.Rating,
            FechaCreacion = current.FechaCreacion,
            UsuarioCreacion = current.UsuarioCreacion,
            IpCreacion = current.IpCreacion,
            FechaModificacion = DateTime.UtcNow,
            UsuarioModificacion = request.UsuarioModificacion,
            IpModificacion = request.IpModificacion,
            FechaEliminacion = current.FechaEliminacion,
            UsuarioEliminacion = current.UsuarioEliminacion,
            IpEliminacion = current.IpEliminacion,
            Estado = request.Estado
        };
    }

    public static ReseniaResponse ToResponse(ReseniaDataModel model)
    {
        return new ReseniaResponse
        {
            ReseniaId = model.ReseniaId,
            ReseniaGuid = model.ReseniaGuid,
            AtraccionId = model.AtraccionId,
            ReservaId = model.ReservaId,
            Comentario = model.Comentario,
            Rating = model.Rating,
            FechaCreacion = model.FechaCreacion,
            Estado = model.Estado
        };
    }

    public static PagedResponse<ReseniaResponse> ToPagedResponse(DataPageResult<ReseniaDataModel> result)
    {
        return new PagedResponse<ReseniaResponse>
        {
            Items = result.Items.Select(ToResponse).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords
        };
    }
}
