using AtraccionesTuristicas.Backend.LA.Business.DTOs.AtraccionIncluye;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class AtraccionIncluyeValidator
{
    public static IReadOnlyCollection<string> ValidateCreate(CrearAtraccionIncluyeRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.IncluyeId <= 0) errors.Add("El incluyeId debe ser mayor a cero.");
        if (request.AtraccionId <= 0) errors.Add("El atraccionId debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(request.UsuarioIngreso)) errors.Add("El usuario de ingreso es obligatorio.");
        if (!new[] { "A", "I" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase)) errors.Add("El estado debe ser A o I.");
        return errors;
    }
}

