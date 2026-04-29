using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class FacturaDataMapper
{
    public static FacturaDataModel ToDataModel(FacturaEntity entity)
    {
        return new FacturaDataModel
        {
            FacturaId = entity.fac_id,
            FacturaGuid = entity.fac_guid,
            ReservaId = entity.rev_id,
            Numero = entity.fac_numero,
            FechaEmision = entity.fac_fecha_emision,
            Total = entity.fac_total,
            Observacion = entity.fac_observacion,
            OrigenCanal = entity.fac_origen_canal,
            UsuarioIngreso = entity.fac_usuario_ingreso,
            IpIngreso = entity.fac_ip_ingreso,
            FechaModificacion = entity.fac_fecha_mod,
            UsuarioModificacion = entity.fac_usuario_mod,
            IpModificacion = entity.fac_ip_mod,
            FechaEliminacion = entity.fac_fecha_eliminacion,
            UsuarioEliminacion = entity.fac_usuario_eliminacion,
            IpEliminacion = entity.fac_ip_eliminacion,
            Estado = entity.fac_estado,
            MotivoInhabilitacion = entity.fac_motivo_inhabilitacion,
            RowVersion = entity.fac_row_version,
            DatosFacturacion = entity.datos_facturacion?.FirstOrDefault() is { } df ? DatosFacturacionDataMapper.ToDataModel(df) : null
        };
    }

    public static FacturaEntity ToEntity(FacturaDataModel model)
    {
        return new FacturaEntity
        {
            fac_id = model.FacturaId,
            fac_guid = model.FacturaGuid,
            rev_id = model.ReservaId,
            fac_numero = model.Numero,
            fac_fecha_emision = model.FechaEmision,
            fac_total = model.Total,
            fac_observacion = model.Observacion,
            fac_origen_canal = model.OrigenCanal,
            fac_usuario_ingreso = model.UsuarioIngreso,
            fac_ip_ingreso = model.IpIngreso,
            fac_fecha_mod = model.FechaModificacion,
            fac_usuario_mod = model.UsuarioModificacion,
            fac_ip_mod = model.IpModificacion,
            fac_fecha_eliminacion = model.FechaEliminacion,
            fac_usuario_eliminacion = model.UsuarioEliminacion,
            fac_ip_eliminacion = model.IpEliminacion,
            fac_estado = model.Estado,
            fac_motivo_inhabilitacion = model.MotivoInhabilitacion,
            fac_row_version = model.RowVersion
        };
    }

    public static void UpdateEntity(FacturaDataModel model, FacturaEntity entity)
    {
        entity.rev_id = model.ReservaId;
        entity.fac_numero = model.Numero;
        entity.fac_fecha_emision = model.FechaEmision;
        entity.fac_total = model.Total;
        entity.fac_observacion = model.Observacion;
        entity.fac_origen_canal = model.OrigenCanal;
        entity.fac_fecha_mod = model.FechaModificacion;
        entity.fac_usuario_mod = model.UsuarioModificacion;
        entity.fac_ip_mod = model.IpModificacion;
        entity.fac_fecha_eliminacion = model.FechaEliminacion;
        entity.fac_usuario_eliminacion = model.UsuarioEliminacion;
        entity.fac_ip_eliminacion = model.IpEliminacion;
        entity.fac_estado = model.Estado;
        entity.fac_motivo_inhabilitacion = model.MotivoInhabilitacion;
        entity.fac_row_version = model.RowVersion;
    }
}