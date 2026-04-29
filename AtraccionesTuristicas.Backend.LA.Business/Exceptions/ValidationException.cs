using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.Exceptions;

public class ValidationException : BusinessException
{
    public IReadOnlyCollection<string> Errors { get; }

    public ValidationException(string message)
        : base(message)
    {
        Errors = Array.Empty<string>();
    }

    public ValidationException(IReadOnlyCollection<string> errors)
        : base("Se encontraron errores de validación.")
    {
        Errors = errors;
    }

    public ValidationException(string message, IReadOnlyCollection<string> errors)
        : base(message)
    {
        Errors = errors;
    }
}
