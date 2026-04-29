using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class AtraccionIncluyeDataMapper
{
    public static AtraccionIncluyeDataModel ToDataModel(AtraccionIncluyeEntity entity)
    {
        return new AtraccionIncluyeDataModel
        {
            IncluyeId = entity.inc_id,
            AtraccionId = entity.at_id,
            FechaIngreso = entity.ai_fecha_ingreso,
            UsuarioIngreso = entity.ai_usuario_ingreso,
            Estado = entity.ai_estado,
            Incluye = entity.incluye is null ? null : IncluyeDataMapper.ToDataModel(entity.incluye)
        };
    }

    public static AtraccionIncluyeEntity ToEntity(AtraccionIncluyeDataModel model)
    {
        return new AtraccionIncluyeEntity
        {
            inc_id = model.IncluyeId,
            at_id = model.AtraccionId,
            ai_fecha_ingreso = model.FechaIngreso,
            ai_usuario_ingreso = model.UsuarioIngreso,
            ai_estado = model.Estado
        };
    }

    public static void UpdateEntity(AtraccionIncluyeDataModel model, AtraccionIncluyeEntity entity)
    {
        entity.ai_estado = model.Estado;
    }
}
