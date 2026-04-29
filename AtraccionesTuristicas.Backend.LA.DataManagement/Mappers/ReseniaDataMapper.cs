using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class ReseniaDataMapper
{
    public static ReseniaDataModel ToDataModel(ReseniaEntity entity)
    {
        return new ReseniaDataModel
        {
            ReseniaId = entity.rsn_id,
            ReseniaGuid = entity.rsn_guid,
            AtraccionId = entity.at_id,
            ReservaId = entity.rev_id,
            Comentario = entity.rsn_comentario,
            Rating = entity.rsn_rating,
            FechaCreacion = entity.rsn_fecha_creacion,
            UsuarioCreacion = entity.rsn_usuario_creacion,
            IpCreacion = entity.rsn_ip_creacion,
            FechaModificacion = entity.rsn_fecha_mod,
            UsuarioModificacion = entity.rsn_usuario_mod,
            IpModificacion = entity.rsn_ip_mod,
            FechaEliminacion = entity.rsn_fecha_eliminacion,
            UsuarioEliminacion = entity.rsn_usuario_eliminacion,
            IpEliminacion = entity.rsn_ip_eliminacion,
            Estado = entity.rsn_estado
        };
    }

    public static ReseniaEntity ToEntity(ReseniaDataModel model)
    {
        return new ReseniaEntity
        {
            rsn_id = model.ReseniaId,
            rsn_guid = model.ReseniaGuid,
            at_id = model.AtraccionId,
            rev_id = model.ReservaId,
            rsn_comentario = model.Comentario,
            rsn_rating = model.Rating,
            rsn_fecha_creacion = model.FechaCreacion,
            rsn_usuario_creacion = model.UsuarioCreacion,
            rsn_ip_creacion = model.IpCreacion,
            rsn_fecha_mod = model.FechaModificacion,
            rsn_usuario_mod = model.UsuarioModificacion,
            rsn_ip_mod = model.IpModificacion,
            rsn_fecha_eliminacion = model.FechaEliminacion,
            rsn_usuario_eliminacion = model.UsuarioEliminacion,
            rsn_ip_eliminacion = model.IpEliminacion,
            rsn_estado = model.Estado
        };
    }

    public static void UpdateEntity(ReseniaDataModel model, ReseniaEntity entity)
    {
        entity.at_id = model.AtraccionId;
        entity.rev_id = model.ReservaId;
        entity.rsn_comentario = model.Comentario;
        entity.rsn_rating = model.Rating;
        entity.rsn_fecha_mod = model.FechaModificacion;
        entity.rsn_usuario_mod = model.UsuarioModificacion;
        entity.rsn_ip_mod = model.IpModificacion;
        entity.rsn_fecha_eliminacion = model.FechaEliminacion;
        entity.rsn_usuario_eliminacion = model.UsuarioEliminacion;
        entity.rsn_ip_eliminacion = model.IpEliminacion;
        entity.rsn_estado = model.Estado;
    }
}
