using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Atraccion;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class AtraccionValidator
{
    public static IReadOnlyCollection<string> ValidateCreate(CrearAtraccionRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de creación de atracción es obligatoria.");
            return errors;
        }

        ValidateCommon(
            request.DestinoId,
            request.NumeroEstablecimiento,
            request.Nombre,
            request.Descripcion,
            request.Direccion,
            request.DuracionMinutos,
            request.PuntoEncuentro,
            request.PrecioReferencia,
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

    public static IReadOnlyCollection<string> ValidateUpdate(ActualizarAtraccionRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de actualización de atracción es obligatoria.");
            return errors;
        }

        if (request.AtraccionId <= 0)
        {
            errors.Add("El identificador de la atracción es obligatorio.");
        }

        ValidateCommon(
            request.DestinoId,
            request.NumeroEstablecimiento,
            request.Nombre,
            request.Descripcion,
            request.Direccion,
            request.DuracionMinutos,
            request.PuntoEncuentro,
            request.PrecioReferencia,
            errors);

        if (request.TotalResenias < 0)
        {
            errors.Add("El total de reseñas no puede ser negativo.");
        }

        if (!string.Equals(request.Estado, "A", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(request.Estado, "I", StringComparison.OrdinalIgnoreCase))
        {
            errors.Add("El estado de la atracción debe ser A o I.");
        }

        return errors;
    }

    public static IReadOnlyCollection<string> ValidateFilter(AtraccionFiltroRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de filtro de atracciones es obligatoria.");
            return errors;
        }

        if (request.DestinoId.HasValue && request.DestinoId.Value <= 0)
        {
            errors.Add("El destino debe ser mayor a cero.");
        }

        if (!string.IsNullOrWhiteSpace(request.Estado) &&
            !string.Equals(request.Estado, "A", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(request.Estado, "I", StringComparison.OrdinalIgnoreCase))
        {
            errors.Add("El estado del filtro debe ser A o I.");
        }

        if (request.PageNumber <= 0)
        {
            errors.Add("El número de página debe ser mayor a cero.");
        }

        if (request.PageSize <= 0 || request.PageSize > 50)
        {
            errors.Add("El tamaño de página debe estar entre 1 y 50.");
        }

        return errors;
    }

    private static void ValidateCommon(
        int destinoId,
        string? numeroEstablecimiento,
        string? nombre,
        string? descripcion,
        string? direccion,
        int? duracionMinutos,
        string? puntoEncuentro,
        decimal? precioReferencia,
        List<string> errors)
    {
        if (destinoId <= 0)
        {
            errors.Add("El destino es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(nombre))
        {
            errors.Add("El nombre de la atracción es obligatorio.");
        }
        else if (nombre.Length > 200)
        {
            errors.Add("El nombre de la atracción no puede superar 200 caracteres.");
        }

        if (!string.IsNullOrWhiteSpace(numeroEstablecimiento) && numeroEstablecimiento.Length > 30)
        {
            errors.Add("El número de establecimiento no puede superar 30 caracteres.");
        }

        if (!string.IsNullOrWhiteSpace(descripcion) && descripcion.Length > 2000)
        {
            errors.Add("La descripción no puede superar 2000 caracteres.");
        }

        if (!string.IsNullOrWhiteSpace(direccion) && direccion.Length > 300)
        {
            errors.Add("La dirección no puede superar 300 caracteres.");
        }

        if (!string.IsNullOrWhiteSpace(puntoEncuentro) && puntoEncuentro.Length > 300)
        {
            errors.Add("El punto de encuentro no puede superar 300 caracteres.");
        }

        if (duracionMinutos.HasValue && duracionMinutos.Value <= 0)
        {
            errors.Add("La duración debe ser mayor a cero.");
        }

        if (precioReferencia.HasValue && precioReferencia.Value < 0)
        {
            errors.Add("El precio de referencia no puede ser negativo.");
        }
    }
}