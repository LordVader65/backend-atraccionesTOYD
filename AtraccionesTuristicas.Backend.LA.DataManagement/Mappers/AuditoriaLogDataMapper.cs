using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class AuditoriaLogDataMapper
{
    public static AuditoriaLogDataModel ToDataModel(AuditoriaLogEntity entity)
    {
        return new AuditoriaLogDataModel
        {
            LogId = entity.log_id,
            LogGuid = entity.log_guid,
            Tabla = entity.log_tabla,
            Operacion = entity.log_operacion,
            RegistroId = entity.log_registro_id,
            RegistroGuid = entity.log_registro_guid,
            DatosAnteriores = entity.log_datos_anteriores,
            DatosNuevos = entity.log_datos_nuevos,
            FechaUtc = entity.log_fecha_utc,
            Usuario = entity.log_usuario,
            Ip = entity.log_ip,
            OrigenCanal = entity.log_origen_canal
        };
    }

    public static AuditoriaLogEntity ToEntity(AuditoriaLogDataModel model)
    {
        return new AuditoriaLogEntity
        {
            log_id = model.LogId,
            log_guid = model.LogGuid,
            log_tabla = model.Tabla,
            log_operacion = model.Operacion,
            log_registro_id = model.RegistroId,
            log_registro_guid = model.RegistroGuid,
            log_datos_anteriores = model.DatosAnteriores,
            log_datos_nuevos = model.DatosNuevos,
            log_fecha_utc = model.FechaUtc,
            log_usuario = model.Usuario,
            log_ip = model.Ip,
            log_origen_canal = model.OrigenCanal
        };
    }
}
