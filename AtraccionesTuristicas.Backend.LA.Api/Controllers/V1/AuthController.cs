using Asp.Versioning;
using AtraccionesTuristicas.Backend.LA.Api.Models.Atracciones;
using AtraccionesTuristicas.Backend.LA.Api.Models.Auth;
using AtraccionesTuristicas.Backend.LA.Api.Models.Common;
using AtraccionesTuristicas.Backend.LA.Business.DTOs.Auth;
using AtraccionesTuristicas.Backend.LA.Business.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtraccionesTuristicas.Backend.LA.Api.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiEnvelope<LoginApiResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> LoginAsync([FromBody] LoginApiRequest request, CancellationToken cancellationToken)
    {
        var businessRequest = new LoginRequest
        {
            Login = request.Login,
            Password = request.Password
        };

        var data = await _authService.LoginAsync(businessRequest, cancellationToken);

        var apiResponse = new LoginApiResponse
        {
            UsuarioGuid = data.UsuarioGuid,
            Login = data.Login,
            Estado = data.Estado,
            Roles = data.Roles,
            AccessToken = data.AccessToken,
            TokenType = data.TokenType,
            ExpiresInSeconds = data.ExpiresInSeconds,
            ExpiresAtUtc = data.ExpiresAtUtc
        };

        return Ok(new ApiEnvelope<LoginApiResponse>
        {
            Status = StatusCodes.Status200OK,
            Message = "Autenticación exitosa",
            Data = apiResponse,
            _Links = new LinkCollectionApiModel { Self = "/api/v1/auth/login" }
        });
    }
}
