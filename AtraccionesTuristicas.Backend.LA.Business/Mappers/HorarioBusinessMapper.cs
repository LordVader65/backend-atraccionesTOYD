using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Horario;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class HorarioBusinessMapper
{
    public static HorarioFiltroDataModel ToDataModel(HorarioFiltroRequest request)
    {
        return new HorarioFiltroDataModel
        {
            AtraccionId = request.AtraccionId,
            FechaDesde = request.FechaDesde,
            FechaHasta = request.FechaHasta,
            Estado = request.Estado,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public static HorarioResponse ToResponse(HorarioDataModel model)
    {
        return new HorarioResponse
        {
            HorarioId = model.HorarioId,
            HorarioGuid = model.HorarioGuid,
            AtraccionId = model.AtraccionId,
            Fecha = model.Fecha,
            HoraInicio = model.HoraInicio,
            HoraFin = model.HoraFin,
            CapacidadMaxima = model.CapacidadMaxima,
            CuposDisponibles = model.CuposDisponibles,
            CuposBloqueados = model.CuposBloqueados,
            FechaIngreso = model.FechaIngreso,
            Estado = model.Estado,
            AtraccionNombre = model.Atraccion?.Nombre
        };
    }

    public static HorarioAdminResponse ToAdminResponse(HorarioDataModel model)
    {
        var baseResponse = ToResponse(model);
        return new HorarioAdminResponse
        {
            HorarioId = baseResponse.HorarioId,
            HorarioGuid = baseResponse.HorarioGuid,
            AtraccionId = baseResponse.AtraccionId,
            Fecha = baseResponse.Fecha,
            HoraInicio = baseResponse.HoraInicio,
            HoraFin = baseResponse.HoraFin,
            CapacidadMaxima = baseResponse.CapacidadMaxima,
            CuposDisponibles = baseResponse.CuposDisponibles,
            CuposBloqueados = baseResponse.CuposBloqueados,
            FechaIngreso = baseResponse.FechaIngreso,
            Estado = baseResponse.Estado,
            AtraccionNombre = baseResponse.AtraccionNombre
        };
    }

    public static HorarioDataModel ToDataModel(CrearHorarioAdminRequest request)
    {
        return new HorarioDataModel
        {
            AtraccionId = request.AtraccionId,
            Fecha = request.Fecha,
            HoraInicio = request.HoraInicio,
            HoraFin = request.HoraFin,
            CapacidadMaxima = request.CapacidadMaxima,
            CuposDisponibles = request.CuposDisponibles,
            CuposBloqueados = request.CuposBloqueados,
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso.Trim(),
            IpIngreso = request.IpIngreso.Trim(),
            Estado = request.Estado.Trim().ToUpperInvariant()
        };
    }

    public static void ApplyUpdate(ActualizarHorarioAdminRequest request, HorarioDataModel current)
    {
        current.AtraccionId = request.AtraccionId;
        current.Fecha = request.Fecha;
        current.HoraInicio = request.HoraInicio;
        current.HoraFin = request.HoraFin;
        current.CapacidadMaxima = request.CapacidadMaxima;
        current.CuposDisponibles = request.CuposDisponibles;
        current.CuposBloqueados = request.CuposBloqueados;
        current.Estado = request.Estado.Trim().ToUpperInvariant();
        current.FechaModificacion = DateTime.UtcNow;
        current.UsuarioModificacion = request.UsuarioModificacion.Trim();
        current.IpModificacion = request.IpModificacion.Trim();
    }

    public static PagedResponse<HorarioResponse> ToPagedResponse(DataPageResult<HorarioDataModel> result)
    {
        return new PagedResponse<HorarioResponse>
        {
            Items = result.Items.Select(ToResponse).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords
        };
    }
}
