using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class CategoriaAtraccionDataMapper
{
    public static CategoriaAtraccionDataModel ToDataModel(CategoriaAtraccionEntity entity)
    {
        return new CategoriaAtraccionDataModel
        {
            CategoriaId = entity.cat_id,
            AtraccionId = entity.at_id,
            FechaIngreso = entity.ca_fecha_ingreso,
            UsuarioIngreso = entity.ca_usuario_ingreso,
            Estado = entity.ca_estado,
            Categoria = entity.categoria is null ? null : CategoriaDataMapper.ToDataModel(entity.categoria)
        };
    }

    public static CategoriaAtraccionEntity ToEntity(CategoriaAtraccionDataModel model)
    {
        return new CategoriaAtraccionEntity
        {
            cat_id = model.CategoriaId,
            at_id = model.AtraccionId,
            ca_fecha_ingreso = model.FechaIngreso,
            ca_usuario_ingreso = model.UsuarioIngreso,
            ca_estado = model.Estado
        };
    }

    public static void UpdateEntity(CategoriaAtraccionDataModel model, CategoriaAtraccionEntity entity)
    {
        entity.ca_estado = model.Estado;
    }
}
