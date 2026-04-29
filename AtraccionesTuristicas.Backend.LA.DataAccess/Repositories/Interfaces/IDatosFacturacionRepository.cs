using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataAccess.Entities;

namespace AtraccionesTuristicas.Backend.LA.DataAccess.Repositories.Interfaces;

public interface IDatosFacturacionRepository
{
    Task<DatosFacturacionEntity?> ObtenerPorIdAsync(int dfac_id, CancellationToken cancellationToken = default);
    Task<DatosFacturacionEntity?> ObtenerPorActualizarAsync(int dfac_id, CancellationToken cancellationToken = default);
    Task<DatosFacturacionEntity?> ObtenerPorFacturaIdAsync(int fac_id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<DatosFacturacionEntity>> ListarAsync(CancellationToken cancellationToken = default);
    Task InsertarAsync(DatosFacturacionEntity entity, CancellationToken cancellationToken = default);
    Task ActualizarAsync(DatosFacturacionEntity entity, CancellationToken cancellationToken = default);
    Task EliminarAsync(int dfac_id, CancellationToken cancellationToken = default);
}
