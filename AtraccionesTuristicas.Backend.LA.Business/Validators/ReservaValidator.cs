using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Reserva;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class ReservaValidator
{
    public static IReadOnlyCollection<string> ValidateCreate(CrearReservaRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de creación de reserva es obligatoria.");
            return errors;
        }

        ValidateCommon(
            request.ClienteId,
            request.HorarioId,
            request.Subtotal,
            request.ValorIva,
            request.Total,
            request.OrigenCanal,
            errors);

        if (string.IsNullOrWhiteSpace(request.UsuarioIngreso))
        {
            errors.Add("El usuario de ingreso es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.IpIngreso))
        {
            errors.Add("La IP de ingreso es obligatoria.");
        }

        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdate(ActualizarReservaRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de actualización de reserva es obligatoria.");
            return errors;
        }

        if (request.ReservaId <= 0)
        {
            errors.Add("El identificador de la reserva es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Codigo))
        {
            errors.Add("El código de reserva es obligatorio.");
        }
        else if (request.Codigo.Length > 20)
        {
            errors.Add("El código de reserva no puede superar 20 caracteres.");
        }

        ValidateCommon(
            request.ClienteId,
            request.HorarioId,
            request.Subtotal,
            request.ValorIva,
            request.Total,
            request.OrigenCanal,
            errors);

        if (!new[] { "A", "I", "C" }.Contains(request.Estado, StringComparer.OrdinalIgnoreCase))
        {
            errors.Add("El estado de la reserva debe ser A, I o C.");
        }

        return errors;
    }

    public static IReadOnlyCollection<string> ValidateCancel(CancelarReservaRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de cancelación es obligatoria.");
            return errors;
        }

        if (request.ReservaId <= 0)
        {
            errors.Add("El identificador de la reserva es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Usuario))
        {
            errors.Add("El usuario es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.Ip))
        {
            errors.Add("La IP es obligatoria.");
        }

        if (string.IsNullOrWhiteSpace(request.Motivo))
        {
            errors.Add("El motivo de cancelación es obligatorio.");
        }
        else if (request.Motivo.Length > 300)
        {
            errors.Add("El motivo de cancelación no puede superar 300 caracteres.");
        }

        return errors;
    }

    public static IReadOnlyCollection<string> ValidateFilter(ReservaFiltroRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de filtro de reservas es obligatoria.");
            return errors;
        }

        if (request.ClienteId.HasValue && request.ClienteId.Value <= 0)
        {
            errors.Add("El cliente debe ser mayor a cero.");
        }

        if (request.HorarioId.HasValue && request.HorarioId.Value <= 0)
        {
            errors.Add("El horario debe ser mayor a cero.");
        }

        if (!string.IsNullOrWhiteSpace(request.Estado) &&
            !new[] { "A", "I", "C" }.Contains(request.Estado, StringComparer.OrdinalIgnoreCase))
        {
            errors.Add("El estado del filtro debe ser A, I o C.");
        }

        if (request.FechaDesdeUtc.HasValue && request.FechaHastaUtc.HasValue &&
            request.FechaDesdeUtc > request.FechaHastaUtc)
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

    private static void ValidateCommon(
        int clienteId,
        int horarioId,
        decimal subtotal,
        decimal valorIva,
        decimal total,
        string? origenCanal,
        List<string> errors)
    {
        if (clienteId <= 0)
        {
            errors.Add("El cliente es obligatorio.");
        }

        if (horarioId <= 0)
        {
            errors.Add("El horario es obligatorio.");
        }

        if (subtotal < 0)
        {
            errors.Add("El subtotal no puede ser negativo.");
        }

        if (valorIva < 0)
        {
            errors.Add("El valor de IVA no puede ser negativo.");
        }

        if (total < 0)
        {
            errors.Add("El total no puede ser negativo.");
        }

        if (total != subtotal + valorIva)
        {
            errors.Add("El total debe ser igual a subtotal más IVA.");
        }

        if (!string.IsNullOrWhiteSpace(origenCanal) && origenCanal.Length > 50)
        {
            errors.Add("El origen del canal no puede superar 50 caracteres.");
        }
    }
}