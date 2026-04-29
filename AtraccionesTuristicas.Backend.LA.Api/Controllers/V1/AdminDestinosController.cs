using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Destino;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/destinos")]
[Authorize(Policy = "AGENTE_ATRACCIONES")]
public class AdminDestinosController : ControllerBase
{
    private readonly IDestinoService _service;

    public AdminDestinosController(IDestinoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarAsync([FromQuery] string? estado, CancellationToken cancellationToken)
    {
        var data = await _service.ListarAsync(estado, cancellationToken);
        return Ok(new ApiEnvelope<IReadOnlyCollection<DestinoResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/destinos" }
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró el destino solicitado.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<DestinoResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/destinos/{id}", Listado = "/api/v1/admin/destinos" }
        });
    }

    [HttpPost]
    public async Task<IActionResult> CrearAsync([FromBody] CrearDestinoRequest request, CancellationToken cancellationToken)
    {
        request.UsuarioIngreso = User?.Identity?.Name ?? "SYSTEM";
        request.IpIngreso = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.CrearAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<DestinoResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Destino creado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/destinos/{data.DestinoId}", Listado = "/api/v1/admin/destinos" }
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarAsync([FromRoute] int id, [FromBody] ActualizarDestinoRequest request, CancellationToken cancellationToken)
    {
        request.DestinoId = id;
        request.UsuarioModificacion = User?.Identity?.Name ?? "SYSTEM";
        request.IpModificacion = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.ActualizarAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<DestinoResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Destino actualizado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/destinos/{id}", Listado = "/api/v1/admin/destinos" }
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
            Message = "Destino eliminado lógicamente",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/destinos/{id}", Listado = "/api/v1/admin/destinos" }
        });
    }
}

