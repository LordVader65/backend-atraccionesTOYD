using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class ReservaDataMapper
{
    public static ReservaDataModel ToDataModel(ReservaEntity entity)
    {
        return new ReservaDataModel
        {
            ReservaId = entity.rev_id,
            ReservaGuid = entity.rev_guid,
            Codigo = entity.rev_codigo,
            ClienteId = entity.cli_id,
            HorarioId = entity.hor_id,
            FechaReservaUtc = entity.rev_fecha_reserva_utc,
            FechaExpiracionUtc = entity.rev_fecha_expiracion_utc,
            Subtotal = entity.rev_subtotal,
            ValorIva = entity.rev_valor_iva,
            Total = entity.rev_total,
            PorcentajeIva = entity.rev_porcentaje_iva,
            Moneda = entity.rev_moneda,
            OrigenCanal = entity.rev_origen_canal,
            CodigoExterno = entity.rev_codigo_externo,
            ProveedorExterno = entity.rev_proveedor_externo,
            Observacion = entity.rev_observacion,
            UsuarioIngreso = entity.rev_usuario_ingreso,
            IpIngreso = entity.rev_ip_ingreso,
            FechaModificacion = entity.rev_fecha_mod,
            UsuarioModificacion = entity.rev_usuario_mod,
            IpModificacion = entity.rev_ip_mod,
            FechaCancelacionUtc = entity.rev_fecha_cancelacion_utc,
            UsuarioCancelacion = entity.rev_usuario_cancelacion,
            IpCancelacion = entity.rev_ip_cancelacion,
            MotivoCancelacion = entity.rev_motivo_cancelacion,
            CanceladaPor = entity.rev_cancelada_por,
            RequiereReembolso = entity.rev_requiere_reembolso,
            RowVersion = entity.rev_row_version,
            Estado = entity.rev_estado,
            Cliente = entity.cliente is null ? null : ClienteDataMapper.ToDataModel(entity.cliente),
            Horario = entity.horario is null ? null : HorarioDataMapper.ToDataModel(entity.horario)
        };
    }

    public static ReservaEntity ToEntity(ReservaDataModel model)
    {
        return new ReservaEntity
        {
            rev_id = model.ReservaId,
            rev_guid = model.ReservaGuid,
            rev_codigo = model.Codigo,
            cli_id = model.ClienteId,
            hor_id = model.HorarioId,
            rev_fecha_reserva_utc = model.FechaReservaUtc,
            rev_fecha_expiracion_utc = model.FechaExpiracionUtc,
            rev_subtotal = model.Subtotal,
            rev_valor_iva = model.ValorIva,
            rev_total = model.Total,
            rev_porcentaje_iva = model.PorcentajeIva,
            rev_moneda = model.Moneda,
            rev_origen_canal = model.OrigenCanal,
            rev_codigo_externo = model.CodigoExterno,
            rev_proveedor_externo = model.ProveedorExterno,
            rev_observacion = model.Observacion,
            rev_usuario_ingreso = model.UsuarioIngreso,
            rev_ip_ingreso = model.IpIngreso,
            rev_fecha_mod = model.FechaModificacion,
            rev_usuario_mod = model.UsuarioModificacion,
            rev_ip_mod = model.IpModificacion,
            rev_fecha_cancelacion_utc = model.FechaCancelacionUtc,
            rev_usuario_cancelacion = model.UsuarioCancelacion,
            rev_ip_cancelacion = model.IpCancelacion,
            rev_motivo_cancelacion = model.MotivoCancelacion,
            rev_cancelada_por = model.CanceladaPor,
            rev_requiere_reembolso = model.RequiereReembolso,
            rev_estado = model.Estado
        };
    }

    public static void UpdateEntity(ReservaDataModel model, ReservaEntity entity)
    {
        entity.cli_id = model.ClienteId;
        entity.hor_id = model.HorarioId;
        entity.rev_codigo = model.Codigo;
        entity.rev_fecha_expiracion_utc = model.FechaExpiracionUtc;
        entity.rev_subtotal = model.Subtotal;
        entity.rev_valor_iva = model.ValorIva;
        entity.rev_total = model.Total;
        entity.rev_porcentaje_iva = model.PorcentajeIva;
        entity.rev_moneda = model.Moneda;
        entity.rev_origen_canal = model.OrigenCanal;
        entity.rev_codigo_externo = model.CodigoExterno;
        entity.rev_proveedor_externo = model.ProveedorExterno;
        entity.rev_observacion = model.Observacion;
        entity.rev_fecha_mod = model.FechaModificacion;
        entity.rev_usuario_mod = model.UsuarioModificacion;
        entity.rev_ip_mod = model.IpModificacion;
        entity.rev_fecha_cancelacion_utc = model.FechaCancelacionUtc;
        entity.rev_usuario_cancelacion = model.UsuarioCancelacion;
        entity.rev_ip_cancelacion = model.IpCancelacion;
        entity.rev_motivo_cancelacion = model.MotivoCancelacion;
        entity.rev_cancelada_por = model.CanceladaPor;
        entity.rev_requiere_reembolso = model.RequiereReembolso;
        entity.rev_estado = model.Estado;
    }
}
