using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Rol;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/roles")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminRolesController : ControllerBase
{
    private readonly IRolService _service;

    public AdminRolesController(IRolService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiEnvelope<IReadOnlyCollection<RolResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarAsync([FromQuery] string? estado, CancellationToken cancellationToken)
    {
        var data = await _service.ListarAsync(estado, cancellationToken);
        return Ok(new ApiEnvelope<IReadOnlyCollection<RolResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/roles" }
        });
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiEnvelope<RolResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró el rol solicitado.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<RolResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/roles/{id}", Listado = "/api/v1/admin/roles" }
        });
    }

    [HttpPost]
    [ProducesResponseType(typeof(ApiEnvelope<RolResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> CrearAsync([FromBody] CrearRolRequest request, CancellationToken cancellationToken)
    {
        var data = await _service.CrearAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<RolResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Rol creado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/roles/{data.RolId}", Listado = "/api/v1/admin/roles" }
        });
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiEnvelope<RolResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ActualizarAsync([FromRoute] int id, [FromBody] ActualizarRolRequest request, CancellationToken cancellationToken)
    {
        request.RolId = id;
        var data = await _service.ActualizarAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<RolResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Rol actualizado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/roles/{id}", Listado = "/api/v1/admin/roles" }
        });
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiEnvelope<object>), StatusCodes.Status200OK)]
    public async Task<IActionResult> EliminarLogicoAsync([FromRoute] int id, [FromQuery] string usuario, [FromQuery] string ip, CancellationToken cancellationToken)
    {
        await _service.EliminarLogicoAsync(id, usuario, ip, cancellationToken);
        return Ok(new ApiEnvelope<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Rol eliminado lógicamente",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/roles/{id}", Listado = "/api/v1/admin/roles" }
        });
    }
}

