using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class IdiomaDataMapper
{
    public static IdiomaDataModel ToDataModel(IdiomaEntity entity)
    {
        return new IdiomaDataModel
        {
            IdiomaId = entity.id_id,
            IdiomaGuid = entity.id_guid,
            Codigo = entity.id_codigo,
            Descripcion = entity.id_descripcion,
            FechaIngreso = entity.id_fecha_ingreso,
            UsuarioIngreso = entity.id_usuario_ingreso,
            IpIngreso = entity.id_ip_ingreso,
            Estado = entity.id_estado
        };
    }

    public static IdiomaEntity ToEntity(IdiomaDataModel model)
    {
        return new IdiomaEntity
        {
            id_id = model.IdiomaId,
            id_guid = model.IdiomaGuid,
            id_codigo = model.Codigo,
            id_descripcion = model.Descripcion,
            id_fecha_ingreso = model.FechaIngreso,
            id_usuario_ingreso = model.UsuarioIngreso,
            id_ip_ingreso = model.IpIngreso,
            id_estado = model.Estado
        };
    }

    public static void UpdateEntity(IdiomaDataModel model, IdiomaEntity entity)
    {
        entity.id_codigo = model.Codigo;
        entity.id_descripcion = model.Descripcion;
        entity.id_estado = model.Estado;
    }
}
