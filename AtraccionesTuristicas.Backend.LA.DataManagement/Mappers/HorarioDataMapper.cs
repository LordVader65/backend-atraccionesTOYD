using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class HorarioDataMapper
{
    public static HorarioDataModel ToDataModel(HorarioEntity entity)
    {
        return new HorarioDataModel
        {
            HorarioId = entity.hor_id,
            HorarioGuid = entity.hor_guid,
            AtraccionId = entity.at_id,
            Fecha = entity.hor_fecha,
            HoraInicio = entity.hor_hora_inicio,
            HoraFin = entity.hor_hora_fin,
            CapacidadMaxima = entity.hor_capacidad_maxima,
            CuposDisponibles = entity.hor_cupos_disponibles,
            CuposBloqueados = entity.hor_cupos_bloqueados,
            FechaIngreso = entity.hor_fecha_ingreso,
            UsuarioIngreso = entity.hor_usuario_ingreso,
            IpIngreso = entity.hor_ip_ingreso,
            FechaModificacion = entity.hor_fecha_mod,
            UsuarioModificacion = entity.hor_usuario_mod,
            IpModificacion = entity.hor_ip_mod,
            FechaEliminacion = entity.hor_fecha_eliminacion,
            UsuarioEliminacion = entity.hor_usuario_eliminacion,
            IpEliminacion = entity.hor_ip_eliminacion,
            Estado = entity.hor_estado,
            RowVersion = entity.hor_row_version,
            Atraccion = entity.atraccion is null ? null : AtraccionDataMapper.ToDataModel(entity.atraccion)
        };
    }

    public static HorarioEntity ToEntity(HorarioDataModel model)
    {
        return new HorarioEntity
        {
            hor_id = model.HorarioId,
            hor_guid = model.HorarioGuid,
            at_id = model.AtraccionId,
            hor_fecha = model.Fecha,
            hor_hora_inicio = model.HoraInicio,
            hor_hora_fin = model.HoraFin,
            hor_capacidad_maxima = model.CapacidadMaxima,
            hor_cupos_disponibles = model.CuposDisponibles,
            hor_cupos_bloqueados = model.CuposBloqueados,
            hor_fecha_ingreso = model.FechaIngreso,
            hor_usuario_ingreso = model.UsuarioIngreso,
            hor_ip_ingreso = model.IpIngreso,
            hor_fecha_mod = model.FechaModificacion,
            hor_usuario_mod = model.UsuarioModificacion,
            hor_ip_mod = model.IpModificacion,
            hor_fecha_eliminacion = model.FechaEliminacion,
            hor_usuario_eliminacion = model.UsuarioEliminacion,
            hor_ip_eliminacion = model.IpEliminacion,
            hor_estado = model.Estado,
            hor_row_version = model.RowVersion
        };
    }

    public static void UpdateEntity(HorarioDataModel model, HorarioEntity entity)
    {
        entity.at_id = model.AtraccionId;
        entity.hor_fecha = model.Fecha;
        entity.hor_hora_inicio = model.HoraInicio;
        entity.hor_hora_fin = model.HoraFin;
        entity.hor_capacidad_maxima = model.CapacidadMaxima;
        entity.hor_cupos_disponibles = model.CuposDisponibles;
        entity.hor_cupos_bloqueados = model.CuposBloqueados;
        entity.hor_fecha_mod = model.FechaModificacion;
        entity.hor_usuario_mod = model.UsuarioModificacion;
        entity.hor_ip_mod = model.IpModificacion;
        entity.hor_fecha_eliminacion = model.FechaEliminacion;
        entity.hor_usuario_eliminacion = model.UsuarioEliminacion;
        entity.hor_ip_eliminacion = model.IpEliminacion;
        entity.hor_estado = model.Estado;
    }
}
