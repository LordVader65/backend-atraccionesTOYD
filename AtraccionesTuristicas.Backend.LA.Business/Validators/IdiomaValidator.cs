using AtraccionesTuristicas.Backend.LA.Business.DTOs.Idioma;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class IdiomaValidator
{
    public static IReadOnlyCollection<string> ValidateCreate(CrearIdiomaRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(request.Codigo)) errors.Add("El código de idioma es obligatorio.");
        else if (request.Codigo.Trim().Length > 10) errors.Add("El código de idioma no puede exceder 10 caracteres.");
        if (string.IsNullOrWhiteSpace(request.Descripcion)) errors.Add("La descripción es obligatoria.");
        if (string.IsNullOrWhiteSpace(request.UsuarioIngreso)) errors.Add("El usuario de ingreso es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.IpIngreso)) errors.Add("La IP de ingreso es obligatoria.");
        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdate(ActualizarIdiomaRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.IdiomaId <= 0) errors.Add("El idiomaId debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(request.Codigo)) errors.Add("El código de idioma es obligatorio.");
        else if (request.Codigo.Trim().Length > 10) errors.Add("El código de idioma no puede exceder 10 caracteres.");
        if (string.IsNullOrWhiteSpace(request.Descripcion)) errors.Add("La descripción es obligatoria.");
        if (!new[] { "A", "I" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase)) errors.Add("El estado debe ser A o I.");
        return errors;
    }
}
