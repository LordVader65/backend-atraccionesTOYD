using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class ClienteDataMapper
{
    public static ClienteDataModel ToDataModel(ClienteEntity entity)
    {
        return new ClienteDataModel
        {
            ClienteId = entity.cli_id,
            ClienteGuid = entity.cli_guid,
            UsuarioId = entity.usu_id,
            TipoIdentificacion = entity.cli_tipo_identificacion,
            NumeroIdentificacion = entity.cli_numero_identificacion,
            Nombres = entity.cli_nombres,
            Apellidos = entity.cli_apellidos,
            RazonSocial = entity.cli_razon_social,
            Correo = entity.cli_correo,
            Telefono = entity.cli_telefono,
            Direccion = entity.cli_direccion,
            FechaIngreso = entity.cli_fecha_ingreso,
            UsuarioIngreso = entity.cli_usuario_ingreso,
            IpIngreso = entity.cli_ip_ingreso,
            FechaEliminacion = entity.cli_fecha_eliminacion,
            UsuarioEliminacion = entity.cli_usuario_eliminacion,
            IpEliminacion = entity.cli_ip_eliminacion,
            Estado = entity.cli_estado,
            RowVersion = entity.cli_row_version,
            Usuario = entity.usuario is null ? null : UsuarioDataMapper.ToDataModel(entity.usuario)
        };
    }

    public static ClienteEntity ToEntity(ClienteDataModel model)
    {
        return new ClienteEntity
        {
            cli_id = model.ClienteId,
            cli_guid = model.ClienteGuid,
            usu_id = model.UsuarioId,
            cli_tipo_identificacion = model.TipoIdentificacion,
            cli_numero_identificacion = model.NumeroIdentificacion,
            cli_nombres = model.Nombres,
            cli_apellidos = model.Apellidos,
            cli_razon_social = model.RazonSocial,
            cli_correo = model.Correo,
            cli_telefono = model.Telefono,
            cli_direccion = model.Direccion,
            cli_fecha_ingreso = model.FechaIngreso,
            cli_usuario_ingreso = model.UsuarioIngreso,
            cli_ip_ingreso = model.IpIngreso,
            cli_fecha_eliminacion = model.FechaEliminacion,
            cli_usuario_eliminacion = model.UsuarioEliminacion,
            cli_ip_eliminacion = model.IpEliminacion,
            cli_estado = model.Estado,
            cli_row_version = model.RowVersion
        };
    }

    public static void UpdateEntity(ClienteDataModel model, ClienteEntity entity)
    {
        entity.usu_id = model.UsuarioId;
        entity.cli_tipo_identificacion = model.TipoIdentificacion;
        entity.cli_numero_identificacion = model.NumeroIdentificacion;
        entity.cli_nombres = model.Nombres;
        entity.cli_apellidos = model.Apellidos;
        entity.cli_razon_social = model.RazonSocial;
        entity.cli_correo = model.Correo;
        entity.cli_telefono = model.Telefono;
        entity.cli_direccion = model.Direccion;
        entity.cli_fecha_eliminacion = model.FechaEliminacion;
        entity.cli_usuario_eliminacion = model.UsuarioEliminacion;
        entity.cli_ip_eliminacion = model.IpEliminacion;
        entity.cli_estado = model.Estado;
        entity.cli_row_version = model.RowVersion;
    }
}
