using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Horario;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class HorarioValidator
{
    public static IReadOnlyCollection<string> ValidateFilter(HorarioFiltroRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de filtro de horarios es obligatoria.");
            return errors;
        }

        if (request.AtraccionId.HasValue && request.AtraccionId.Value <= 0)
        {
            errors.Add("La atracción debe ser mayor a cero.");
        }

        if (request.FechaDesde.HasValue && request.FechaHasta.HasValue && request.FechaDesde > request.FechaHasta)
        {
            errors.Add("La fecha desde no puede ser mayor que la fecha hasta.");
        }

        if (!string.IsNullOrWhiteSpace(request.Estado) &&
            !string.Equals(request.Estado, "A", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(request.Estado, "I", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(request.Estado, "C", StringComparison.OrdinalIgnoreCase))
        {
            errors.Add("El estado del filtro debe ser A, I o C.");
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

    public static IReadOnlyCollection<string> ValidateCreateAdmin(CrearHorarioAdminRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.AtraccionId <= 0) errors.Add("La atracción es obligatoria.");
        if (request.CapacidadMaxima <= 0) errors.Add("La capacidad máxima debe ser mayor a cero.");
        if (request.CuposDisponibles < 0) errors.Add("Los cupos disponibles no pueden ser negativos.");
        if (request.CuposBloqueados < 0) errors.Add("Los cupos bloqueados no pueden ser negativos.");
        if (request.CuposDisponibles + request.CuposBloqueados > request.CapacidadMaxima)
            errors.Add("Cupos disponibles + bloqueados no puede exceder capacidad máxima.");
        if (!new[] { "A", "I", "C" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase))
            errors.Add("El estado debe ser A, I o C.");
        if (string.IsNullOrWhiteSpace(request.UsuarioIngreso)) errors.Add("El usuario de ingreso es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.IpIngreso)) errors.Add("La IP de ingreso es obligatoria.");
        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdateAdmin(ActualizarHorarioAdminRequest request)
    {
        var errors = new List<string>();
        if (request is null)
        {
            errors.Add("La solicitud es obligatoria.");
            return errors;
        }

        if (request.HorarioId <= 0) errors.Add("El horarioId debe ser mayor a cero.");
        if (request.AtraccionId <= 0) errors.Add("La atracción es obligatoria.");
        if (request.CapacidadMaxima <= 0) errors.Add("La capacidad máxima debe ser mayor a cero.");
        if (request.CuposDisponibles < 0) errors.Add("Los cupos disponibles no pueden ser negativos.");
        if (request.CuposBloqueados < 0) errors.Add("Los cupos bloqueados no pueden ser negativos.");
        if (request.CuposDisponibles + request.CuposBloqueados > request.CapacidadMaxima)
            errors.Add("Cupos disponibles + bloqueados no puede exceder capacidad máxima.");
        if (!new[] { "A", "I", "C" }.Contains(request.Estado.Trim(), StringComparer.OrdinalIgnoreCase))
            errors.Add("El estado debe ser A, I o C.");
        if (string.IsNullOrWhiteSpace(request.UsuarioModificacion)) errors.Add("El usuario de modificación es obligatorio.");
        if (string.IsNullOrWhiteSpace(request.IpModificacion)) errors.Add("La IP de modificación es obligatoria.");
        return errors;
    }
}