using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Factura;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/clientes/{clienteGuid:guid}/facturas")]
[Authorize(Policy = "CLIENTE_APP")]
public class ClientesFacturasController : ControllerBase
{
    private readonly IFacturaService _facturaService;

    public ClientesFacturasController(IFacturaService facturaService)
    {
        _facturaService = facturaService;
    }

    [HttpGet]
    public async Task<IActionResult> BuscarAsync(
        [FromRoute] Guid clienteGuid,
        [FromQuery] FacturaFiltroRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _facturaService.BuscarPorClienteGuidAsync(clienteGuid, request, cancellationToken);
        return Ok(result);
    }
}

