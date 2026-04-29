using AtraccionesTuristicas.Backend.LA.Business.DTOs.Usuario;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class UsuarioValidator
{
    public static IReadOnlyCollection<string> ValidateCreate(CrearUsuarioAdminRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(request.Login))
            errors.Add("El login es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.Password))
            errors.Add("La contraseña es obligatoria.");

        if (string.IsNullOrWhiteSpace(request.UsuarioRegistro))
            errors.Add("El usuario de registro es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.IpRegistro))
            errors.Add("La IP de registro es obligatoria.");

        if (!string.IsNullOrWhiteSpace(request.Estado) &&
            !new[] { "A", "I" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            errors.Add("El estado debe ser A o I.");
        }

        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdate(ActualizarUsuarioAdminRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.UsuarioId <= 0)
            errors.Add("El usuarioId debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(request.Login))
            errors.Add("El login es obligatorio.");

        if (!string.IsNullOrWhiteSpace(request.Estado) &&
            !new[] { "A", "I" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            errors.Add("El estado debe ser A o I.");
        }

        if (string.IsNullOrWhiteSpace(request.UsuarioModificacion))
            errors.Add("El usuario de modificación es obligatorio.");

        if (string.IsNullOrWhiteSpace(request.IpModificacion))
            errors.Add("La IP de modificación es obligatoria.");

        return errors;
    }
}
