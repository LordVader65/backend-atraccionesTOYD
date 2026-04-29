using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Cliente;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.Business.Mappers;

public static class ClienteBusinessMapper
{
    public static ClienteDataModel ToDataModel(CrearClienteRequest request)
    {
        return new ClienteDataModel
        {
            UsuarioId = request.UsuarioId,
            TipoIdentificacion = request.TipoIdentificacion,
            NumeroIdentificacion = request.NumeroIdentificacion,
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            RazonSocial = request.RazonSocial,
            Correo = request.Correo,
            Telefono = request.Telefono,
            Direccion = request.Direccion,
            FechaIngreso = DateTime.UtcNow,
            UsuarioIngreso = request.UsuarioIngreso,
            IpIngreso = request.IpIngreso,
            Estado = "A"
        };
    }

    public static ClienteDataModel ToDataModel(ActualizarClienteRequest request, ClienteDataModel current)
    {
        return new ClienteDataModel
        {
            ClienteId = current.ClienteId,
            ClienteGuid = current.ClienteGuid,
            UsuarioId = request.UsuarioId,
            TipoIdentificacion = request.TipoIdentificacion,
            NumeroIdentificacion = request.NumeroIdentificacion,
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            RazonSocial = request.RazonSocial,
            Correo = request.Correo,
            Telefono = request.Telefono,
            Direccion = request.Direccion,
            FechaIngreso = current.FechaIngreso,
            UsuarioIngreso = current.UsuarioIngreso,
            IpIngreso = current.IpIngreso,
            FechaEliminacion = current.FechaEliminacion,
            UsuarioEliminacion = current.UsuarioEliminacion,
            IpEliminacion = current.IpEliminacion,
            Estado = request.Estado,
            RowVersion = request.RowVersion,
            Usuario = current.Usuario
        };
    }

    public static ClienteFiltroDataModel ToDataModel(ClienteFiltroRequest request)
    {
        return new ClienteFiltroDataModel
        {
            Texto = request.Texto,
            TipoIdentificacion = request.TipoIdentificacion,
            Estado = request.Estado,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }

    public static ClienteResponse ToResponse(ClienteDataModel model)
    {
        return new ClienteResponse
        {
            ClienteId = model.ClienteId,
            ClienteGuid = model.ClienteGuid,
            UsuarioId = model.UsuarioId,
            TipoIdentificacion = model.TipoIdentificacion,
            NumeroIdentificacion = model.NumeroIdentificacion,
            Nombres = model.Nombres,
            Apellidos = model.Apellidos,
            RazonSocial = model.RazonSocial,
            Correo = model.Correo,
            Telefono = model.Telefono,
            Direccion = model.Direccion,
            FechaIngreso = model.FechaIngreso,
            Estado = model.Estado
        };
    }

    public static PagedResponse<ClienteResponse> ToPagedResponse(DataPageResult<ClienteDataModel> result)
    {
        return new PagedResponse<ClienteResponse>
        {
            Items = result.Items.Select(ToResponse).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalRecords = result.TotalRecords
        };
    }
}
