using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Clientes;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Cliente;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [AllowAnonymous]
    [HttpPost("registro")]
    [ProducesResponseType(typeof(ApiEnvelope<RegistrarClienteApiResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RegistrarAsync([FromBody] RegistrarClienteApiRequest request, CancellationToken cancellationToken)
    {
        var businessRequest = new RegistrarClienteRequest
        {
            Login = request.Login,
            Password = request.Password,
            NombreMostrar = request.NombreMostrar,
            CorreoUsuario = request.CorreoUsuario,
            TipoIdentificacion = request.TipoIdentificacion,
            NumeroIdentificacion = request.NumeroIdentificacion,
            Nombres = request.Nombres,
            Apellidos = request.Apellidos,
            RazonSocial = request.RazonSocial,
            CorreoCliente = request.CorreoCliente,
            Telefono = request.Telefono,
            Direccion = request.Direccion,
            UsuarioRegistro = "SELF_REGISTER",
            IpRegistro = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0"
        };

        var data = await _clienteService.RegistrarAsync(businessRequest, cancellationToken);

        var apiResponse = new RegistrarClienteApiResponse
        {
            UsuarioId = data.UsuarioId,
            UsuarioGuid = data.UsuarioGuid,
            Login = data.Login,
            ClienteId = data.ClienteId,
            ClienteGuid = data.ClienteGuid,
            Roles = data.Roles
        };

        return StatusCode(StatusCodes.Status201Created, new ApiEnvelope<RegistrarClienteApiResponse>
        {
            Status = StatusCodes.Status201Created,
            Message = "Registro exitoso",
            Data = apiResponse,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/clientes/registro" }
        });
    }
}
