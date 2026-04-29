using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class CategoriaDataMapper
{
    public static CategoriaDataModel ToDataModel(CategoriaEntity entity)
    {
        return new CategoriaDataModel
        {
            CategoriaId = entity.cat_id,
            CategoriaGuid = entity.cat_guid,
            CategoriaPadreId = entity.cat_parent_id,
            Codigo = entity.cat_codigo,
            Nombre = entity.cat_nombre,
            Tipo = entity.cat_tipo,
            FechaIngreso = entity.cat_fecha_ingreso,
            UsuarioIngreso = entity.cat_usuario_ingreso,
            IpIngreso = entity.cat_ip_ingreso,
            FechaModificacion = entity.cat_fecha_mod,
            UsuarioModificacion = entity.cat_usuario_mod,
            IpModificacion = entity.cat_ip_mod,
            FechaEliminacion = entity.cat_fecha_eliminacion,
            UsuarioEliminacion = entity.cat_usuario_eliminacion,
            IpEliminacion = entity.cat_ip_eliminacion,
            Estado = entity.cat_estado
        };
    }

    public static CategoriaEntity ToEntity(CategoriaDataModel model)
    {
        return new CategoriaEntity
        {
            cat_id = model.CategoriaId,
            cat_guid = model.CategoriaGuid,
            cat_parent_id = model.CategoriaPadreId,
            cat_codigo = model.Codigo,
            cat_nombre = model.Nombre,
            cat_tipo = model.Tipo,
            cat_fecha_ingreso = model.FechaIngreso,
            cat_usuario_ingreso = model.UsuarioIngreso,
            cat_ip_ingreso = model.IpIngreso,
            cat_fecha_mod = model.FechaModificacion,
            cat_usuario_mod = model.UsuarioModificacion,
            cat_ip_mod = model.IpModificacion,
            cat_fecha_eliminacion = model.FechaEliminacion,
            cat_usuario_eliminacion = model.UsuarioEliminacion,
            cat_ip_eliminacion = model.IpEliminacion,
            cat_estado = model.Estado
        };
    }

    public static void UpdateEntity(CategoriaDataModel model, CategoriaEntity entity)
    {
        entity.cat_parent_id = model.CategoriaPadreId;
        entity.cat_codigo = model.Codigo;
        entity.cat_nombre = model.Nombre;
        entity.cat_tipo = model.Tipo;
        entity.cat_fecha_mod = model.FechaModificacion;
        entity.cat_usuario_mod = model.UsuarioModificacion;
        entity.cat_ip_mod = model.IpModificacion;
        entity.cat_fecha_eliminacion = model.FechaEliminacion;
        entity.cat_usuario_eliminacion = model.UsuarioEliminacion;
        entity.cat_ip_eliminacion = model.IpEliminacion;
        entity.cat_estado = model.Estado;
    }
}
