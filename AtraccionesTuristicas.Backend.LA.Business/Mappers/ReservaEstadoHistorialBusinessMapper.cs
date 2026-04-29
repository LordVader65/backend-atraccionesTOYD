using AtraccionesTuristicas.Backend.LA.Business.DTOs.ReservaEstadoHistorial;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class ReservaEstadoHistorialBusinessMapper
{
    public static ReservaEstadoHistorialResponse ToResponse(ReservaEstadoHistorialDataModel model)
    {
        return new ReservaEstadoHistorialResponse
        {
            HistorialId = model.HistorialId,
            HistorialGuid = model.HistorialGuid,
            ReservaId = model.ReservaId,
            EstadoAnterior = model.EstadoAnterior,
            EstadoNuevo = model.EstadoNuevo,
            Motivo = model.Motivo,
            FechaUtc = model.FechaUtc,
            Usuario = model.Usuario,
            Ip = model.Ip
        };
    }
}

