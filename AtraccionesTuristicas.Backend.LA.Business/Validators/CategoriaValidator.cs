using AtraccionesTuristicas.Backend.LA.Business.DTOs.Categoria;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class CategoriaValidator
{
    private static readonly string[] TiposValidos = new[] { "TIPO", "SUBTIPO", "ETIQUETA" };

    public static IReadOnlyCollection<string> ValidateCreate(CrearCategoriaRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(request.Codigo)) errors.Add("El código es obligatorio.");
        else if (request.Codigo.Trim().Length > 50) errors.Add("El código no puede exceder 50 caracteres.");
        if (string.IsNullOrWhiteSpace(request.Nombre)) errors.Add("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.Tipo) || !TiposValidos.Contains(request.Tipo.Trim().ToUpperInvariant()))
            errors.Add("El tipo debe ser TIPO, SUBTIPO o ETIQUETA.");
        if (string.IsNullOrWhiteSpace(request.UsuarioIngreso)) errors.Add("El usuario de ingreso es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.IpIngreso)) errors.Add("La IP de ingreso es obligatoria.");
        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdate(ActualizarCategoriaRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.CategoriaId <= 0) errors.Add("El categoriaId debe ser mayor a cero.");
        if (string.IsNullOrWhiteSpace(request.Codigo)) errors.Add("El código es obligatorio.");
        else if (request.Codigo.Trim().Length > 50) errors.Add("El código no puede exceder 50 caracteres.");
        if (string.IsNullOrWhiteSpace(request.Nombre)) errors.Add("El nombre es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.Tipo) || !TiposValidos.Contains(request.Tipo.Trim().ToUpperInvariant()))
            errors.Add("El tipo debe ser TIPO, SUBTIPO o ETIQUETA.");
        if (!new[] { "A", "I" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase)) errors.Add("El estado debe ser A o I.");
        if (string.IsNullOrWhiteSpace(request.UsuarioModificacion)) errors.Add("El usuario de modificación es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.IpModificacion)) errors.Add("La IP de modificación es obligatoria.");
        return errors;
    }
}
