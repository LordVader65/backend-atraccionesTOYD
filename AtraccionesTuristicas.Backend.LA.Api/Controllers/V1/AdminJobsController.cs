using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/jobs")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminJobsController : ControllerBase
{
    private readonly IReservaProcesosService _procesos;

    public AdminJobsController(IReservaProcesosService procesos)
    {
        _procesos = procesos;
    }

    [HttpPost("vencer-reservas-pendientes")]
    [ProducesResponseType(typeof(ApiEnvelope<int>), StatusCodes.Status200OK)]
    public async Task<IActionResult> VencerPendientesAsync([FromQuery] string usuario, [FromQuery] string ip, CancellationToken cancellationToken)
    {
        var count = await _procesos.VencerPendientesAsync(usuario, ip, cancellationToken);
        return Ok(new ApiEnvelope<int>
        {
            Status = StatusCodes.Status200OK,
            Message = "Proceso ejecutado",
            Data = count,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/jobs/vencer-reservas-pendientes" }
        });
    }
}

