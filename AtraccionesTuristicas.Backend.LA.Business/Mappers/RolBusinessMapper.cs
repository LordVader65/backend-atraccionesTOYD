using AtraccionesTuristicas.Backend.LA.Business.DTOs.Rol;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class RolBusinessMapper
{
    public static RolDataModel ToDataModel(CrearRolRequest request)
    {
        return new RolDataModel
        {
            RolCodigo = request.Codigo.Trim().ToUpperInvariant(),
            RolDescripcion = request.Descripcion.Trim(),
            RolFechaIngreso = DateTime.UtcNow,
            RolUsuarioIngreso = request.UsuarioIngreso.Trim(),
            RolIpIngreso = request.IpIngreso.Trim(),
            RolEstado = "A"
        };
    }

    public static RolDataModel ToDataModel(ActualizarRolRequest request, RolDataModel current)
    {
        return new RolDataModel
        {
            RolId = current.RolId,
            RolGuid = current.RolGuid,
            RolCodigo = request.Codigo.Trim().ToUpperInvariant(),
            RolDescripcion = request.Descripcion.Trim(),
            RolFechaIngreso = current.RolFechaIngreso,
            RolUsuarioIngreso = current.RolUsuarioIngreso,
            RolIpIngreso = current.RolIpIngreso,
            RolFechaEliminacion = current.RolFechaEliminacion,
            RolUsuarioEliminacion = current.RolUsuarioEliminacion,
            RolIpEliminacion = current.RolIpEliminacion,
            RolEstado = request.Estado.Trim().ToUpperInvariant()
        };
    }

    public static RolResponse ToResponse(RolDataModel model)
    {
        return new RolResponse
        {
            RolId = model.RolId,
            RolGuid = model.RolGuid,
            Codigo = model.RolCodigo,
            Descripcion = model.RolDescripcion,
            Estado = model.RolEstado,
            FechaIngreso = model.RolFechaIngreso
        };
    }
}
