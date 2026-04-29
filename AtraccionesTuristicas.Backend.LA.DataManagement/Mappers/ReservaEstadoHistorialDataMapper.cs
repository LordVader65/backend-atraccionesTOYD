using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class ReservaEstadoHistorialDataMapper
{
    public static ReservaEstadoHistorialDataModel ToDataModel(ReservaEstadoHistorialEntity entity)
    {
        return new ReservaEstadoHistorialDataModel
        {
            HistorialId = entity.reh_id,
            HistorialGuid = entity.reh_guid,
            ReservaId = entity.rev_id,
            EstadoAnterior = entity.reh_estado_anterior,
            EstadoNuevo = entity.reh_estado_nuevo,
            Motivo = entity.reh_motivo,
            FechaUtc = entity.reh_fecha_utc,
            Usuario = entity.reh_usuario,
            Ip = entity.reh_ip
        };
    }
}

