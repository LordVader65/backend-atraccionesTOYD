using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.ImagenAtraccion;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/atracciones/{atraccionGuid:guid}/imagenes")]
[Authorize(Policy = "AGENTE_ATRACCIONES")]
public class AdminAtraccionImagenesController : ControllerBase
{
    private readonly IAtraccionService _atraccionService;
    private readonly IImagenAtraccionService _service;

    public AdminAtraccionImagenesController(IAtraccionService atraccionService, IImagenAtraccionService service)
    {
        _atraccionService = atraccionService;
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> AsociarAsync([FromRoute] Guid atraccionGuid, [FromBody] CrearImagenAtraccionRequest request, CancellationToken cancellationToken)
    {
        var atraccion = await _atraccionService.ObtenerPorGuidAsync(atraccionGuid, cancellationToken);
        if (atraccion is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró la atracción solicitada.", HttpContext.Request.Path));
        }

        request.AtraccionId = atraccion.AtraccionId;
        request.UsuarioIngreso = User?.Identity?.Name ?? "SYSTEM";

        var data = await _service.CrearAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<ImagenAtraccionResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Imagen asociada",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/atracciones/{atraccionGuid}/imagenes" }
        });
    }

    [HttpDelete("{imagenId:int}")]
    public async Task<IActionResult> DesasociarAsync([FromRoute] Guid atraccionGuid, [FromRoute] int imagenId, CancellationToken cancellationToken)
    {
        var atraccion = await _atraccionService.ObtenerPorGuidAsync(atraccionGuid, cancellationToken);
        if (atraccion is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró la atracción solicitada.", HttpContext.Request.Path));
        }

        var usuario = User?.Identity?.Name ?? "SYSTEM";
        await _service.EliminarLogicoAsync(imagenId, atraccion.AtraccionId, usuario, cancellationToken);

        return Ok(new ApiEnvelope<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Imagen desasociada",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/atracciones/{atraccionGuid}/imagenes" }
        });
    }
}

