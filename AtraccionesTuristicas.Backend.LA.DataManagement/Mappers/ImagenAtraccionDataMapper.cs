using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class ImagenAtraccionDataMapper
{
    public static ImagenAtraccionDataModel ToDataModel(ImagenAtraccionEntity entity)
    {
        return new ImagenAtraccionDataModel
        {
            ImagenId = entity.img_id,
            AtraccionId = entity.at_id,
            EsPrincipal = entity.ima_es_principal,
            Orden = entity.ima_orden,
            FechaIngreso = entity.ima_fecha_ingreso,
            UsuarioIngreso = entity.ima_usuario_ingreso,
            Estado = entity.ima_estado,
            Imagen = entity.imagen is null ? null : ImagenDataMapper.ToDataModel(entity.imagen)
        };
    }

    public static ImagenAtraccionEntity ToEntity(ImagenAtraccionDataModel model)
    {
        return new ImagenAtraccionEntity
        {
            img_id = model.ImagenId,
            at_id = model.AtraccionId,
            ima_es_principal = model.EsPrincipal,
            ima_orden = model.Orden,
            ima_fecha_ingreso = model.FechaIngreso,
            ima_usuario_ingreso = model.UsuarioIngreso,
            ima_estado = model.Estado
        };
    }

    public static void UpdateEntity(ImagenAtraccionDataModel model, ImagenAtraccionEntity entity)
    {
        entity.ima_es_principal = model.EsPrincipal;
        entity.ima_orden = model.Orden;
        entity.ima_estado = model.Estado;
    }
}
