using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Resenia;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class ReseniaValidator
{
    public static IReadOnlyCollection<string> ValidateCreate(CrearReseniaRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de creación de reseña es obligatoria.");
            return errors;
        }

        ValidateCommon(request.AtraccionId, request.ReservaId, request.Comentario, request.Rating, errors);

        if (string.IsNullOrWhiteSpace(request.UsuarioCreacion))
        {
            errors.Add("El usuario de creación es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(request.IpCreacion))
        {
            errors.Add("La IP de creación es obligatoria.");
        }

        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdate(ActualizarReseniaRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de actualización de reseña es obligatoria.");
            return errors;
        }

        if (request.ReseniaId <= 0)
        {
            errors.Add("El identificador de la reseña es obligatorio.");
        }

        ValidateCommon(request.AtraccionId, request.ReservaId, request.Comentario, request.Rating, errors);

        if (!new[] { "A", "I" }.Contains(request.Estado, StringComparer.OrdinalIgnoreCase))
        {
            errors.Add("El estado de la reseña debe ser A o I.");
        }

        return errors;
    }

    public static IReadOnlyCollection<string> ValidateFilter(ReseniaFiltroRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de filtro de reseñas es obligatoria.");
            return errors;
        }

        if (request.AtraccionId.HasValue && request.AtraccionId.Value <= 0)
        {
            errors.Add("La atracción debe ser mayor a cero.");
        }

        if (request.ReservaId.HasValue && request.ReservaId.Value <= 0)
        {
            errors.Add("La reserva debe ser mayor a cero.");
        }

        if (request.Rating.HasValue && (request.Rating.Value < 1 || request.Rating.Value > 5))
        {
            errors.Add("El rating del filtro debe estar entre 1 y 5.");
        }

        if (!string.IsNullOrWhiteSpace(request.Estado) &&
            !new[] { "A", "I" }.Contains(request.Estado, StringComparer.OrdinalIgnoreCase))
        {
            errors.Add("El estado del filtro debe ser A o I.");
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

    private static void ValidateCommon(int atraccionId, int reservaId, string? comentario, short rating, List<string> errors)
    {
        if (atraccionId <= 0)
        {
            errors.Add("La atracción es obligatoria.");
        }

        if (reservaId <= 0)
        {
            errors.Add("La reserva es obligatoria.");
        }

        if (rating < 1 || rating > 5)
        {
            errors.Add("El rating debe estar entre 1 y 5.");
        }

        if (!string.IsNullOrWhiteSpace(comentario) && comentario.Length > 1000)
        {
            errors.Add("El comentario no puede superar 1000 caracteres.");
        }
    }
}