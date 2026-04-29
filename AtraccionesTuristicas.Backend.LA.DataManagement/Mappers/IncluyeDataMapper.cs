using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class IncluyeDataMapper
{
    public static IncluyeDataModel ToDataModel(IncluyeEntity entity)
    {
        return new IncluyeDataModel
        {
            IncluyeId = entity.inc_id,
            IncluyeGuid = entity.inc_guid,
            Descripcion = entity.inc_descripcion,
            Tipo = entity.inc_tipo,
            Estado = entity.inc_estado
        };
    }

    public static IncluyeEntity ToEntity(IncluyeDataModel model)
    {
        return new IncluyeEntity
        {
            inc_id = model.IncluyeId,
            inc_guid = model.IncluyeGuid,
            inc_descripcion = model.Descripcion,
            inc_tipo = model.Tipo,
            inc_estado = model.Estado
        };
    }

    public static void UpdateEntity(IncluyeDataModel model, IncluyeEntity entity)
    {
        entity.inc_descripcion = model.Descripcion;
        entity.inc_tipo = model.Tipo;
        entity.inc_estado = model.Estado;
    }
}
