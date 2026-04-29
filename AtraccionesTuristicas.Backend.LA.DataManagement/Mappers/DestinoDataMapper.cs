using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class DestinoDataMapper
{
    public static DestinoDataModel ToDataModel(DestinoEntity entity)
    {
        return new DestinoDataModel
        {
            DestinoId = entity.des_id,
            DestinoGuid = entity.des_guid,
            Nombre = entity.des_nombre,
            Pais = entity.des_pais,
            ImagenUrl = entity.des_imagen_url,
            FechaIngreso = entity.des_fecha_ingreso,
            UsuarioIngreso = entity.des_usuario_ingreso,
            IpIngreso = entity.des_ip_ingreso,
            FechaModificacion = entity.des_fecha_mod,
            UsuarioModificacion = entity.des_usuario_mod,
            IpModificacion = entity.des_ip_mod,
            FechaEliminacion = entity.des_fecha_eliminacion,
            UsuarioEliminacion = entity.des_usuario_eliminacion,
            IpEliminacion = entity.des_ip_eliminacion,
            Estado = entity.des_estado
        };
    }

    public static DestinoEntity ToEntity(DestinoDataModel model)
    {
        return new DestinoEntity
        {
            des_id = model.DestinoId,
            des_guid = model.DestinoGuid,
            des_nombre = model.Nombre,
            des_pais = model.Pais,
            des_imagen_url = model.ImagenUrl,
            des_fecha_ingreso = model.FechaIngreso,
            des_usuario_ingreso = model.UsuarioIngreso,
            des_ip_ingreso = model.IpIngreso,
            des_fecha_mod = model.FechaModificacion,
            des_usuario_mod = model.UsuarioModificacion,
            des_ip_mod = model.IpModificacion,
            des_fecha_eliminacion = model.FechaEliminacion,
            des_usuario_eliminacion = model.UsuarioEliminacion,
            des_ip_eliminacion = model.IpEliminacion,
            des_estado = model.Estado
        };
    }

    public static void UpdateEntity(DestinoDataModel model, DestinoEntity entity)
    {
        entity.des_nombre = model.Nombre;
        entity.des_pais = model.Pais;
        entity.des_imagen_url = model.ImagenUrl;
        entity.des_fecha_mod = model.FechaModificacion;
        entity.des_usuario_mod = model.UsuarioModificacion;
        entity.des_ip_mod = model.IpModificacion;
        entity.des_fecha_eliminacion = model.FechaEliminacion;
        entity.des_usuario_eliminacion = model.UsuarioEliminacion;
        entity.des_ip_eliminacion = model.IpEliminacion;
        entity.des_estado = model.Estado;
    }
}