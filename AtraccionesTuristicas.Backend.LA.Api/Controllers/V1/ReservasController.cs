using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Procesos;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Reserva;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reservas")]
[Authorize(Policy = "CLIENTE_APP")]
public class ReservasController : ControllerBase
{
    private readonly IReservaService _reservaService;
    private readonly IReservaProcesosService _procesos;

    public ReservasController(IReservaService reservaService, IReservaProcesosService procesos)
    {
        _reservaService = reservaService;
        _procesos = procesos;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiEnvelope<CrearReservaProcesoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CrearAsync([FromBody] CrearReservaProcesoRequest request, CancellationToken cancellationToken)
    {
        var result = await _procesos.CrearReservaAsync(request, cancellationToken);
        var envelope = new ApiEnvelope<CrearReservaProcesoResponse>
        {
            Status = StatusCodes.Status201Created,
            Message = "Reserva creada",
            Data = result,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/reservas/{result.ReservaGuid}" }
        };
        return StatusCode(StatusCodes.Status201Created, envelope);
    }

    [HttpGet("{guid:guid}")]
    [ProducesResponseType(typeof(ApiEnvelope<ReservaResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDetalleAsync([FromRoute] Guid guid, CancellationToken cancellationToken)
    {
        var data = await _reservaService.ObtenerDetallePorGuidAsync(guid, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró la reserva solicitada.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<ReservaResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/reservas/{guid}" }
        });
    }

    [HttpPost("{guid:guid}/pagos")]
    [ProducesResponseType(typeof(ApiEnvelope<ConfirmarPagoProcesoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConfirmarPagoAsync([FromRoute] Guid guid, [FromBody] ConfirmarPagoProcesoRequest request, CancellationToken cancellationToken)
    {
        var result = await _procesos.ConfirmarPagoAsync(guid, request, cancellationToken);
        return Ok(new ApiEnvelope<ConfirmarPagoProcesoResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Pago confirmado",
            Data = result,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/reservas/{guid}/pagos" }
        });
    }

    [HttpPost("{guid:guid}/factura")]
    [ProducesResponseType(typeof(ApiEnvelope<GenerarFacturaProcesoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GenerarFacturaAsync([FromRoute] Guid guid, [FromBody] GenerarFacturaProcesoRequest request, CancellationToken cancellationToken)
    {
        var result = await _procesos.GenerarFacturaAsync(guid, request, cancellationToken);
        return Ok(new ApiEnvelope<GenerarFacturaProcesoResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Factura generada",
            Data = result,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/reservas/{guid}/factura" }
        });
    }

    [HttpPut("{guid:guid}/cancelar")]
    [ProducesResponseType(typeof(ApiEnvelope<CancelarReservaProcesoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CancelarAsync([FromRoute] Guid guid, [FromBody] CancelarReservaProcesoRequest request, CancellationToken cancellationToken)
    {
        var result = await _procesos.CancelarReservaAsync(guid, request, cancellationToken);
        return Ok(new ApiEnvelope<CancelarReservaProcesoResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Reserva cancelada",
            Data = result,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/reservas/{guid}" }
        });
    }
}
