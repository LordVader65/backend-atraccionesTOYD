using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Ticket;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/tickets")]
[Authorize(Policy = "AGENTE_ATRACCIONES")]
public class AdminTicketsController : ControllerBase
{
    private readonly ITicketService _service;

    public AdminTicketsController(ITicketService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> BuscarAsync([FromQuery] TicketFiltroRequest request, CancellationToken cancellationToken)
    {
        var data = await _service.BuscarAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<PagedResponse<TicketResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/tickets" }
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró el ticket solicitado.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<TicketResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/tickets/{id}", Listado = "/api/v1/admin/tickets" }
        });
    }

    [HttpPost]
    public async Task<IActionResult> CrearAsync([FromBody] CrearTicketAdminRequest request, CancellationToken cancellationToken)
    {
        request.UsuarioIngreso = User?.Identity?.Name ?? "SYSTEM";
        request.IpIngreso = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.CrearAdminAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<TicketAdminResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Ticket creado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/tickets/{data.TicketId}", Listado = "/api/v1/admin/tickets" }
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarAsync([FromRoute] int id, [FromBody] ActualizarTicketAdminRequest request, CancellationToken cancellationToken)
    {
        request.TicketId = id;
        request.UsuarioModificacion = User?.Identity?.Name ?? "SYSTEM";
        request.IpModificacion = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.ActualizarAdminAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<TicketAdminResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Ticket actualizado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/tickets/{id}", Listado = "/api/v1/admin/tickets" }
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
            Message = "Ticket eliminado lógicamente",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/tickets/{id}", Listado = "/api/v1/admin/tickets" }
        });
    }
}

