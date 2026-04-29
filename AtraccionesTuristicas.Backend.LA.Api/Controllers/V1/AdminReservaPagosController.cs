using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Pago;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/reservas")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminReservaPagosController : ControllerBase
{
    private readonly IPagoService _service;

    public AdminReservaPagosController(IPagoService service)
    {
        _service = service;
    }

    [HttpGet("{guid:guid}/pagos")]
    [ProducesResponseType(typeof(ApiEnvelope<IReadOnlyCollection<PagoResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarPorReservaAsync([FromRoute] Guid guid, CancellationToken cancellationToken)
    {
        var data = await _service.ListarPorReservaGuidAsync(guid, cancellationToken);
        return Ok(new ApiEnvelope<IReadOnlyCollection<PagoResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/reservas/{guid}/pagos" }
        });
    }
}

