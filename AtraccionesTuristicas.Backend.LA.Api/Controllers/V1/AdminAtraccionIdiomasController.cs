using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.IdiomaAtraccion;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/atracciones/{atraccionGuid:guid}/idiomas")]
[Authorize(Policy = "AGENTE_ATRACCIONES")]
public class AdminAtraccionIdiomasController : ControllerBase
{
    private readonly IAtraccionService _atraccionService;
    private readonly IIdiomaAtraccionService _service;

    public AdminAtraccionIdiomasController(IAtraccionService atraccionService, IIdiomaAtraccionService service)
    {
        _atraccionService = atraccionService;
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> AsociarAsync([FromRoute] Guid atraccionGuid, [FromBody] CrearIdiomaAtraccionRequest request, CancellationToken cancellationToken)
    {
        var atraccion = await _atraccionService.ObtenerPorGuidAsync(atraccionGuid, cancellationToken);
        if (atraccion is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró la atracción solicitada.", HttpContext.Request.Path));
        }

        request.AtraccionId = atraccion.AtraccionId;
        request.UsuarioIngreso = User?.Identity?.Name ?? "SYSTEM";

        var data = await _service.CrearAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<IdiomaAtraccionResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Idioma asociado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/atracciones/{atraccionGuid}/idiomas" }
        });
    }

    [HttpDelete("{idiomaId:int}")]
    public async Task<IActionResult> DesasociarAsync([FromRoute] Guid atraccionGuid, [FromRoute] int idiomaId, CancellationToken cancellationToken)
    {
        var atraccion = await _atraccionService.ObtenerPorGuidAsync(atraccionGuid, cancellationToken);
        if (atraccion is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró la atracción solicitada.", HttpContext.Request.Path));
        }

        var usuario = User?.Identity?.Name ?? "SYSTEM";
        await _service.EliminarLogicoAsync(idiomaId, atraccion.AtraccionId, usuario, cancellationToken);

        return Ok(new ApiEnvelope<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Idioma desasociado",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/atracciones/{atraccionGuid}/idiomas" }
        });
    }
}

