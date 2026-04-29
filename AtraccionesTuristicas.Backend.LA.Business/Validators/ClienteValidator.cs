using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Cliente;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class ClienteValidator
{
    private static readonly HashSet<string> TiposIdentificacionValidos = new(StringComparer.OrdinalIgnoreCase)
    {
        "CC",
        "RUC",
        "PASAPORTE",
        "CEDULA",
        "OTRO"
    };

    public static IReadOnlyCollection<string> ValidateCreate(CrearClienteRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de creación de cliente es obligatoria.");
            return errors;
        }

        ValidateCommon(
            request.UsuarioId,
            request.TipoIdentificacion,
            request.NumeroIdentificacion,
            request.Nombres,
            request.Apellidos,
            request.RazonSocial,
            request.Correo,
            request.Telefono,
            request.Direccion,
            errors);

        if (string.IsNullOrWhiteSpace(request.UsuarioIngreso))
        {
            errors.Add("El usuario de ingreso es obligatorio.");
        }
        else if (request.UsuarioIngreso.Length > 100)
        {
            errors.Add("El usuario de ingreso no puede superar los 100 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(request.IpIngreso))
        {
            errors.Add("La IP de ingreso es obligatoria.");
        }
        else if (request.IpIngreso.Length > 45)
        {
            errors.Add("La IP de ingreso no puede superar los 45 caracteres.");
        }

        return errors;
    }

    public static IReadOnlyCollection<string> ValidateUpdate(ActualizarClienteRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de actualización de cliente es obligatoria.");
            return errors;
        }

        if (request.ClienteId <= 0)
        {
            errors.Add("El identificador del cliente es obligatorio y debe ser mayor a cero.");
        }

        ValidateCommon(
            request.UsuarioId,
            request.TipoIdentificacion,
            request.NumeroIdentificacion,
            request.Nombres,
            request.Apellidos,
            request.RazonSocial,
            request.Correo,
            request.Telefono,
            request.Direccion,
            errors);

        if (string.IsNullOrWhiteSpace(request.Estado))
        {
            errors.Add("El estado es obligatorio.");
        }
        else if (!string.Equals(request.Estado, "A", StringComparison.OrdinalIgnoreCase) &&
                 !string.Equals(request.Estado, "I", StringComparison.OrdinalIgnoreCase))
        {
            errors.Add("El estado del cliente solo puede ser A o I.");
        }

        if (request.RowVersion < 0)
        {
            errors.Add("La versión de concurrencia no es válida.");
        }

        return errors;
    }

    public static IReadOnlyCollection<string> ValidateFilter(ClienteFiltroRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de filtro es obligatoria.");
            return errors;
        }

        if (!string.IsNullOrWhiteSpace(request.TipoIdentificacion) &&
            !TiposIdentificacionValidos.Contains(request.TipoIdentificacion))
        {
            errors.Add("El tipo de identificación no es válido.");
        }

        if (!string.IsNullOrWhiteSpace(request.Estado) &&
            !string.Equals(request.Estado, "A", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(request.Estado, "I", StringComparison.OrdinalIgnoreCase))
        {
            errors.Add("El estado del filtro solo puede ser A o I.");
        }

        if (request.PageNumber <= 0)
        {
            errors.Add("El número de página debe ser mayor a cero.");
        }

        if (request.PageSize <= 0)
        {
            errors.Add("El tamaño de página debe ser mayor a cero.");
        }
        else if (request.PageSize > 200)
        {
            errors.Add("El tamaño de página no puede superar 200 registros.");
        }

        return errors;
    }

    private static void ValidateCommon(
        int usuarioId,
        string? tipoIdentificacion,
        string? numeroIdentificacion,
        string? nombres,
        string? apellidos,
        string? razonSocial,
        string? correo,
        string? telefono,
        string? direccion,
        List<string> errors)
    {
        if (usuarioId <= 0)
        {
            errors.Add("El usuario asociado es obligatorio y debe ser mayor a cero.");
        }

        if (string.IsNullOrWhiteSpace(tipoIdentificacion))
        {
            errors.Add("El tipo de identificación es obligatorio.");
        }
        else if (!TiposIdentificacionValidos.Contains(tipoIdentificacion))
        {
            errors.Add("El tipo de identificación no es válido.");
        }

        if (string.IsNullOrWhiteSpace(numeroIdentificacion))
        {
            errors.Add("El número de identificación es obligatorio.");
        }
        else if (numeroIdentificacion.Length > 20)
        {
            errors.Add("El número de identificación no puede superar los 20 caracteres.");
        }

        var tienePersonaNatural = !string.IsNullOrWhiteSpace(nombres) && !string.IsNullOrWhiteSpace(apellidos);
        var tieneRazonSocial = !string.IsNullOrWhiteSpace(razonSocial);

        if (!tienePersonaNatural && !tieneRazonSocial)
        {
            errors.Add("Debe registrar nombres y apellidos, o razón social.");
        }

        if (!string.IsNullOrWhiteSpace(nombres) && nombres.Length > 100)
        {
            errors.Add("Los nombres no pueden superar los 100 caracteres.");
        }

        if (!string.IsNullOrWhiteSpace(apellidos) && apellidos.Length > 100)
        {
            errors.Add("Los apellidos no pueden superar los 100 caracteres.");
        }

        if (!string.IsNullOrWhiteSpace(razonSocial) && razonSocial.Length > 200)
        {
            errors.Add("La razón social no puede superar los 200 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(correo))
        {
            errors.Add("El correo es obligatorio.");
        }
        else
        {
            if (correo.Length > 150)
            {
                errors.Add("El correo no puede superar los 150 caracteres.");
            }

            if (!IsValidEmail(correo))
            {
                errors.Add("El correo no tiene un formato válido.");
            }
        }

        if (!string.IsNullOrWhiteSpace(telefono) && telefono.Length > 20)
        {
            errors.Add("El teléfono no puede superar los 20 caracteres.");
        }

        if (!string.IsNullOrWhiteSpace(direccion) && direccion.Length > 300)
        {
            errors.Add("La dirección no puede superar los 300 caracteres.");
        }
    }

    private static bool IsValidEmail(string email)
    {
        var atIndex = email.IndexOf('@');
        var dotIndex = email.LastIndexOf('.');

        return atIndex > 0 &&
               dotIndex > atIndex + 1 &&
               dotIndex < email.Length - 1;
    }
}
