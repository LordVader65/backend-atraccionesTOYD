using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Factura;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/facturas")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminFacturasController : ControllerBase
{
    private readonly IFacturaService _facturaService;

    public AdminFacturasController(IFacturaService facturaService)
    {
        _facturaService = facturaService;
    }

    [HttpGet]
    public async Task<IActionResult> BuscarAsync([FromQuery] FacturaFiltroRequest request, CancellationToken cancellationToken)
    {
        var result = await _facturaService.BuscarAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{guid:guid}")]
    public async Task<IActionResult> GetByGuidAsync([FromRoute] Guid guid, CancellationToken cancellationToken)
    {
        var result = await _facturaService.ObtenerPorGuidAsync(guid, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPut("{guid:guid}/anular")]
    public async Task<IActionResult> AnularAsync([FromRoute] Guid guid, [FromBody] AnularFacturaRequest request, CancellationToken cancellationToken)
    {
        var usuario = User?.Identity?.Name ?? "SYSTEM";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        var result = await _facturaService.AnularAsync(guid, usuario, ip, request.Motivo, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }
}

