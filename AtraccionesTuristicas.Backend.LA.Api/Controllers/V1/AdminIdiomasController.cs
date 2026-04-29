using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Idioma;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/idiomas")]
[Authorize(Policy = "AGENTE_ATRACCIONES")]
public class AdminIdiomasController : ControllerBase
{
    private readonly IIdiomaService _service;

    public AdminIdiomasController(IIdiomaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarAsync([FromQuery] string? estado, CancellationToken cancellationToken)
    {
        var data = await _service.ListarAsync(estado, cancellationToken);
        return Ok(new ApiEnvelope<IReadOnlyCollection<IdiomaResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/idiomas" }
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró el idioma solicitado.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<IdiomaResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/idiomas/{id}", Listado = "/api/v1/admin/idiomas" }
        });
    }

    [HttpPost]
    public async Task<IActionResult> CrearAsync([FromBody] CrearIdiomaRequest request, CancellationToken cancellationToken)
    {
        request.UsuarioIngreso = User?.Identity?.Name ?? "SYSTEM";
        request.IpIngreso = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.CrearAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<IdiomaResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Idioma creado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/idiomas/{data.IdiomaId}", Listado = "/api/v1/admin/idiomas" }
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarAsync([FromRoute] int id, [FromBody] ActualizarIdiomaRequest request, CancellationToken cancellationToken)
    {
        request.IdiomaId = id;

        var data = await _service.ActualizarAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<IdiomaResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Idioma actualizado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/idiomas/{id}", Listado = "/api/v1/admin/idiomas" }
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarLogicoAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var usuario = User?.Identity?.Name ?? "SYSTEM";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
        await _service.EliminarLogicoAsync(id, usuario, ip, cancellationToken);

        return Ok(new ApiEnvelope<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Idioma eliminado lógicamente",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/idiomas/{id}", Listado = "/api/v1/admin/idiomas" }
        });
    }
}

