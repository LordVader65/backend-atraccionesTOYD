using AtraccionesTuristicas.Backend.LA.Business.DTOs.ImagenAtraccion;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class ImagenAtraccionValidator
{
    public static IReadOnlyCollection<string> ValidateCreate(CrearImagenAtraccionRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.ImagenId <= 0) errors.Add("El imagenId debe ser mayor a cero.");
        if (request.AtraccionId <= 0) errors.Add("El atraccionId debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(request.UsuarioIngreso)) errors.Add("El usuario de ingreso es obligatorio.");
        if (!new[] { "A", "I" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase)) errors.Add("El estado debe ser A o I.");
        return errors;
    }
}
