using AtraccionesTuristicas.Backend.LA.Business.DTOs.AuditoriaLog;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class AuditoriaLogBusinessMapper
{
    public static AuditoriaLogFiltroDataModel ToDataModel(AuditoriaLogFiltroRequest request)
    {
        return new AuditoriaLogFiltroDataModel
        {
            Tabla = request.Tabla,
            Operacion = request.Operacion,
            Usuario = request.Usuario,
            FechaDesdeUtc = request.FechaDesdeUtc,
            FechaHastaUtc = request.FechaHastaUtc,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public static AuditoriaLogResponse ToResponse(AuditoriaLogDataModel model)
    {
        return new AuditoriaLogResponse
        {
            LogId = model.LogId,
            LogGuid = model.LogGuid,
            Tabla = model.Tabla,
            Operacion = model.Operacion,
            RegistroId = model.RegistroId,
            RegistroGuid = model.RegistroGuid,
            FechaUtc = model.FechaUtc,
            Usuario = model.Usuario,
            Ip = model.Ip,
            OrigenCanal = model.OrigenCanal
        };
    }
}
