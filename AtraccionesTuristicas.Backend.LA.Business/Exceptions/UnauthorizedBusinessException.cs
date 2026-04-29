using System;
using System.Collections.Generic;
using System.Text;

namespace AtraccionesTuristicas.Backend.LA.Business.Exceptions;

public class UnauthorizedBusinessException : BusinessException
{
    public UnauthorizedBusinessException()
    {
    }

    public UnauthorizedBusinessException(string message)
        : base(message)
    {
    }
}