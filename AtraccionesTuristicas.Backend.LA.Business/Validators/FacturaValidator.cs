using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Factura;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class FacturaValidator
{
    public static IReadOnlyCollection<string> ValidateFilter(FacturaFiltroRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de filtro de facturas es obligatoria.");
            return errors;
        }

        if (request.ReservaId.HasValue && request.ReservaId.Value <= 0)
        {
            errors.Add("La reserva debe ser mayor a cero.");
        }

        if (!string.IsNullOrWhiteSpace(request.Estado) &&
            !new[] { "EMITIDA", "AUTORIZADA", "ANULADA", "RECHAZADA" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            errors.Add("El estado del filtro debe ser EMITIDA, AUTORIZADA, ANULADA o RECHAZADA.");
        }

        if (request.FechaDesde.HasValue && request.FechaHasta.HasValue && request.FechaDesde > request.FechaHasta)
        {
            errors.Add("La fecha desde no puede ser mayor que la fecha hasta.");
        }

        if (request.PageNumber <= 0)
        {
            errors.Add("El número de página debe ser mayor a cero.");
        }

        if (request.PageSize <= 0 || request.PageSize > 200)
        {
            errors.Add("El tamaño de página debe estar entre 1 y 200.");
        }

        return errors;
    }
}