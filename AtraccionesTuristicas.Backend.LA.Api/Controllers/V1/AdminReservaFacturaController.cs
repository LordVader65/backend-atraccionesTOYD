using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Procesos;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/reservas/{reservaGuid:guid}/factura")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminReservaFacturaController : ControllerBase
{
    private readonly IReservaProcesosService _procesosService;
    private readonly IReservaService _reservaService;
    private readonly IFacturaService _facturaService;

    public AdminReservaFacturaController(IReservaProcesosService procesosService, IReservaService reservaService, IFacturaService facturaService)
    {
        _procesosService = procesosService;
        _reservaService = reservaService;
        _facturaService = facturaService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAsync([FromRoute] Guid reservaGuid, CancellationToken cancellationToken)
    {
        var reserva = await _reservaService.ObtenerPorGuidAsync(reservaGuid, cancellationToken);
        if (reserva is null) return NotFound();

        var factura = await _facturaService.ObtenerPorReservaIdAsync(reserva.ReservaId, cancellationToken);
        return factura is null ? NotFound() : Ok(factura);
    }

    [HttpPost]
    public async Task<IActionResult> GenerarAsync([FromRoute] Guid reservaGuid, [FromBody] GenerarFacturaProcesoRequest request, CancellationToken cancellationToken)
    {
        var usuario = User?.Identity?.Name ?? "SYSTEM";
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        request.Usuario = usuario;
        request.Ip = ip;

        var result = await _procesosService.GenerarFacturaAsync(reservaGuid, request, cancellationToken);
        return Ok(result);
    }
}

