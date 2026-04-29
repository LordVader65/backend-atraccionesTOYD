using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Ticket;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class TicketBusinessMapper
{
    public static TicketFiltroDataModel ToDataModel(TicketFiltroRequest request)
    {
        return new TicketFiltroDataModel
        {
            AtraccionId = request.AtraccionId,
            TipoParticipante = request.TipoParticipante,
            Estado = request.Estado,
            PrecioMin = request.PrecioMin,
            PrecioMax = request.PrecioMax,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public static TicketResponse ToResponse(TicketDataModel model)
    {
        return new TicketResponse
        {
            TicketId = model.TicketId,
            TicketGuid = model.TicketGuid,
            AtraccionId = model.AtraccionId,
            Titulo = model.Titulo,
            Descripcion = model.Descripcion,
            Precio = model.Precio,
            Moneda = model.Moneda,
            TipoParticipante = model.TipoParticipante,
            MinPorReserva = model.MinPorReserva,
            MaxPorReserva = model.MaxPorReserva,
            FechaIngreso = model.FechaIngreso,
            Estado = model.Estado
        };
    }

    public static TicketAdminResponse ToAdminResponse(TicketDataModel model)
    {
        var baseResponse = ToResponse(model);
        return new TicketAdminResponse
        {
            TicketId = baseResponse.TicketId,
            TicketGuid = baseResponse.TicketGuid,
            AtraccionId = baseResponse.AtraccionId,
            Titulo = baseResponse.Titulo,
            Descripcion = baseResponse.Descripcion,
            Precio = baseResponse.Precio,
            Moneda = baseResponse.Moneda,
            TipoParticipante = baseResponse.TipoParticipante,
            MinPorReserva = baseResponse.MinPorReserva,
            MaxPorReserva = baseResponse.MaxPorReserva,
            FechaIngreso = baseResponse.FechaIngreso,
            Estado = baseResponse.Estado
        };
    }

    public static TicketDataModel ToDataModel(CrearTicketAdminRequest request)
    {
        return new TicketDataModel
        {
            AtraccionId = request.AtraccionId,
            Titulo = request.Titulo.Trim(),
            Descripcion = request.Descripcion,
            Precio = request.Precio,
            Moneda = request.Moneda.Trim().ToUpperInvariant(),
            TipoParticipante = request.TipoParticipante.Trim().ToUpperInvariant(),
            MinPorReserva = request.MinPorReserva,
            MaxPorReserva = request.MaxPorReserva,
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso.Trim(),
            IpIngreso = request.IpIngreso.Trim(),
            Estado = "A"
        };
    }

    public static void ApplyUpdate(ActualizarTicketAdminRequest request, TicketDataModel current)
    {
        current.AtraccionId = request.AtraccionId;
        current.Titulo = request.Titulo.Trim();
        current.Descripcion = request.Descripcion;
        current.Precio = request.Precio;
        current.Moneda = request.Moneda.Trim().ToUpperInvariant();
        current.TipoParticipante = request.TipoParticipante.Trim().ToUpperInvariant();
        current.MinPorReserva = request.MinPorReserva;
        current.MaxPorReserva = request.MaxPorReserva;
        current.Estado = request.Estado.Trim().ToUpperInvariant();
        current.FechaModificacion = DateTime.UtcNow;
        current.UsuarioModificacion = request.UsuarioModificacion.Trim();
        current.IpModificacion = request.IpModificacion.Trim();
    }

    public static PagedResponse<TicketResponse> ToPagedResponse(DataPageResult<TicketDataModel> result)
    {
        return new PagedResponse<TicketResponse>
        {
            Items = result.Items.Select(ToResponse).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords
        };
    }
}