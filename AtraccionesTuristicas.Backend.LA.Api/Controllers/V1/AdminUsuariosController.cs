using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Usuario;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/usuarios")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminUsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    public AdminUsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarAsync([FromQuery] string? estado, CancellationToken cancellationToken)
    {
        var data = await _service.ListarAsync(estado, cancellationToken);
        return Ok(new ApiEnvelope<IReadOnlyCollection<UsuarioAdminResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/usuarios" }
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró el usuario solicitado.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<UsuarioAdminResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/usuarios/{id}", Listado = "/api/v1/admin/usuarios" }
        });
    }

    [HttpPost]
    public async Task<IActionResult> CrearAsync([FromBody] CrearUsuarioAdminRequest request, CancellationToken cancellationToken)
    {
        request.UsuarioRegistro = User?.Identity?.Name ?? "SYSTEM";
        request.IpRegistro = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.CrearAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<UsuarioAdminResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Usuario creado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/usuarios/{data.UsuarioId}", Listado = "/api/v1/admin/usuarios" }
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarAsync([FromRoute] int id, [FromBody] ActualizarUsuarioAdminRequest request, CancellationToken cancellationToken)
    {
        request.UsuarioId = id;
        request.UsuarioModificacion = User?.Identity?.Name ?? "SYSTEM";
        request.IpModificacion = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.ActualizarAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<UsuarioAdminResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Usuario actualizado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/usuarios/{id}", Listado = "/api/v1/admin/usuarios" }
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarLogicoAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var usuario = User?.Identity?.Name ?? "SYSTEM";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
        await _service.EliminarLogicoAsync(id, usuario, ip, cancellationToken);

        return Ok(new ApiEnvelope<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Usuario eliminado lógicamente",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/usuarios/{id}", Listado = "/api/v1/admin/usuarios" }
        });
    }
}

