using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Ticket;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class TicketValidator
{
    private static readonly HashSet<string> TiposParticipanteValidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "Adulto", "Niño", "Grupo", "Estudiante", "Senior"
    };

    public static IReadOnlyCollection<string> ValidateFilter(TicketFiltroRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de filtro de tickets es obligatoria.");
            return errors;
        }

        if (request.AtraccionId.HasValue && request.AtraccionId.Value <= 0)
        {
            errors.Add("La atracción debe ser mayor a cero.");
        }

        if (!string.IsNullOrWhiteSpace(request.TipoParticipante) &&
            !TiposParticipanteValidos.Contains(request.TipoParticipante))
        {
            errors.Add("El tipo de participante no es válido.");
        }

        if (!string.IsNullOrWhiteSpace(request.Estado) &&
            !new[] { "A", "I" }.Contains(request.Estado, StringComparer.OrdinalIgnoreCase))
        {
            errors.Add("El estado del filtro debe ser A o I.");
        }

        if (request.PrecioMin.HasValue && request.PrecioMin.Value < 0)
        {
            errors.Add("El precio mínimo no puede ser negativo.");
        }

        if (request.PrecioMax.HasValue && request.PrecioMax.Value < 0)
        {
            errors.Add("El precio máximo no puede ser negativo.");
        }

        if (request.PrecioMin.HasValue && request.PrecioMax.HasValue && request.PrecioMin > request.PrecioMax)
        {
            errors.Add("El precio mínimo no puede ser mayor que el máximo.");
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

    public static IReadOnlyCollection<string> ValidateCreateAdmin(CrearTicketAdminRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.AtraccionId <= 0) errors.Add("La atracción es obligatoria.");
        if (string.IsNullOrWhiteSpace(request.Titulo)) errors.Add("El título es obligatorio.");
        if (request.Precio < 0) errors.Add("El precio no puede ser negativo.");
        if (request.MinPorReserva <= 0) errors.Add("El mínimo por reserva debe ser mayor a cero.");
        if (request.MaxPorReserva.HasValue && request.MaxPorReserva.Value < request.MinPorReserva)
            errors.Add("El máximo por reserva no puede ser menor que el mínimo.");
        if (string.IsNullOrWhiteSpace(request.UsuarioIngreso)) errors.Add("El usuario de ingreso es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.IpIngreso)) errors.Add("La IP de ingreso es obligatoria.");
        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdateAdmin(ActualizarTicketAdminRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.TicketId <= 0) errors.Add("El ticketId debe ser mayor a cero.");
        if (request.AtraccionId <= 0) errors.Add("La atracción es obligatoria.");
        if (string.IsNullOrWhiteSpace(request.Titulo)) errors.Add("El título es obligatorio.");
        if (request.Precio < 0) errors.Add("El precio no puede ser negativo.");
        if (!new[] { "A", "I" }.Contains(request.Estado, StringComparer.OrdinalIgnoreCase)) errors.Add("El estado debe ser A o I.");
        if (string.IsNullOrWhiteSpace(request.UsuarioModificacion)) errors.Add("El usuario de modificación es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.IpModificacion)) errors.Add("La IP de modificación es obligatoria.");
        return errors;
    }
}
