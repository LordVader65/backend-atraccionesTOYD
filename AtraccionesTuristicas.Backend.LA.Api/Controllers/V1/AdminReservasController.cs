using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Procesos;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/reservas")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminReservasController : ControllerBase
{
    private readonly IReservaProcesosService _procesos;

    public AdminReservasController(IReservaProcesosService procesos)
    {
        _procesos = procesos;
    }

    [HttpPut("{guid:guid}/estado")]
    [ProducesResponseType(typeof(ApiEnvelope<CambiarEstadoAdminProcesoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CambiarEstadoAsync([FromRoute] Guid guid, [FromBody] CambiarEstadoAdminProcesoRequest request, CancellationToken cancellationToken)
    {
        var result = await _procesos.CambiarEstadoAdminAsync(guid, request, cancellationToken);
        return Ok(new ApiEnvelope<CambiarEstadoAdminProcesoResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Estado actualizado",
            Data = result,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/reservas/{guid}/estado" }
        });
    }
}

