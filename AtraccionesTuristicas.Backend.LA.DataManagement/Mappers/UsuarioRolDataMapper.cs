using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class UsuarioRolDataMapper
{
    public static UsuarioRolDataModel ToDataModel(UsuarioRolEntity entity)
    {
        return new UsuarioRolDataModel
        {
            UsuarioRolId = entity.usu_rol_id,
            UsuarioId = entity.usu_id,
            RolId = entity.rol_id,
            Estado = entity.usu_rol_estado,
            UsuarioRolUsuarioIngreso = entity.usu_rol_usuario_ing,
            Rol = entity.rol is null ? null : RolDataMapper.ToDataModel(entity.rol)
        };
    }

    public static UsuarioRolEntity ToEntity(UsuarioRolDataModel model)
    {
        return new UsuarioRolEntity
        {
            usu_rol_id = model.UsuarioRolId,
            usu_id = model.UsuarioId,
            rol_id = model.RolId,
            usu_rol_estado = model.Estado,
            usu_rol_usuario_ing = model.UsuarioRolUsuarioIngreso
        };
    }

    public static void UpdateEntity(UsuarioRolDataModel model, UsuarioRolEntity entity)
    {
        entity.usu_id = model.UsuarioId;
        entity.rol_id = model.RolId;
        entity.usu_rol_estado = model.Estado;
    }
}
