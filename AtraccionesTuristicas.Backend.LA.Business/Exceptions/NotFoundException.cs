using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.Exceptions;

public class NotFoundException : BusinessException
{
    public NotFoundException()
    {
    }

    public NotFoundException(string message)
        : base(message)
    {
    }

    public NotFoundException(string entityName, object key)
        : base($"No se encontró el recurso '{entityName}' con identificador '{key}'.")
    {
    }
}
