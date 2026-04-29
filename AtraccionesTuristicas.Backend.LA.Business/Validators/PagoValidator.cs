using AtraccionesTuristicas.Backend.LA.Business.DTOs.Pago;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class PagoValidator
{
    public static IReadOnlyCollection<string> ValidateFilter(PagoFiltroRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("El filtro es obligatorio.");
            return errors;
        }

        if (request.PageNumber <= 0)
            errors.Add("PageNumber debe ser mayor a cero.");

        if (request.PageSize <= 0 || request.PageSize > 200)
            errors.Add("PageSize debe estar entre 1 y 200.");

        if (request.FechaDesdeUtc.HasValue && request.FechaHastaUtc.HasValue && request.FechaDesdeUtc > request.FechaHastaUtc)
            errors.Add("FechaDesdeUtc no puede ser mayor que FechaHastaUtc.");

        return errors;
    }
}

