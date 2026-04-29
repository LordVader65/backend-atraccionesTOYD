using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class RolDataMapper
{
    public static RolDataModel ToDataModel(RolEntity entity)
    {
        return new RolDataModel
        {
            RolId = entity.rol_id,
            RolGuid = entity.rol_guid,
            RolCodigo = entity.rol_codigo,
            RolDescripcion = entity.rol_descripcion,
            RolFechaIngreso = entity.rol_fecha_ingreso,
            RolUsuarioIngreso = entity.rol_usuario_ingreso,
            RolIpIngreso = entity.rol_ip_ingreso,
            RolFechaEliminacion = entity.rol_fecha_eliminacion,
            RolUsuarioEliminacion = entity.rol_usuario_eliminacion,
            RolIpEliminacion = entity.rol_ip_eliminacion,
            RolEstado = entity.rol_estado
        };
    }

    public static RolEntity ToEntity(RolDataModel model)
    {
        return new RolEntity
        {
            rol_id = model.RolId,
            rol_guid = model.RolGuid,
            rol_codigo = model.RolCodigo,
            rol_descripcion = model.RolDescripcion,
            rol_fecha_ingreso = model.RolFechaIngreso,
            rol_usuario_ingreso = model.RolUsuarioIngreso,
            rol_ip_ingreso = model.RolIpIngreso,
            rol_fecha_eliminacion = model.RolFechaEliminacion,
            rol_usuario_eliminacion = model.RolUsuarioEliminacion,
            rol_ip_eliminacion = model.RolIpEliminacion,
            rol_estado = model.RolEstado
        };
    }

    public static void UpdateEntity(RolDataModel model, RolEntity entity)
    {
        entity.rol_codigo = model.RolCodigo;
        entity.rol_descripcion = model.RolDescripcion;
        entity.rol_fecha_eliminacion = model.RolFechaEliminacion;
        entity.rol_usuario_eliminacion = model.RolUsuarioEliminacion;
        entity.rol_ip_eliminacion = model.RolIpEliminacion;
        entity.rol_estado = model.RolEstado;
    }
}
