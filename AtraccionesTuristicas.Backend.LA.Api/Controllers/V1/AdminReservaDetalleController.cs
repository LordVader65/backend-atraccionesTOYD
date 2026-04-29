using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.ReservaDetalle;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/reservas")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminReservaDetalleController : ControllerBase
{
    private readonly IReservaDetalleService _service;

    public AdminReservaDetalleController(IReservaDetalleService service)
    {
        _service = service;
    }

    [HttpGet("{guid:guid}/detalle")]
    [ProducesResponseType(typeof(ApiEnvelope<IReadOnlyCollection<ReservaDetalleResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDetalleAsync([FromRoute] Guid guid, CancellationToken cancellationToken)
    {
        var data = await _service.ListarPorReservaGuidAsync(guid, cancellationToken);
        return Ok(new ApiEnvelope<IReadOnlyCollection<ReservaDetalleResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/reservas/{guid}/detalle" }
        });
    }
}

