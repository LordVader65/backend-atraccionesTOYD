using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Pago;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/pagos")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminPagosController : ControllerBase
{
    private readonly IPagoService _service;

    public AdminPagosController(IPagoService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiEnvelope<PagedResponse<PagoResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> BuscarAsync([FromQuery] PagoFiltroRequest filtro, CancellationToken cancellationToken)
    {
        var result = await _service.BuscarAsync(filtro, cancellationToken);
        return Ok(new ApiEnvelope<PagedResponse<PagoResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = result,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/pagos" }
        });
    }

    [HttpGet("{guid:guid}")]
    [ProducesResponseType(typeof(ApiEnvelope<PagoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAsync([FromRoute] Guid guid, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorGuidAsync(guid, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró el pago solicitado.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<PagoResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/pagos/{guid}", Listado = "/api/v1/admin/pagos" }
        });
    }
}

