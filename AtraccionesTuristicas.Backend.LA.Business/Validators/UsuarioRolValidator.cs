using AtraccionesTuristicas.Backend.LA.Business.DTOs.UsuarioRol;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class UsuarioRolValidator
{
    public static IReadOnlyCollection<string> ValidateAsignar(AsignarRolUsuarioRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.UsuarioId <= 0) errors.Add("El usuarioId debe ser mayor a cero.");
        if (request.RolId <= 0) errors.Add("El rolId debe ser mayor a cero.");

        if (!string.IsNullOrWhiteSpace(request.Estado) &&
            !new[] { "A", "I" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            errors.Add("El estado debe ser A o I.");
        }

        return errors;
    }
}
