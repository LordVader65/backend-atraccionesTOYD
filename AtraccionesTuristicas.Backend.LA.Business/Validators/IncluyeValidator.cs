using AtraccionesTuristicas.Backend.LA.Business.DTOs.Incluye;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class IncluyeValidator
{
    private static readonly string[] TiposValidos = new[] { "INCLUYE", "NO_INCLUYE" };

    public static IReadOnlyCollection<string> ValidateCreate(CrearIncluyeRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(request.Descripcion)) errors.Add("La descripción es obligatoria.");
        if (string.IsNullOrWhiteSpace(request.Tipo) || !TiposValidos.Contains(request.Tipo.Trim().ToUpperInvariant()))
            errors.Add("El tipo debe ser INCLUYE o NO_INCLUYE.");
        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdate(ActualizarIncluyeRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.IncluyeId <= 0) errors.Add("El incluyeId debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(request.Descripcion)) errors.Add("La descripción es obligatoria.");
        if (string.IsNullOrWhiteSpace(request.Tipo) || !TiposValidos.Contains(request.Tipo.Trim().ToUpperInvariant()))
            errors.Add("El tipo debe ser INCLUYE o NO_INCLUYE.");
        if (!new[] { "A", "I" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase)) errors.Add("El estado debe ser A o I.");
        return errors;
    }
}
