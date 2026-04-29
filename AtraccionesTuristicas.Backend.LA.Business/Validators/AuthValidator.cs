using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Auth;

namespace AtraccionesTuristicas.Backend.LA.Business.Validators;

public static class AuthValidator
{
    public static IReadOnlyCollection<string> ValidateLogin(LoginRequest request)
    {
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("La solicitud de login es obligatoria.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(request.Login))
        {
            errors.Add("El login es obligatorio.");
        }
        else if (request.Login.Length > 100)
        {
            errors.Add("El login no puede superar los 100 caracteres.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            errors.Add("La contraseña es obligatoria.");
        }
        else if (request.Password.Length > 256)
        {
            errors.Add("La contraseña no puede superar los 256 caracteres.");
        }

        return errors;
    }
}
