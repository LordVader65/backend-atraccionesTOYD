using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.AuditoriaLog;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/auditoria")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminAuditoriaController : ControllerBase
{
    private readonly IAuditoriaLogService _service;

    public AdminAuditoriaController(IAuditoriaLogService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiEnvelope<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> BuscarAsync([FromQuery] AuditoriaLogFiltroRequest filtro, CancellationToken cancellationToken)
    {
        var result = await _service.BuscarAsync(filtro, cancellationToken);
        return Ok(new ApiEnvelope<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = result,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/auditoria" }
        });
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ApiEnvelope<AuditoriaLogResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró el log solicitado.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<AuditoriaLogResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/auditoria/{id}", Listado = "/api/v1/admin/auditoria" }
        });
    }
}

