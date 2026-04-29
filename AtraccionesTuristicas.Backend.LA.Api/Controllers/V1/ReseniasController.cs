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
[Route("api/v{version:apiVersion}/resenias")]
[Authorize(Policy = "CLIENTE_APP")]
public class ReseniasController : ControllerBase
{
    private readonly IReservaProcesosService _procesos;

    public ReseniasController(IReservaProcesosService procesos)
    {
        _procesos = procesos;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiEnvelope<Guid>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CrearAsync([FromBody] RegistrarReseniaProcesoRequest request, CancellationToken cancellationToken)
    {
        var guid = await _procesos.RegistrarReseniaAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<Guid>
        {
            Status = StatusCodes.Status200OK,
            Message = "Reseña registrada",
            Data = guid,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/resenias" }
        });
    }
}
