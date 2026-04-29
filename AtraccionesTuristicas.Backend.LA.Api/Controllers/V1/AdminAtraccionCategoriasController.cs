using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.CategoriaAtraccion;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/atracciones/{atraccionGuid:guid}/categorias")]
[Authorize(Policy = "AGENTE_ATRACCIONES")]
public class AdminAtraccionCategoriasController : ControllerBase
{
    private readonly IAtraccionService _atraccionService;
    private readonly ICategoriaAtraccionService _service;

    public AdminAtraccionCategoriasController(IAtraccionService atraccionService, ICategoriaAtraccionService service)
    {
        _atraccionService = atraccionService;
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> AsociarAsync([FromRoute] Guid atraccionGuid, [FromBody] CrearCategoriaAtraccionRequest request, CancellationToken cancellationToken)
    {
        var atraccion = await _atraccionService.ObtenerPorGuidAsync(atraccionGuid, cancellationToken);
        if (atraccion is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró la atracción solicitada.", HttpContext.Request.Path));
        }

        request.AtraccionId = atraccion.AtraccionId;
        request.UsuarioIngreso = User?.Identity?.Name ?? "SYSTEM";

        var data = await _service.CrearAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<CategoriaAtraccionResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Categoría asociada",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/atracciones/{atraccionGuid}/categorias" }
        });
    }

    [HttpDelete("{categoriaId:int}")]
    public async Task<IActionResult> DesasociarAsync([FromRoute] Guid atraccionGuid, [FromRoute] int categoriaId, CancellationToken cancellationToken)
    {
        var atraccion = await _atraccionService.ObtenerPorGuidAsync(atraccionGuid, cancellationToken);
        if (atraccion is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró la atracción solicitada.", HttpContext.Request.Path));
        }

        var usuario = User?.Identity?.Name ?? "SYSTEM";
        await _service.EliminarLogicoAsync(categoriaId, atraccion.AtraccionId, usuario, cancellationToken);

        return Ok(new ApiEnvelope<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Categoría desasociada",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/atracciones/{atraccionGuid}/categorias" }
        });
    }
}

