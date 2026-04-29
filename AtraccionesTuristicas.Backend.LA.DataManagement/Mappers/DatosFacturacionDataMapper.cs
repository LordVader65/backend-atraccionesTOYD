using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class DatosFacturacionDataMapper
{
    public static DatosFacturacionDataModel ToDataModel(DatosFacturacionEntity entity)
    {
        return new DatosFacturacionDataModel
        {
            DatosFacturacionId = entity.dfac_id,
            DatosFacturacionGuid = entity.dfac_guid,
            FacturaId = entity.fac_id,
            Nombre = entity.dfac_nombre,
            Apellido = entity.dfac_apellido,
            Correo = entity.dfac_correo,
            Telefono = entity.dfac_telefono
        };
    }

    public static DatosFacturacionEntity ToEntity(DatosFacturacionDataModel model)
    {
        return new DatosFacturacionEntity
        {
            dfac_id = model.DatosFacturacionId,
            dfac_guid = model.DatosFacturacionGuid,
            fac_id = model.FacturaId,
            dfac_nombre = model.Nombre,
            dfac_apellido = model.Apellido,
            dfac_correo = model.Correo,
            dfac_telefono = model.Telefono
        };
    }

    public static void UpdateEntity(DatosFacturacionDataModel model, DatosFacturacionEntity entity)
    {
        entity.fac_id = model.FacturaId;
        entity.dfac_nombre = model.Nombre;
        entity.dfac_apellido = model.Apellido;
        entity.dfac_correo = model.Correo;
        entity.dfac_telefono = model.Telefono;
    }
}
