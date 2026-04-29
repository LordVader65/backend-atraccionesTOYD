using System;
using System.Collections.Generic;
using System.Text;

using AtraccionesTuristicas.Backend.LA.Business.DTOs.Cliente;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;

namespace AtraccionesTuristicas.Backend.LA.Business.Interfaces;

public interface IClienteService
{
    Task<ClienteResponse?> ObtenerPorIdAsync(int clienteId, CancellationToken cancellationToken = default);

    Task<ClienteResponse?> ObtenerPorNumeroIdentificacionAsync(
        string numeroIdentificacion,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<ClienteResponse>> ListarAsync(CancellationToken cancellationToken = default);

    Task<PagedResponse<ClienteResponse>> BuscarAsync(
        ClienteFiltroRequest request,
        CancellationToken cancellationToken = default);

    Task<ClienteResponse> CrearAsync(
        CrearClienteRequest request,
        CancellationToken cancellationToken = default);

    Task<RegistroClienteResponse> RegistrarAsync(
        RegistrarClienteRequest request,
        CancellationToken cancellationToken = default);

    Task<ClienteResponse?> ActualizarAsync(
        ActualizarClienteRequest request,
        CancellationToken cancellationToken = default);

    Task EliminarLogicoAsync(
        int clienteId,
        string usuario,
        string ip,
        CancellationToken cancellationToken = default);
}
