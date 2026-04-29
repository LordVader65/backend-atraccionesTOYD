using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class AtraccionDataMapper
{
    public static AtraccionDataModel ToDataModel(AtraccionEntity entity)
    {
        return new AtraccionDataModel
        {
            AtraccionId = entity.at_id,
            AtraccionGuid = entity.at_guid,
            DestinoId = entity.des_id,
            NumeroEstablecimiento = entity.at_num_establecimiento,
            Nombre = entity.at_nombre,
            Descripcion = entity.at_descripcion,
            TotalResenias = entity.at_total_resenias,
            Direccion = entity.at_direccion,
            DuracionMinutos = entity.at_duracion_minutos,
            PuntoEncuentro = entity.at_punto_encuentro,
            PrecioReferencia = entity.at_precio_referencia,
            IncluyeAcompaniante = entity.at_incluye_acompaniante,
            IncluyeTransporte = entity.at_incluye_transporte,
            Disponible = entity.at_disponible,
            FechaIngreso = entity.at_fecha_ingreso,
            UsuarioIngreso = entity.at_usuario_ingreso,
            IpIngreso = entity.at_ip_ingreso,
            FechaModificacion = entity.at_fecha_mod,
            UsuarioModificacion = entity.at_usuario_mod,
            IpModificacion = entity.at_ip_mod,
            FechaEliminacion = entity.at_fecha_eliminacion,
            UsuarioEliminacion = entity.at_usuario_eliminacion,
            IpEliminacion = entity.at_ip_eliminacion,
            Estado = entity.at_estado,
            Destino = entity.destino is null ? null : DestinoDataMapper.ToDataModel(entity.destino)
        };
    }

    public static AtraccionEntity ToEntity(AtraccionDataModel model)
    {
        return new AtraccionEntity
        {
            at_id = model.AtraccionId,
            at_guid = model.AtraccionGuid,
            des_id = model.DestinoId,
            at_num_establecimiento = model.NumeroEstablecimiento,
            at_nombre = model.Nombre,
            at_descripcion = model.Descripcion,
            at_total_resenias = model.TotalResenias,
            at_direccion = model.Direccion,
            at_duracion_minutos = model.DuracionMinutos,
            at_punto_encuentro = model.PuntoEncuentro,
            at_precio_referencia = model.PrecioReferencia,
            at_incluye_acompaniante = model.IncluyeAcompaniante,
            at_incluye_transporte = model.IncluyeTransporte,
            at_disponible = model.Disponible,
            at_fecha_ingreso = model.FechaIngreso,
            at_usuario_ingreso = model.UsuarioIngreso,
            at_ip_ingreso = model.IpIngreso,
            at_fecha_mod = model.FechaModificacion,
            at_usuario_mod = model.UsuarioModificacion,
            at_ip_mod = model.IpModificacion,
            at_fecha_eliminacion = model.FechaEliminacion,
            at_usuario_eliminacion = model.UsuarioEliminacion,
            at_ip_eliminacion = model.IpEliminacion,
            at_estado = model.Estado
        };
    }

    public static void UpdateEntity(AtraccionDataModel model, AtraccionEntity entity)
    {
        entity.des_id = model.DestinoId;
        entity.at_num_establecimiento = model.NumeroEstablecimiento;
        entity.at_nombre = model.Nombre;
        entity.at_descripcion = model.Descripcion;
        entity.at_total_resenias = model.TotalResenias;
        entity.at_direccion = model.Direccion;
        entity.at_duracion_minutos = model.DuracionMinutos;
        entity.at_punto_encuentro = model.PuntoEncuentro;
        entity.at_precio_referencia = model.PrecioReferencia;
        entity.at_incluye_acompaniante = model.IncluyeAcompaniante;
        entity.at_incluye_transporte = model.IncluyeTransporte;
        entity.at_disponible = model.Disponible;
        entity.at_fecha_mod = model.FechaModificacion;
        entity.at_usuario_mod = model.UsuarioModificacion;
        entity.at_ip_mod = model.IpModificacion;
        entity.at_fecha_eliminacion = model.FechaEliminacion;
        entity.at_usuario_eliminacion = model.UsuarioEliminacion;
        entity.at_ip_eliminacion = model.IpEliminacion;
        entity.at_estado = model.Estado;
    }
}
