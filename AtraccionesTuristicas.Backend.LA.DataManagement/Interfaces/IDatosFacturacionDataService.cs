using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.DataManagement.Models;

namespace AtraccionesTuristicas.Backend.LA.DataManagement.Interfaces;

public interface IDatosFacturacionDataService
{
    Task<DatosFacturacionDataModel?> ObtenerPorIdAsync(int datosFacturacionId, CancellationToken cancellationToken = default);
    Task<DatosFacturacionDataModel?> ObtenerPorFacturaIdAsync(int facturaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<DatosFacturacionDataModel>> ListarAsync(CancellationToken cancellationToken = default);
    Task<DatosFacturacionDataModel> CrearAsync(DatosFacturacionDataModel model, CancellationToken cancellationToken = default);
    Task<DatosFacturacionDataModel?> ActualizarAsync(DatosFacturacionDataModel model, CancellationToken cancellationToken = default);
    Task EliminarAsync(int datosFacturacionId, CancellationToken cancellationToken = default);
}