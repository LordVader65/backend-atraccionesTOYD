using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Incluye;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/incluye")]
[Authorize(Policy = "AGENTE_ATRACCIONES")]
public class AdminIncluyeController : ControllerBase
{
    private readonly IIncluyeService _service;

    public AdminIncluyeController(IIncluyeService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarAsync(CancellationToken cancellationToken)
    {
        var data = await _service.ListarAsync(cancellationToken);
        return Ok(new ApiEnvelope<IReadOnlyCollection<IncluyeResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/incluye" }
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró el registro solicitado.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<IncluyeResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/incluye/{id}", Listado = "/api/v1/admin/incluye" }
        });
    }

    [HttpPost]
    public async Task<IActionResult> CrearAsync([FromBody] CrearIncluyeRequest request, CancellationToken cancellationToken)
    {
        var data = await _service.CrearAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<IncluyeResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Creado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/incluye/{data.IncluyeId}", Listado = "/api/v1/admin/incluye" }
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarAsync([FromRoute] int id, [FromBody] ActualizarIncluyeRequest request, CancellationToken cancellationToken)
    {
        request.IncluyeId = id;
        var data = await _service.ActualizarAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<IncluyeResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Actualizado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/incluye/{id}", Listado = "/api/v1/admin/incluye" }
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarLogicoAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        await _service.EliminarLogicoAsync(id, cancellationToken);
        return Ok(new ApiEnvelope<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Eliminado lógicamente",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/incluye/{id}", Listado = "/api/v1/admin/incluye" }
        });
    }
}

