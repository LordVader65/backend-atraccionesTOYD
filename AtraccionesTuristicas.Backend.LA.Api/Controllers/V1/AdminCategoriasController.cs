using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Categoria;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/categorias")]
[Authorize(Policy = "AGENTE_ATRACCIONES")]
public class AdminCategoriasController : ControllerBase
{
    private readonly ICategoriaService _service;

    public AdminCategoriasController(ICategoriaService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarAsync([FromQuery] string? estado, CancellationToken cancellationToken)
    {
        var data = await _service.ListarAsync(estado, cancellationToken);
        return Ok(new ApiEnvelope<IReadOnlyCollection<CategoriaResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/admin/categorias" }
        });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellationToken)
    {
        var data = await _service.ObtenerPorIdAsync(id, cancellationToken);
        if (data is null)
        {
            return NotFound(ApiErrorResponse.Create(StatusCodes.Status404NotFound, "No se encontró la categoría solicitada.", HttpContext.Request.Path));
        }

        return Ok(new ApiEnvelope<CategoriaResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/categorias/{id}", Listado = "/api/v1/admin/categorias" }
        });
    }

    [HttpPost]
    public async Task<IActionResult> CrearAsync([FromBody] CrearCategoriaRequest request, CancellationToken cancellationToken)
    {
        request.UsuarioIngreso = User?.Identity?.Name ?? "SYSTEM";
        request.IpIngreso = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.CrearAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<CategoriaResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Categoría creada",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/categorias/{data.CategoriaId}", Listado = "/api/v1/admin/categorias" }
        });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarAsync([FromRoute] int id, [FromBody] ActualizarCategoriaRequest request, CancellationToken cancellationToken)
    {
        request.CategoriaId = id;
        request.UsuarioModificacion = User?.Identity?.Name ?? "SYSTEM";
        request.IpModificacion = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var data = await _service.ActualizarAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<CategoriaResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Categoría actualizada",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/categorias/{id}", Listado = "/api/v1/admin/categorias" }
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
            Message = "Categoría eliminada lógicamente",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/categorias/{id}", Listado = "/api/v1/admin/categorias" }
        });
    }
}

