using AtraccionesTuristicas.Backend.LA.Business.DTOs.UsuarioRol;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class UsuarioRolBusinessMapper
{
    public static UsuarioRolResponse ToResponse(UsuarioRolDataModel model)
    {
        return new UsuarioRolResponse
        {
            UsuarioRolId = model.UsuarioRolId,
            UsuarioId = model.UsuarioId,
            RolId = model.RolId,
            RolDescripcion = model.Rol?.RolDescripcion,
            Estado = model.Estado
        };
    }

    public static UsuarioRolDataModel ToDataModel(AsignarRolUsuarioRequest request)
    {
        return new UsuarioRolDataModel
        {
            UsuarioId = request.UsuarioId,
            RolId = request.RolId,
            Estado = request.Estado.Trim().ToUpperInvariant(),
            UsuarioRolUsuarioIngreso = "SYSTEM"
        };
    }
}
