using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.UsuarioRol;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin/usuarios/{usuarioId:int}/roles")]
[Authorize(Policy = "ADMINISTRADOR_GENERAL")]
public class AdminUsuariosRolesController : ControllerBase
{
    private readonly IUsuarioRolService _service;

    public AdminUsuariosRolesController(IUsuarioRolService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarAsync([FromRoute] int usuarioId, CancellationToken cancellationToken)
    {
        var data = await _service.ListarPorUsuarioAsync(usuarioId, cancellationToken);
        return Ok(new ApiEnvelope<IReadOnlyCollection<UsuarioRolResponse>>
        {
            Status = StatusCodes.Status200OK,
            Message = "Consulta exitosa",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/usuarios/{usuarioId}/roles" }
        });
    }

    [HttpPost]
    public async Task<IActionResult> AsignarAsync([FromRoute] int usuarioId, [FromBody] AsignarRolUsuarioRequest request, CancellationToken cancellationToken)
    {
        request.UsuarioId = usuarioId;
        var data = await _service.AsignarAsync(request, cancellationToken);
        return Ok(new ApiEnvelope<UsuarioRolResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Rol asignado",
            Data = data,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/usuarios/{usuarioId}/roles" }
        });
    }

    [HttpDelete("{usuarioRolId:int}")]
    public async Task<IActionResult> QuitarAsync([FromRoute] int usuarioId, [FromRoute] int usuarioRolId, CancellationToken cancellationToken)
    {
        await _service.EliminarLogicoAsync(usuarioRolId, cancellationToken);
        return Ok(new ApiEnvelope<object>
        {
            Status = StatusCodes.Status200OK,
            Message = "Rol removido",
            Data = null,
            _Links = new LinkCollectionApiModel { Self = $"/api/v1/admin/usuarios/{usuarioId}/roles", Listado = $"/api/v1/admin/usuarios/{usuarioId}/roles" }
        });
    }
}

