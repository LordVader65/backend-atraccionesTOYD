using AtraccionesTuristicas.Backend.LA.Business.DTOs.Rol;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class RolValidator
{
    public static IReadOnlyCollection<string> ValidateCreate(CrearRolRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(request.Codigo))
            errors.Add("El código del rol es obligatorio.");
        else if (request.Codigo.Trim().Length > 50)
            errors.Add("El código del rol no puede exceder 50 caracteres.");

        if (string.IsNullOrWhiteSpace(request.Descripcion))
            errors.Add("La descripción del rol es obligatoria.");

        if (string.IsNullOrWhiteSpace(request.UsuarioIngreso))
            errors.Add("El usuario de ingreso es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.IpIngreso))
            errors.Add("La IP de ingreso es obligatoria.");

        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdate(ActualizarRolRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.RolId <= 0)
            errors.Add("El rolId debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(request.Codigo))
            errors.Add("El código del rol es obligatorio.");
        else if (request.Codigo.Trim().Length > 50)
            errors.Add("El código del rol no puede exceder 50 caracteres.");

        if (string.IsNullOrWhiteSpace(request.Descripcion))
            errors.Add("La descripción del rol es obligatoria.");

        if (string.IsNullOrWhiteSpace(request.Estado) ||
            (!string.Equals(request.Estado, "A", StringComparison.OrdinalIgnoreCase) &&
             !string.Equals(request.Estado, "I", StringComparison.OrdinalIgnoreCase)))
        {
            errors.Add("El estado debe ser A o I.");
        }

        return errors;
    }
}
