using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class TicketDataMapper
{
    public static TicketDataModel ToDataModel(TicketEntity entity)
    {
        return new TicketDataModel
        {
            TicketId = entity.tck_id,
            TicketGuid = entity.tck_guid,
            AtraccionId = entity.at_id,
            Titulo = entity.tck_titulo,
            Descripcion = entity.tck_descripcion,
            Precio = entity.tck_precio,
            Moneda = entity.tck_moneda,
            TipoParticipante = entity.tck_tipo_participante,
            MinPorReserva = entity.tck_min_por_reserva,
            MaxPorReserva = entity.tck_max_por_reserva,
            FechaIngreso = entity.tck_fecha_ingreso,
            UsuarioIngreso = entity.tck_usuario_ingreso,
            IpIngreso = entity.tck_ip_ingreso,
            FechaModificacion = entity.tck_fecha_mod,
            UsuarioModificacion = entity.tck_usuario_mod,
            IpModificacion = entity.tck_ip_mod,
            FechaEliminacion = entity.tck_fecha_eliminacion,
            UsuarioEliminacion = entity.tck_usuario_eliminacion,
            IpEliminacion = entity.tck_ip_eliminacion,
            Estado = entity.tck_estado,
            RowVersion = entity.tck_row_version,
            Atraccion = entity.atraccion is null ? null : AtraccionDataMapper.ToDataModel(entity.atraccion)
        };
    }

    public static TicketEntity ToEntity(TicketDataModel model)
    {
        return new TicketEntity
        {
            tck_id = model.TicketId,
            tck_guid = model.TicketGuid,
            at_id = model.AtraccionId,
            tck_titulo = model.Titulo,
            tck_descripcion = model.Descripcion,
            tck_precio = model.Precio,
            tck_moneda = model.Moneda,
            tck_tipo_participante = model.TipoParticipante,
            tck_min_por_reserva = model.MinPorReserva,
            tck_max_por_reserva = model.MaxPorReserva,
            tck_fecha_ingreso = model.FechaIngreso,
            tck_usuario_ingreso = model.UsuarioIngreso,
            tck_ip_ingreso = model.IpIngreso,
            tck_fecha_mod = model.FechaModificacion,
            tck_usuario_mod = model.UsuarioModificacion,
            tck_ip_mod = model.IpModificacion,
            tck_fecha_eliminacion = model.FechaEliminacion,
            tck_usuario_eliminacion = model.UsuarioEliminacion,
            tck_ip_eliminacion = model.IpEliminacion,
            tck_estado = model.Estado,
            tck_row_version = model.RowVersion
        };
    }

    public static void UpdateEntity(TicketDataModel model, TicketEntity entity)
    {
        entity.at_id = model.AtraccionId;
        entity.tck_titulo = model.Titulo;
        entity.tck_descripcion = model.Descripcion;
        entity.tck_precio = model.Precio;
        entity.tck_moneda = model.Moneda;
        entity.tck_tipo_participante = model.TipoParticipante;
        entity.tck_min_por_reserva = model.MinPorReserva;
        entity.tck_max_por_reserva = model.MaxPorReserva;
        entity.tck_fecha_mod = model.FechaModificacion;
        entity.tck_usuario_mod = model.UsuarioModificacion;
        entity.tck_ip_mod = model.IpModificacion;
        entity.tck_fecha_eliminacion = model.FechaEliminacion;
        entity.tck_usuario_eliminacion = model.UsuarioEliminacion;
        entity.tck_ip_eliminacion = model.IpEliminacion;
        entity.tck_estado = model.Estado;
    }
}
