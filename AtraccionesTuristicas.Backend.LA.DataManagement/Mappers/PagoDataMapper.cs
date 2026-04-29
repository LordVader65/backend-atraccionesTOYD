using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;
using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Mappers;

public static class PagoDataMapper
{
    public static PagoDataModel ToDataModel(PagoEntity entity)
    {
        return new PagoDataModel
        {
            PagoId = entity.pag_id,
            PagoGuid = entity.pag_guid,
            ReservaId = entity.rev_id,
            Metodo = entity.pag_metodo,
            Estado = entity.pag_estado,
            Monto = entity.pag_monto,
            Moneda = entity.pag_moneda,
            ReferenciaExterna = entity.pag_referencia_externa,
            Autorizacion = entity.pag_autorizacion,
            MensajeRespuesta = entity.pag_mensaje_respuesta,
            FechaIntento = entity.pag_fecha_intento,
            FechaConfirmacion = entity.pag_fecha_confirmacion,
            OrigenCanal = entity.pag_origen_canal
        };
    }
}

