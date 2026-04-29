using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Imagen;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/imagenes")]
[Authorize(Policy = "AGENTE_ATRACCIONES")]
public class AdminImagenesController : ControllerBase
{
    private readonly IImagenService _service;

    public AdminImagenesController(IImagenService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarAsync(CancellationToken cancellationToken)
    {
        var data = await _service.ListarAsync(cancellationToken);
        return Ok(new ApiEnvelope<IReadOnlyCollection<ImagenResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/imagenes" }
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró la imagen solicitada.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<ImagenResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/imagenes/{id}", Listado = "/api/v1/admin/imagenes" }
        });
    }

    [HttpPost]
    public async Task<IActionResult> CrearAsync([FromBody] CrearImagenRequest request, CancellationToken cancellationToken)
    {
        request.UsuarioIngreso = User?.Identity?.Name ?? "SYSTEM";
        request.IpIngreso = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.CrearAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<ImagenResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Imagen creada",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/imagenes/{data.ImagenId}", Listado = "/api/v1/admin/imagenes" }
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarAsync([FromRoute] int id, [FromBody] ActualizarImagenRequest request, CancellationToken cancellationToken)
    {
        request.ImagenId = id;
        var data = await _service.ActualizarAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<ImagenResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Imagen actualizada",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/imagenes/{id}", Listado = "/api/v1/admin/imagenes" }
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
            Message = "Imagen eliminada lógicamente",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/imagenes/{id}", Listado = "/api/v1/admin/imagenes" }
        });
    }
}

