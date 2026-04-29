using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Horario;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/horarios")]
[Authorize(Policy = "AGENTE_ATRACCIONES")]
public class AdminHorariosController : ControllerBase
{
    private readonly IHorarioService _service;

    public AdminHorariosController(IHorarioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> BuscarAsync([FromQuery] HorarioFiltroRequest request, CancellationToken cancellationToken)
    {
        var data = await _service.BuscarAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<PagedResponse<HorarioResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/horarios" }
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró el horario solicitado.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<HorarioResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/horarios/{id}", Listado = "/api/v1/admin/horarios" }
        });
    }

    [HttpPost]
    public async Task<IActionResult> CrearAsync([FromBody] CrearHorarioAdminRequest request, CancellationToken cancellationToken)
    {
        request.UsuarioIngreso = User?.Identity?.Name ?? "SYSTEM";
        request.IpIngreso = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.CrearAdminAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<HorarioAdminResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Horario creado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/horarios/{data.HorarioId}", Listado = "/api/v1/admin/horarios" }
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarAsync([FromRoute] int id, [FromBody] ActualizarHorarioAdminRequest request, CancellationToken cancellationToken)
    {
        request.HorarioId = id;
        request.UsuarioModificacion = User?.Identity?.Name ?? "SYSTEM";
        request.IpModificacion = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.ActualizarAdminAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<HorarioAdminResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Horario actualizado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/horarios/{id}", Listado = "/api/v1/admin/horarios" }
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarLogicoAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var usuario = User?.Identity?.Name ?? "SYSTEM";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
        await _service.EliminarLogicoAdminAsync(id, usuario, ip, cancellationToken);

        return Ok(new ApiEnvelope<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Horario eliminado lógicamente",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/horarios/{id}", Listado = "/api/v1/admin/horarios" }
        });
    }
}

