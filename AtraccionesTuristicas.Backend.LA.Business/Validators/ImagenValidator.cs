using AtraccionesTuristicas.Backend.LA.Business.DTOs.Imagen;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class ImagenValidator
{
    public static IReadOnlyCollection<string> ValidateCreate(CrearImagenRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(request.Url)) errors.Add("La url es obligatoria.");
        if (string.IsNullOrWhiteSpace(request.UsuarioIngreso)) errors.Add("El usuario de ingreso es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.IpIngreso)) errors.Add("La IP de ingreso es obligatoria.");
        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdate(ActualizarImagenRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.ImagenId <= 0) errors.Add("El imagenId debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(request.Url)) errors.Add("La url es obligatoria.");
        if (!new[] { "A", "I" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase)) errors.Add("El estado debe ser A o I.");
        return errors;
    }
}
