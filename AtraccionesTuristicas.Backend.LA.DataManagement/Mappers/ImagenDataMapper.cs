using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class ImagenDataMapper
{
    public static ImagenDataModel ToDataModel(ImagenEntity entity)
    {
        return new ImagenDataModel
        {
            ImagenId = entity.img_id,
            ImagenGuid = entity.img_guid,
            Url = entity.img_url,
            Descripcion = entity.img_descripcion,
            FechaIngreso = entity.img_fecha_ingreso,
            UsuarioIngreso = entity.img_usuario_ingreso,
            IpIngreso = entity.img_ip_ingreso,
            FechaEliminacion = entity.img_fecha_eliminacion,
            UsuarioEliminacion = entity.img_usuario_eliminacion,
            IpEliminacion = entity.img_ip_eliminacion,
            Estado = entity.img_estado
        };
    }

    public static ImagenEntity ToEntity(ImagenDataModel model)
    {
        return new ImagenEntity
        {
            img_id = model.ImagenId,
            img_guid = model.ImagenGuid,
            img_url = model.Url,
            img_descripcion = model.Descripcion,
            img_fecha_ingreso = model.FechaIngreso,
            img_usuario_ingreso = model.UsuarioIngreso,
            img_ip_ingreso = model.IpIngreso,
            img_fecha_eliminacion = model.FechaEliminacion,
            img_usuario_eliminacion = model.UsuarioEliminacion,
            img_ip_eliminacion = model.IpEliminacion,
            img_estado = model.Estado
        };
    }

    public static void UpdateEntity(ImagenDataModel model, ImagenEntity entity)
    {
        entity.img_url = model.Url;
        entity.img_descripcion = model.Descripcion;
        entity.img_fecha_eliminacion = model.FechaEliminacion;
        entity.img_usuario_eliminacion = model.UsuarioEliminacion;
        entity.img_ip_eliminacion = model.IpEliminacion;
        entity.img_estado = model.Estado;
    }
}
