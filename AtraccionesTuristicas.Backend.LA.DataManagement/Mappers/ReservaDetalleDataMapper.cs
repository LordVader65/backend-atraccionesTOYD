using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class ReservaDetalleDataMapper
{
    public static ReservaDetalleDataModel ToDataModel(ReservaDetalleEntity entity)
    {
        return new ReservaDetalleDataModel
        {
            ReservaDetalleId = entity.rdet_id,
            ReservaDetalleGuid = entity.rdet_guid,
            ReservaId = entity.rev_id,
            TicketId = entity.tck_id,
            Cantidad = entity.rdet_cantidad,
            PrecioUnitario = entity.rdet_precio_unit,
            Subtotal = entity.rdet_subtotal,
            FechaIngreso = entity.rdet_fecha_ingreso,
            UsuarioIngreso = entity.rdet_usuario_ingreso,
            IpIngreso = entity.rdet_ip_ingreso,
            Estado = entity.rdet_estado,
            Ticket = entity.ticket is null ? null : TicketDataMapper.ToDataModel(entity.ticket)
        };
    }

    public static ReservaDetalleEntity ToEntity(ReservaDetalleDataModel model)
    {
        return new ReservaDetalleEntity
        {
            rdet_id = model.ReservaDetalleId,
            rdet_guid = model.ReservaDetalleGuid,
            rev_id = model.ReservaId,
            tck_id = model.TicketId,
            rdet_cantidad = model.Cantidad,
            rdet_precio_unit = model.PrecioUnitario,
            rdet_subtotal = model.Subtotal,
            rdet_fecha_ingreso = model.FechaIngreso,
            rdet_usuario_ingreso = model.UsuarioIngreso,
            rdet_ip_ingreso = model.IpIngreso,
            rdet_estado = model.Estado
        };
    }

    public static void UpdateEntity(ReservaDetalleDataModel model, ReservaDetalleEntity entity)
    {
        entity.rev_id = model.ReservaId;
        entity.tck_id = model.TicketId;
        entity.rdet_cantidad = model.Cantidad;
        entity.rdet_precio_unit = model.PrecioUnitario;
        entity.rdet_subtotal = model.Subtotal;
        entity.rdet_estado = model.Estado;
    }
}
