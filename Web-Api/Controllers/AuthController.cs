using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using WebApi.DTOs;
using WebApi.Responses;
using WebApi.Services.Interfaces;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[Produces("application/json")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<AuthResponseDto>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login(
        [FromBody] LoginDto login,
        CancellationToken ct)
    {
        var result = await authService.LoginAsync(login, ct);

        if (result is null)
            return Unauthorized(ApiResponse.Fail<AuthResponseDto>("Invalid username or password"));

        return Ok(ApiResponse.Ok(result, "Login successful"));
    }
}
