using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class IdiomaAtraccionDataMapper
{
    public static IdiomaAtraccionDataModel ToDataModel(IdiomaAtraccionEntity entity)
    {
        return new IdiomaAtraccionDataModel
        {
            IdiomaId = entity.id_id,
            AtraccionId = entity.at_id,
            FechaIngreso = entity.ia_fecha_ingreso,
            UsuarioIngreso = entity.ia_usuario_ingreso,
            Estado = entity.ia_estado,
            Idioma = entity.idioma is null ? null : IdiomaDataMapper.ToDataModel(entity.idioma)
        };
    }

    public static IdiomaAtraccionEntity ToEntity(IdiomaAtraccionDataModel model)
    {
        return new IdiomaAtraccionEntity
        {
            id_id = model.IdiomaId,
            at_id = model.AtraccionId,
            ia_fecha_ingreso = model.FechaIngreso,
            ia_usuario_ingreso = model.UsuarioIngreso,
            ia_estado = model.Estado
        };
    }

    public static void UpdateEntity(IdiomaAtraccionDataModel model, IdiomaAtraccionEntity entity)
    {
        entity.ia_estado = model.Estado;
    }
}