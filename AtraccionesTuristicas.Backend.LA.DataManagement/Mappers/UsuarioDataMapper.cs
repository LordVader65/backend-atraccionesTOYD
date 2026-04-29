using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class UsuarioDataMapper
{
    public static UsuarioDataModel ToDataModel(UsuarioEntity entity)
    {
        return new UsuarioDataModel
        {
            UsuarioId = entity.usu_id,
            UsuarioGuid = entity.usu_guid,
            Login = entity.usu_login,
            PasswordHash = entity.usu_password_hash,
            FechaRegistro = entity.usu_fecha_registro,
            UsuarioRegistro = entity.usu_usuario_registro,
            IpRegistro = entity.usu_ip_registro,
            FechaModificacion = entity.usu_fecha_mod,
            UsuarioModificacion = entity.usu_usuario_mod,
            IpModificacion = entity.usu_ip_mod,
            FechaEliminacion = entity.usu_fecha_eliminacion,
            UsuarioEliminacion = entity.usu_usuario_eliminacion,
            IpEliminacion = entity.usu_ip_eliminacion,
            Estado = entity.usu_estado,
            Roles = entity.usuario_roles?.Select(UsuarioRolDataMapper.ToDataModel).ToList() ?? new List<UsuarioRolDataModel>()
        };
    }

    public static UsuarioEntity ToEntity(UsuarioDataModel model)
    {
        return new UsuarioEntity
        {
            usu_id = model.UsuarioId,
            usu_guid = model.UsuarioGuid,
            usu_login = model.Login,
            usu_password_hash = model.PasswordHash,
            usu_fecha_registro = model.FechaRegistro,
            usu_usuario_registro = model.UsuarioRegistro,
            usu_ip_registro = model.IpRegistro,
            usu_fecha_mod = model.FechaModificacion,
            usu_usuario_mod = model.UsuarioModificacion,
            usu_ip_mod = model.IpModificacion,
            usu_fecha_eliminacion = model.FechaEliminacion,
            usu_usuario_eliminacion = model.UsuarioEliminacion,
            usu_ip_eliminacion = model.IpEliminacion,
            usu_estado = model.Estado
        };
    }

    public static void UpdateEntity(UsuarioDataModel model, UsuarioEntity entity)
    {
        entity.usu_login = model.Login;
        entity.usu_password_hash = model.PasswordHash;
        entity.usu_fecha_mod = model.FechaModificacion;
        entity.usu_usuario_mod = model.UsuarioModificacion;
        entity.usu_ip_mod = model.IpModificacion;
        entity.usu_fecha_eliminacion = model.FechaEliminacion;
        entity.usu_usuario_eliminacion = model.UsuarioEliminacion;
        entity.usu_ip_eliminacion = model.IpEliminacion;
        entity.usu_estado = model.Estado;
    }
}
